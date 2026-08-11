using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotoMinder.Models;
using MotoMinder.Services;

namespace MotoMinder.ViewModels;

[QueryProperty(nameof(BikeId), "bikeId")]
[QueryProperty(nameof(CategoryName), "category")]
[QueryProperty(nameof(CustomIdString), "customId")]
public partial class LogServiceViewModel : BaseViewModel
{
    private readonly MotoMinderDatabase _db;

    public ObservableCollection<MaintenanceCategory> Categories { get; } =
        new(Enum.GetValues<MaintenanceCategory>());

    [ObservableProperty]
    private int _bikeId;

    [ObservableProperty]
    private string? _categoryName;

    [ObservableProperty]
    private string? _customIdString;

    [ObservableProperty]
    private Motorcycle? _bike;

    [ObservableProperty]
    private CustomReminder? _customReminder;

    [ObservableProperty]
    private MaintenanceCategory _selectedCategory;

    [ObservableProperty]
    private DateTime _performedOn = DateTime.Today;

    [ObservableProperty]
    private int _odometerKm;

    [ObservableProperty]
    private int _engineHours;

    [ObservableProperty]
    private string? _performedBy;

    [ObservableProperty]
    private string? _cost;

    [ObservableProperty]
    private string? _notes;

    [ObservableProperty]
    private string _serviceTitle = "Service";

    public bool UsesHours => Bike?.UsesHours ?? false;
    public bool IsCustom => CustomReminder is not null;

    public LogServiceViewModel(MotoMinderDatabase db)
    {
        _db = db;
        Title = "Log Service";
    }

    partial void OnBikeIdChanged(int value)
    {
        if (value > 0) _ = LoadBikeAsync();
    }

    partial void OnBikeChanged(Motorcycle? value) => OnPropertyChanged(nameof(UsesHours));

    partial void OnCustomReminderChanged(CustomReminder? value)
    {
        OnPropertyChanged(nameof(IsCustom));
        if (value is not null)
        {
            SelectedCategory = MaintenanceCategory.Custom;
            ServiceTitle = value.Title;
        }
    }

    partial void OnCategoryNameChanged(string? value)
    {
        if (!string.IsNullOrWhiteSpace(value) && Enum.TryParse<MaintenanceCategory>(value, out var parsed))
        {
            SelectedCategory = parsed;
            ServiceTitle = parsed.ToString();
        }
    }

    partial void OnCustomIdStringChanged(string? value)
    {
        if (int.TryParse(value, out var id) && id > 0)
        {
            _ = LoadCustomAsync(id);
        }
    }

    private async Task LoadCustomAsync(int id)
    {
        if (BikeId <= 0) return;
        var reminders = await _db.GetCustomRemindersAsync(BikeId);
        CustomReminder = reminders.FirstOrDefault(r => r.Id == id);
    }

    private async Task LoadBikeAsync()
    {
        Bike = await _db.GetMotorcycleAsync(BikeId);
        if (Bike is not null)
        {
            if (OdometerKm == 0) OdometerKm = Bike.CurrentMileageKm;
            if (EngineHours == 0) EngineHours = Bike.CurrentEngineHours;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Bike is null) return;

        decimal parsedCost = 0m;
        if (!string.IsNullOrWhiteSpace(Cost)) decimal.TryParse(Cost, out parsedCost);

        var log = new ServiceLog
        {
            MotorcycleId = Bike.Id,
            Category = IsCustom ? MaintenanceCategory.Custom : SelectedCategory,
            CustomReminderId = CustomReminder?.Id,
            CustomTitle = CustomReminder?.Title,
            PerformedOn = PerformedOn,
            OdometerKm = OdometerKm,
            EngineHours = EngineHours,
            PerformedBy = PerformedBy,
            Cost = parsedCost,
            Notes = Notes
        };
        await _db.SaveServiceLogAsync(log);

        bool bikeUpdated = false;
        if (OdometerKm > Bike.CurrentMileageKm)
        {
            Bike.CurrentMileageKm = OdometerKm;
            bikeUpdated = true;
        }
        if (EngineHours > Bike.CurrentEngineHours)
        {
            Bike.CurrentEngineHours = EngineHours;
            bikeUpdated = true;
        }
        if (bikeUpdated)
        {
            Bike.LastOdometerUpdate = DateTime.Today;
            await _db.SaveMotorcycleAsync(Bike);
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
