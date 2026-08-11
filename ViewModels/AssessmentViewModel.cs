using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotoMinder.Models;
using MotoMinder.Services;

namespace MotoMinder.ViewModels;

[QueryProperty(nameof(BikeId), "bikeId")]
public partial class AssessmentViewModel : BaseViewModel
{
    private readonly MotoMinderDatabase _db;

    public ObservableCollection<AssessmentRowViewModel> Rows { get; } = new();

    [ObservableProperty]
    private int _bikeId;

    [ObservableProperty]
    private Motorcycle? _bike;

    [ObservableProperty]
    private int _knownCount;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _guessedCount;

    [ObservableProperty]
    private bool _canUndoGuess;

    public bool HasGuessed => GuessedCount > 0;

    partial void OnGuessedCountChanged(int value) => OnPropertyChanged(nameof(HasGuessed));

    private readonly List<RowSnapshot> _lastGuessSnapshots = new();

    public AssessmentViewModel(MotoMinderDatabase db)
    {
        _db = db;
        Title = "Assessment";
    }

    partial void OnBikeIdChanged(int value)
    {
        if (value > 0) _ = LoadAsync();
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (BikeId <= 0) return;
        try
        {
            IsBusy = true;
            Bike = await _db.GetMotorcycleAsync(BikeId);
            if (Bike is null) return;

            Title = $"Assess {Bike.DisplayName}";
            Rows.Clear();

            var rules = MaintenanceCatalog.RulesFor(Bike);
            var existingLogs = await _db.GetServiceLogsAsync(Bike.Id);
            var bikeStart = InferBikeStartDate(Bike);

            foreach (var rule in rules)
            {
                var lastLog = existingLogs
                    .Where(l => l.Category == rule.Category && !l.CustomReminderId.HasValue)
                    .OrderByDescending(l => l.PerformedOn)
                    .FirstOrDefault();

                var row = new AssessmentRowViewModel
                {
                    Category = rule.Category,
                    Title = rule.Title,
                    IconAsset = rule.IconAsset,
                    IntervalDescription = rule.BuildIntervalDescription(Bike.TrackingMode),
                    Notes = rule.Notes,
                    UsesHours = Bike.UsesHours,
                    IsKnown = lastLog is not null,
                    LastDoneOn = lastLog?.PerformedOn ?? DateTime.Today,
                    LastDoneAtKm = lastLog?.OdometerKm ?? Bike.CurrentMileageKm,
                    LastDoneAtHours = lastLog?.EngineHours ?? Bike.CurrentEngineHours,
                    ExistingLogId = lastLog?.Id ?? 0,
                    EveryKm = rule.EveryKm,
                    EveryHours = rule.EveryHours,
                    EveryMonths = rule.EveryMonths,
                    FirstAtKm = rule.FirstAtKm,
                    FirstAtHours = rule.FirstAtHours,
                    FirstAtMonths = rule.FirstAtMonths,
                    CurrentKm = Bike.CurrentMileageKm,
                    CurrentHours = Bike.CurrentEngineHours,
                    BikeStartDate = bikeStart
                };
                Rows.Add(row);
            }

            RecomputeCounters();
            foreach (var row in Rows)
            {
                row.PropertyChanged += OnRowPropertyChanged;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OnRowPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AssessmentRowViewModel.IsKnown)
            || e.PropertyName == nameof(AssessmentRowViewModel.IsGuessed))
        {
            RecomputeCounters();
        }
    }

    private void RecomputeCounters()
    {
        KnownCount = Rows.Count(r => r.IsKnown);
        TotalCount = Rows.Count;
        GuessedCount = Rows.Count(r => r.IsGuessed);
    }

    [RelayCommand]
    private async Task GuessAllAsync()
    {
        if (Bike is null) return;

        _lastGuessSnapshots.Clear();
        var seeded = 0;
        foreach (var row in Rows)
        {
            if (row.IsKnown && !row.IsGuessed) continue;
            var snapshot = RowSnapshot.Capture(row);
            if (row.TryApplyGuess())
            {
                _lastGuessSnapshots.Add(snapshot);
                seeded++;
            }
        }
        CanUndoGuess = _lastGuessSnapshots.Count > 0;
        RecomputeCounters();

        var message = seeded == 0
            ? "This bike is too new — none of the factory intervals have come around yet. Fill rows in manually or just save as-is."
            : $"Seeded {seeded} row(s) assuming previous owners followed the factory schedule. Please skim the guessed rows and correct anything that doesn't match reality. Tap Undo guess to revert.";
        await Shell.Current.DisplayAlert("Guess complete", message, "OK");
    }

    [RelayCommand]
    private void UndoGuess()
    {
        var reverted = 0;
        foreach (var snap in _lastGuessSnapshots)
        {
            // Only revert rows the rider hasn't already adopted (still marked as guessed).
            if (snap.Row.IsGuessed)
            {
                snap.Restore();
                reverted++;
            }
        }
        _lastGuessSnapshots.Clear();
        CanUndoGuess = false;
        RecomputeCounters();

        if (reverted == 0)
        {
            _ = Shell.Current.DisplayAlert(
                "Nothing to undo",
                "You've already adopted or edited the guessed rows.",
                "OK");
        }
    }

    [RelayCommand]
    private async Task ClearGuessesAsync()
    {
        var confirm = await Shell.Current.DisplayAlert(
            "Clear all rows?",
            "Turn every row back to \"unknown\". You can start filling them in manually or run Guess for me again.",
            "Clear", "Cancel");
        if (!confirm) return;

        foreach (var row in Rows)
        {
            row.IsKnown = false;
            row.IsGuessed = false;
        }
        _lastGuessSnapshots.Clear();
        CanUndoGuess = false;
        RecomputeCounters();
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Bike is null) return;

        foreach (var row in Rows.Where(r => r.IsKnown))
        {
            var noteSuffix = row.IsGuessed ? "guessed" : "user-entered";
            var log = new ServiceLog
            {
                Id = row.ExistingLogId,
                MotorcycleId = Bike.Id,
                Category = row.Category,
                PerformedOn = row.LastDoneOn,
                OdometerKm = row.LastDoneAtKm,
                EngineHours = row.LastDoneAtHours,
                Notes = row.ExistingLogId > 0
                    ? $"Baseline (updated, {noteSuffix})"
                    : $"Baseline from initial assessment ({noteSuffix})",
                PerformedBy = "Baseline"
            };
            await _db.SaveServiceLogAsync(log);
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task SkipAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private sealed class RowSnapshot
    {
        public AssessmentRowViewModel Row { get; init; } = null!;
        public bool WasKnown { get; init; }
        public bool WasGuessed { get; init; }
        public DateTime LastDoneOn { get; init; }
        public int LastDoneAtKm { get; init; }
        public int LastDoneAtHours { get; init; }

        public static RowSnapshot Capture(AssessmentRowViewModel row) => new()
        {
            Row = row,
            WasKnown = row.IsKnown,
            WasGuessed = row.IsGuessed,
            LastDoneOn = row.LastDoneOn,
            LastDoneAtKm = row.LastDoneAtKm,
            LastDoneAtHours = row.LastDoneAtHours
        };

        public void Restore()
        {
            Row.LastDoneOn = LastDoneOn;
            Row.LastDoneAtKm = LastDoneAtKm;
            Row.LastDoneAtHours = LastDoneAtHours;
            Row.IsGuessed = WasGuessed;
            Row.IsKnown = WasKnown;
        }
    }

    private static DateTime InferBikeStartDate(Motorcycle bike)
    {
        DateTime candidate = DateTime.Today;
        if (bike.Year > 1900)
        {
            candidate = new DateTime(bike.Year, 1, 1);
        }
        if (bike.PurchaseDate.Year > 1900 && bike.PurchaseDate < candidate)
        {
            candidate = bike.PurchaseDate;
        }
        if (candidate > DateTime.Today) candidate = DateTime.Today;
        return candidate;
    }
}

public partial class AssessmentRowViewModel : ObservableObject
{
    public MaintenanceCategory Category { get; init; }

    public string Title { get; init; } = string.Empty;

    public string IconAsset { get; init; } = "mm_wrench.png";

    public string IntervalDescription { get; init; } = string.Empty;

    public string? Notes { get; init; }

    public int ExistingLogId { get; init; }

    public bool UsesHours { get; init; }

    public int? EveryKm { get; init; }
    public int? EveryHours { get; init; }
    public int? EveryMonths { get; init; }
    public int? FirstAtKm { get; init; }
    public int? FirstAtHours { get; init; }
    public int? FirstAtMonths { get; init; }

    public int CurrentKm { get; init; }
    public int CurrentHours { get; init; }
    public DateTime BikeStartDate { get; init; } = DateTime.Today;

    public string UsageLabel => UsesHours ? "At hours" : "At mileage (km)";

    [ObservableProperty]
    private bool _isKnown;

    [ObservableProperty]
    private bool _isGuessed;

    [ObservableProperty]
    private DateTime _lastDoneOn = DateTime.Today;

    [ObservableProperty]
    private int _lastDoneAtKm;

    [ObservableProperty]
    private int _lastDoneAtHours;

    [RelayCommand]
    private void MarkDoneToday()
    {
        LastDoneOn = DateTime.Today;
        LastDoneAtKm = CurrentKm;
        LastDoneAtHours = CurrentHours;
        IsGuessed = false;
        IsKnown = true;
    }

    /// <summary>
    /// Back-solves the most recent past service assuming the bike was
    /// maintained on the factory schedule. Returns false if the bike is
    /// too new for this item to have been serviced yet.
    /// </summary>
    public bool TryApplyGuess()
    {
        int? guessedKm = null;
        int? guessedHours = null;
        DateTime? guessedDate = null;

        if (UsesHours && EveryHours.HasValue)
        {
            var firstAt = FirstAtHours ?? EveryHours.Value;
            if (CurrentHours >= firstAt)
            {
                var multiples = (CurrentHours - firstAt) / EveryHours.Value;
                guessedHours = firstAt + multiples * EveryHours.Value;
            }
        }
        else if (!UsesHours && EveryKm.HasValue)
        {
            var firstAt = FirstAtKm ?? EveryKm.Value;
            if (CurrentKm >= firstAt)
            {
                var multiples = (CurrentKm - firstAt) / EveryKm.Value;
                guessedKm = firstAt + multiples * EveryKm.Value;
            }
        }

        if (EveryMonths.HasValue)
        {
            var monthsSinceStart = (int)Math.Floor((DateTime.Today - BikeStartDate).TotalDays / 30.4);
            var firstAt = FirstAtMonths ?? EveryMonths.Value;
            if (monthsSinceStart >= firstAt)
            {
                var multiples = (monthsSinceStart - firstAt) / EveryMonths.Value;
                var monthsAgo = firstAt + multiples * EveryMonths.Value;
                var proposed = BikeStartDate.AddMonths(monthsAgo);
                if (proposed > DateTime.Today) proposed = DateTime.Today;
                if (proposed < BikeStartDate) proposed = BikeStartDate;
                guessedDate = proposed;
            }
        }

        if (guessedKm is null && guessedHours is null && guessedDate is null)
        {
            return false;
        }

        if (guessedDate is not null)
        {
            LastDoneOn = guessedDate.Value;
        }
        else
        {
            // Roughly place the date by assuming usage accumulated linearly.
            var totalDays = Math.Max(1.0, (DateTime.Today - BikeStartDate).TotalDays);
            double fraction = 1;
            if (UsesHours && guessedHours is not null && CurrentHours > 0)
            {
                fraction = (double)guessedHours.Value / CurrentHours;
            }
            else if (!UsesHours && guessedKm is not null && CurrentKm > 0)
            {
                fraction = (double)guessedKm.Value / CurrentKm;
            }
            var proposed = BikeStartDate.AddDays(totalDays * fraction);
            if (proposed > DateTime.Today) proposed = DateTime.Today;
            if (proposed < BikeStartDate) proposed = BikeStartDate;
            LastDoneOn = proposed;
        }

        LastDoneAtKm = guessedKm ?? CurrentKm;
        LastDoneAtHours = guessedHours ?? CurrentHours;
        IsGuessed = true;
        IsKnown = true;
        return true;
    }
}
