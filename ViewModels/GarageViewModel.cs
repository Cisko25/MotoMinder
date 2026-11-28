using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotoMinder.Models;
using MotoMinder.Services;
using MotoMinder.Views;

namespace MotoMinder.ViewModels;

public partial class GarageViewModel : BaseViewModel
{
    private readonly MotoMinderDatabase _db;
    private readonly ScheduleService _schedule;
    private readonly NotificationService _notifications;

    public ObservableCollection<GarageCardViewModel> Bikes { get; } = new();

    [ObservableProperty]
    private int _totalBikes;

    [ObservableProperty]
    private int _totalOverdue;

    [ObservableProperty]
    private int _totalDueSoon;

    [ObservableProperty]
    private bool _hasBikes;

    [ObservableProperty]
    private bool _isRefreshing;

    public GarageViewModel(MotoMinderDatabase db, ScheduleService schedule, NotificationService notifications)
    {
        _db = db;
        _schedule = schedule;
        _notifications = notifications;
        Title = "Garage";
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        try
        {
            await LoadDataAsync();
        }
        finally
        {
            await Task.Delay(150);
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            await LoadDataAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadDataAsync()
    {
        var bikes = await _db.GetMotorcyclesAsync();
        int overdue = 0, dueSoon = 0;
        var cards = new List<GarageCardViewModel>();

        foreach (var bike in bikes)
        {
            var items = await _schedule.BuildScheduleAsync(bike);
            var bikeOverdue = items.Count(i => i.Status == ServiceStatus.Overdue);
            var bikeDueSoon = items.Count(i => i.Status == ServiceStatus.DueSoon);
            overdue += bikeOverdue;
            dueSoon += bikeDueSoon;

            var next = items.FirstOrDefault();
            cards.Add(new GarageCardViewModel
            {
                Motorcycle = bike,
                NextService = next,
                OverdueCount = bikeOverdue,
                DueSoonCount = bikeDueSoon
            });
        }

        Bikes.Clear();
        foreach (var card in cards)
        {
            Bikes.Add(card);
        }

        TotalBikes = bikes.Count;
        TotalOverdue = overdue;
        TotalDueSoon = dueSoon;
        HasBikes = TotalBikes > 0;

        try { await _notifications.RescheduleAllAsync(); } catch { }
    }

    [RelayCommand]
    private async Task AddBikeAsync()
    {
        await Shell.Current.GoToAsync(nameof(AddBikePage));
    }

    [RelayCommand]
    private async Task OpenBikeAsync(GarageCardViewModel card)
    {
        if (card?.Motorcycle is null) return;
        await Shell.Current.GoToAsync($"{nameof(BikeDetailPage)}?bikeId={card.Motorcycle.Id}");
    }
}

public partial class GarageCardViewModel : ObservableObject
{
    [ObservableProperty]
    private Motorcycle? _motorcycle;

    [ObservableProperty]
    private ScheduleItem? _nextService;

    [ObservableProperty]
    private int _overdueCount;

    [ObservableProperty]
    private int _dueSoonCount;

    public bool HasAlerts => OverdueCount > 0 || DueSoonCount > 0;

    public string AlertSummary
    {
        get
        {
            if (OverdueCount > 0 && DueSoonCount > 0)
                return $"{OverdueCount} overdue \u00B7 {DueSoonCount} due soon";
            if (OverdueCount > 0)
                return $"{OverdueCount} overdue";
            if (DueSoonCount > 0)
                return $"{DueSoonCount} due soon";
            return "All caught up";
        }
    }

    public Color StatusColor
    {
        get
        {
            if (OverdueCount > 0) return Color.FromArgb("#E11D48");
            if (DueSoonCount > 0) return Color.FromArgb("#F59E0B");
            return Color.FromArgb("#16A34A");
        }
    }

    public string StatusText
    {
        get
        {
            if (OverdueCount > 0) return "Overdue";
            if (DueSoonCount > 0) return "Due soon";
            return "All good";
        }
    }

    partial void OnOverdueCountChanged(int value)
    {
        OnPropertyChanged(nameof(HasAlerts));
        OnPropertyChanged(nameof(AlertSummary));
        OnPropertyChanged(nameof(StatusColor));
        OnPropertyChanged(nameof(StatusText));
    }
    partial void OnDueSoonCountChanged(int value)
    {
        OnPropertyChanged(nameof(HasAlerts));
        OnPropertyChanged(nameof(AlertSummary));
        OnPropertyChanged(nameof(StatusColor));
        OnPropertyChanged(nameof(StatusText));
    }
}
