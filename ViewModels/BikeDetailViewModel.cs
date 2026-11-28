using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotoMinder.Models;
using MotoMinder.Services;
using MotoMinder.Views;

namespace MotoMinder.ViewModels;

[QueryProperty(nameof(BikeId), "bikeId")]
public partial class BikeDetailViewModel : BaseViewModel
{
    private readonly MotoMinderDatabase _db;
    private readonly ScheduleService _schedule;
    private readonly ManualStorageService _manuals;
    private readonly NotificationService _notifications;

    public ObservableCollection<ScheduleItem> Schedule { get; } = new();
    public ObservableCollection<ServiceLog> History { get; } = new();
    public ObservableCollection<CustomReminder> CustomReminders { get; } = new();
    public ObservableCollection<ServiceManual> Manuals { get; } = new();

    [ObservableProperty]
    private int _bikeId;

    [ObservableProperty]
    private Motorcycle? _bike;

    [ObservableProperty]
    private int _overdueCount;

    [ObservableProperty]
    private int _dueSoonCount;

    [ObservableProperty]
    private int _onTrackCount;

    [ObservableProperty]
    private bool _hasHistory;

    [ObservableProperty]
    private bool _hasCustomReminders;

    [ObservableProperty]
    private bool _hasManuals;

    [ObservableProperty]
    private int _newMileage;

    [ObservableProperty]
    private int _newEngineHours;

    [ObservableProperty]
    private bool _isRefreshing;

    public bool UsesHours => Bike?.UsesHours ?? false;
    public string UsageLabel => UsesHours ? "engine hours" : "kilometers";
    public string UsageFieldLabel => UsesHours ? "Engine hours" : "Odometer (km)";
    public string BikeIconLight => Bike?.IconAsset ?? "mm_bike_naked.png";

    public BikeDetailViewModel(MotoMinderDatabase db, ScheduleService schedule, ManualStorageService manuals, NotificationService notifications)
    {
        _db = db;
        _schedule = schedule;
        _manuals = manuals;
        _notifications = notifications;
    }

    partial void OnBikeIdChanged(int value)
    {
        if (value > 0) _ = LoadAsync();
    }

    partial void OnBikeChanged(Motorcycle? value)
    {
        OnPropertyChanged(nameof(UsesHours));
        OnPropertyChanged(nameof(UsageLabel));
        OnPropertyChanged(nameof(UsageFieldLabel));
        OnPropertyChanged(nameof(BikeIconLight));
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
        if (BikeId <= 0) return;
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
        if (BikeId <= 0) return;
        Bike = await _db.GetMotorcycleAsync(BikeId);
        if (Bike is null) return;

        Title = Bike.DisplayName;
        NewMileage = Bike.CurrentMileageKm;
        NewEngineHours = Bike.CurrentEngineHours;

        var items = await _schedule.BuildScheduleAsync(Bike);
        Schedule.Clear();
        foreach (var item in items) Schedule.Add(item);

        OverdueCount = items.Count(i => i.Status == ServiceStatus.Overdue);
        DueSoonCount = items.Count(i => i.Status == ServiceStatus.DueSoon);
        OnTrackCount = items.Count(i => i.Status == ServiceStatus.OnTrack);

        var logs = await _db.GetServiceLogsAsync(BikeId);
        History.Clear();
        foreach (var log in logs) History.Add(log);
        HasHistory = History.Count > 0;

        var reminders = await _db.GetCustomRemindersAsync(BikeId);
        CustomReminders.Clear();
        foreach (var r in reminders) CustomReminders.Add(r);
        HasCustomReminders = CustomReminders.Count > 0;

        var manuals = await _db.GetManualsAsync(BikeId);
        Manuals.Clear();
        foreach (var m in manuals) Manuals.Add(m);
        HasManuals = Manuals.Count > 0;

        try { await _notifications.RescheduleAllAsync(); } catch { }
    }

    [RelayCommand]
    private async Task AttachManualAsync()
    {
        if (Bike is null) return;
        await Shell.Current.GoToAsync($"{nameof(AttachManualPage)}?bikeId={Bike.Id}");
    }

    [RelayCommand]
    private async Task OpenManualAsync(ServiceManual? manual)
    {
        if (manual is null) return;
        try
        {
            var opened = await _manuals.OpenAsync(manual);
            if (!opened)
            {
                await Shell.Current.DisplayAlert(
                    "File missing",
                    "This manual's file can't be found on disk. It may have been moved or deleted.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Couldn't open manual", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task DeleteManualAsync(ServiceManual? manual)
    {
        if (manual is null) return;
        var confirm = await Shell.Current.DisplayAlert(
            "Delete manual?",
            $"Remove \"{manual.Title}\" from this bike?",
            "Delete", "Keep");
        if (!confirm) return;

        await _manuals.DeleteFileAsync(manual);
        await _db.DeleteManualAsync(manual);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task UpdateUsageAsync()
    {
        if (Bike is null) return;

        if (Bike.UsesHours)
        {
            if (NewEngineHours < Bike.CurrentEngineHours)
            {
                var confirm = await Shell.Current.DisplayAlert(
                    "Hours went down?",
                    $"New reading ({NewEngineHours:N0}) is lower than current ({Bike.CurrentEngineHours:N0}). Save anyway?",
                    "Save", "Cancel");
                if (!confirm) return;
            }
            Bike.CurrentEngineHours = NewEngineHours;
        }
        else
        {
            if (NewMileage < Bike.CurrentMileageKm)
            {
                var confirm = await Shell.Current.DisplayAlert(
                    "Odometer went down?",
                    $"New reading ({NewMileage:N0}) is lower than current ({Bike.CurrentMileageKm:N0}). Save anyway?",
                    "Save", "Cancel");
                if (!confirm) return;
            }
            Bike.CurrentMileageKm = NewMileage;
        }

        Bike.LastOdometerUpdate = DateTime.Today;
        await _db.SaveMotorcycleAsync(Bike);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task LogServiceAsync(ScheduleItem? item)
    {
        if (Bike is null) return;
        var route = $"{nameof(LogServicePage)}?bikeId={Bike.Id}";
        if (item is not null)
        {
            route += $"&category={item.Category}";
            if (item.CustomReminderId.HasValue)
            {
                route += $"&customId={item.CustomReminderId.Value}";
            }
        }
        await Shell.Current.GoToAsync(route);
    }

    [RelayCommand]
    private async Task EditBikeAsync()
    {
        if (Bike is null) return;
        await Shell.Current.GoToAsync($"{nameof(AddBikePage)}?bikeId={Bike.Id}");
    }

    [RelayCommand]
    private async Task RunAssessmentAsync()
    {
        if (Bike is null) return;
        await Shell.Current.GoToAsync($"{nameof(AssessmentPage)}?bikeId={Bike.Id}");
    }

    [RelayCommand]
    private async Task AddCustomReminderAsync()
    {
        if (Bike is null) return;
        await Shell.Current.GoToAsync($"{nameof(CustomReminderPage)}?bikeId={Bike.Id}");
    }

    [RelayCommand]
    private async Task EditCustomReminderAsync(CustomReminder? reminder)
    {
        if (Bike is null || reminder is null) return;
        await Shell.Current.GoToAsync($"{nameof(CustomReminderPage)}?bikeId={Bike.Id}&reminderId={reminder.Id}");
    }

    [RelayCommand]
    private async Task DeleteCustomReminderAsync(CustomReminder? reminder)
    {
        if (reminder is null) return;
        var confirm = await Shell.Current.DisplayAlert(
            "Remove reminder?",
            $"Delete custom reminder '{reminder.Title}'?",
            "Delete", "Cancel");
        if (!confirm) return;
        await _db.DeleteCustomReminderAsync(reminder);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteBikeAsync()
    {
        if (Bike is null) return;
        var confirm = await Shell.Current.DisplayAlert(
            "Delete bike?",
            $"This removes {Bike.DisplayName} and its service history.",
            "Delete", "Keep");
        if (!confirm) return;

        var bikeToDelete = Bike;
        await _db.DeleteMotorcycleAsync(bikeToDelete);
        _ = _notifications.NotifyBikeDeletedAsync(bikeToDelete);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteLogAsync(ServiceLog? log)
    {
        if (log is null) return;
        var confirm = await Shell.Current.DisplayAlert(
            "Remove entry?",
            "Delete this service record?",
            "Delete", "Cancel");
        if (!confirm) return;
        await _db.DeleteServiceLogAsync(log);
        await LoadAsync();
    }
}
