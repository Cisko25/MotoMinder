using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotoMinder.Models;
using MotoMinder.Services;
using MotoMinder.Views;

namespace MotoMinder.ViewModels;

[QueryProperty(nameof(BikeId), "bikeId")]
public partial class AddBikeViewModel : BaseViewModel
{
    private const string CustomBrandKey = "Other / Custom";
    private const string CustomModelKey = "Custom entry";

    private readonly MotoMinderDatabase _db;
    private readonly NotificationService _notifications;

    public AddBikeViewModel(MotoMinderDatabase db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
        Title = "Add Motorcycle";
        Brands = new ObservableCollection<string>(MaintenanceCatalog.Brands);
        Models = new ObservableCollection<string>();
        DriveTypes = new ObservableCollection<string>(MaintenanceCatalog.DriveTypes);
        Categories = new ObservableCollection<BikeCategory>(MaintenanceCatalog.Categories);
        TrackingModes = new ObservableCollection<TrackingMode> { TrackingMode.Kilometers, TrackingMode.Hours };
    }

    public ObservableCollection<string> Brands { get; }
    public ObservableCollection<string> Models { get; }
    public ObservableCollection<string> DriveTypes { get; }
    public ObservableCollection<BikeCategory> Categories { get; }
    public ObservableCollection<TrackingMode> TrackingModes { get; }

    [ObservableProperty]
    private int _bikeId;

    [ObservableProperty]
    private string? _nickname;

    [ObservableProperty]
    private string? _selectedBrand;

    [ObservableProperty]
    private string? _selectedModel;

    [ObservableProperty]
    private string? _customBrand;

    [ObservableProperty]
    private string? _customModel;

    [ObservableProperty]
    private bool _isCustomBrand;

    [ObservableProperty]
    private int _year = DateTime.Today.Year;

    [ObservableProperty]
    private int _currentMileageKm;

    [ObservableProperty]
    private int _currentEngineHours;

    [ObservableProperty]
    private DateTime _purchaseDate = DateTime.Today;

    [ObservableProperty]
    private string _selectedDriveType = "Chain";

    [ObservableProperty]
    private BikeCategory _selectedCategory = BikeCategory.Naked;

    [ObservableProperty]
    private TrackingMode _selectedTrackingMode = TrackingMode.Kilometers;

    [ObservableProperty]
    private string? _plateNumber;

    [ObservableProperty]
    private string? _notes;

    [ObservableProperty]
    private bool _isEditing;

    public bool UsesHours => SelectedTrackingMode == TrackingMode.Hours;

    partial void OnSelectedTrackingModeChanged(TrackingMode value) => OnPropertyChanged(nameof(UsesHours));

    partial void OnSelectedBrandChanged(string? value)
    {
        Models.Clear();
        IsCustomBrand = string.Equals(value, CustomBrandKey, StringComparison.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(value)) return;
        foreach (var model in MaintenanceCatalog.ModelsFor(value))
        {
            Models.Add(model);
        }
    }

    partial void OnSelectedModelChanged(string? value)
    {
        if (IsEditing) return;
        if (string.IsNullOrWhiteSpace(SelectedBrand) || string.IsNullOrWhiteSpace(value)) return;
        if (string.Equals(value, CustomModelKey, StringComparison.OrdinalIgnoreCase)) return;

        var guessedCategory = MaintenanceCatalog.GuessCategoryFor(SelectedBrand, value);
        var guessedDrive = MaintenanceCatalog.GuessDriveTypeFor(SelectedBrand, value);

        SelectedCategory = guessedCategory;
        SelectedDriveType = MaintenanceCatalog.DriveTypes.Contains(guessedDrive) ? guessedDrive : "Chain";

        if (guessedCategory is BikeCategory.Motocross or BikeCategory.Enduro)
        {
            SelectedTrackingMode = TrackingMode.Hours;
        }
    }

    partial void OnBikeIdChanged(int value)
    {
        if (value > 0)
        {
            _ = LoadBikeAsync(value);
        }
    }

    private async Task LoadBikeAsync(int id)
    {
        var bike = await _db.GetMotorcycleAsync(id);
        if (bike is null) return;

        IsEditing = true;
        Title = "Edit Motorcycle";
        Nickname = bike.Nickname;

        if (bike.IsCustomModel)
        {
            SelectedBrand = CustomBrandKey;
            CustomBrand = bike.Brand;
            CustomModel = bike.Model;
            SelectedModel = CustomModelKey;
        }
        else
        {
            SelectedBrand = bike.Brand;
            SelectedModel = bike.Model;
        }

        Year = bike.Year;
        CurrentMileageKm = bike.CurrentMileageKm;
        CurrentEngineHours = bike.CurrentEngineHours;
        PurchaseDate = bike.PurchaseDate;
        SelectedDriveType = MaintenanceCatalog.DriveTypes.Contains(bike.DriveType) ? bike.DriveType : "Chain";
        SelectedCategory = bike.Category;
        SelectedTrackingMode = bike.TrackingMode;
        PlateNumber = bike.PlateNumber;
        Notes = bike.Notes;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        string brand;
        string model;
        bool customModel = false;

        if (IsCustomBrand)
        {
            if (string.IsNullOrWhiteSpace(CustomBrand) || string.IsNullOrWhiteSpace(CustomModel))
            {
                await Shell.Current.DisplayAlert("Missing info", "Enter a brand and model.", "OK");
                return;
            }
            brand = CustomBrand!.Trim();
            model = CustomModel!.Trim();
            customModel = true;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(SelectedBrand) || string.IsNullOrWhiteSpace(SelectedModel))
            {
                await Shell.Current.DisplayAlert("Missing info", "Pick a brand and model.", "OK");
                return;
            }
            brand = SelectedBrand!;
            model = SelectedModel!;
        }

        if (Year < 1970 || Year > DateTime.Today.Year + 1)
        {
            await Shell.Current.DisplayAlert("Check year", "Enter a valid model year.", "OK");
            return;
        }

        var isNewBike = BikeId == 0;

        var bike = new Motorcycle
        {
            Id = BikeId,
            Nickname = Nickname ?? string.Empty,
            Brand = brand,
            Model = model,
            Year = Year,
            CurrentMileageKm = CurrentMileageKm,
            CurrentEngineHours = CurrentEngineHours,
            PurchaseDate = PurchaseDate,
            LastOdometerUpdate = DateTime.Today,
            DriveType = SelectedDriveType,
            Category = SelectedCategory,
            TrackingMode = SelectedTrackingMode,
            IsCustomModel = customModel,
            PlateNumber = PlateNumber,
            Notes = Notes
        };

        await _db.SaveMotorcycleAsync(bike);

        if (isNewBike)
        {
            _ = _notifications.NotifyBikeAddedAsync(bike);

            var savedBikes = await _db.GetMotorcyclesAsync();
            var savedBike = savedBikes.FirstOrDefault(b =>
                b.Brand == bike.Brand && b.Model == bike.Model && b.Year == bike.Year);

            if (savedBike is not null)
            {
                var runAssessment = await Shell.Current.DisplayAlert(
                    "Assess maintenance history?",
                    "Tell us when you last did each service so upcoming reminders are accurate. You can skip and do it later.",
                    "Assess now",
                    "Skip");

                if (runAssessment)
                {
                    await Shell.Current.GoToAsync($"../{nameof(AssessmentPage)}?bikeId={savedBike.Id}");
                    return;
                }
            }
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
