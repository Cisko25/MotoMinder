using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotoMinder.Models;
using MotoMinder.Services;

namespace MotoMinder.ViewModels;

[QueryProperty(nameof(BikeId), "bikeId")]
[QueryProperty(nameof(ReminderId), "reminderId")]
public partial class CustomReminderViewModel : BaseViewModel
{
    private readonly MotoMinderDatabase _db;

    [ObservableProperty]
    private int _bikeId;

    [ObservableProperty]
    private int _reminderId;

    [ObservableProperty]
    private Motorcycle? _bike;

    [ObservableProperty]
    private string? _reminderTitle;

    [ObservableProperty]
    private int? _everyKm;

    [ObservableProperty]
    private int? _everyHours;

    [ObservableProperty]
    private int? _everyMonths;

    [ObservableProperty]
    private string? _notes;

    public bool UsesHours => Bike?.UsesHours ?? false;

    public CustomReminderViewModel(MotoMinderDatabase db)
    {
        _db = db;
        Title = "Custom reminder";
    }

    partial void OnBikeIdChanged(int value)
    {
        if (value > 0) _ = LoadAsync();
    }

    partial void OnReminderIdChanged(int value)
    {
        if (value > 0) _ = LoadAsync();
    }

    partial void OnBikeChanged(Motorcycle? value) => OnPropertyChanged(nameof(UsesHours));

    private async Task LoadAsync()
    {
        if (BikeId <= 0) return;
        Bike = await _db.GetMotorcycleAsync(BikeId);

        if (ReminderId > 0)
        {
            var reminders = await _db.GetCustomRemindersAsync(BikeId);
            var reminder = reminders.FirstOrDefault(r => r.Id == ReminderId);
            if (reminder is not null)
            {
                Title = "Edit reminder";
                ReminderTitle = reminder.Title;
                EveryKm = reminder.EveryKm;
                EveryHours = reminder.EveryHours;
                EveryMonths = reminder.EveryMonths;
                Notes = reminder.Notes;
            }
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(ReminderTitle))
        {
            await Shell.Current.DisplayAlert("Missing info", "Give this reminder a name.", "OK");
            return;
        }

        if (!EveryKm.HasValue && !EveryHours.HasValue && !EveryMonths.HasValue)
        {
            await Shell.Current.DisplayAlert("Missing interval", "Set at least one interval (km, hours, or months).", "OK");
            return;
        }

        var reminder = new CustomReminder
        {
            Id = ReminderId,
            MotorcycleId = BikeId,
            Title = ReminderTitle!.Trim(),
            EveryKm = EveryKm,
            EveryHours = EveryHours,
            EveryMonths = EveryMonths,
            Notes = Notes,
            IconAsset = "mm_wrench.png"
        };
        await _db.SaveCustomReminderAsync(reminder);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
