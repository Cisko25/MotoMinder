using MotoMinder.Models;

namespace MotoMinder.Services;

public class ScheduleService
{
    private readonly MotoMinderDatabase _db;

    private const int DueSoonKmThreshold = 500;
    private const int DueSoonHoursThreshold = 3;
    private const int DueSoonDaysThreshold = 30;

    public ScheduleService(MotoMinderDatabase db)
    {
        _db = db;
    }

    public async Task<List<ScheduleItem>> BuildScheduleAsync(Motorcycle bike)
    {
        var rules = MaintenanceCatalog.RulesFor(bike);
        var logs = await _db.GetServiceLogsAsync(bike.Id);
        var customReminders = await _db.GetCustomRemindersAsync(bike.Id);
        var today = DateTime.Today;
        var items = new List<ScheduleItem>();

        foreach (var rule in rules)
        {
            items.Add(BuildFromRule(bike, rule, logs, today));
        }

        foreach (var reminder in customReminders)
        {
            items.Add(BuildFromCustom(bike, reminder, logs, today));
        }

        return items
            .OrderBy(i => i.Status switch
            {
                ServiceStatus.Overdue => 0,
                ServiceStatus.DueSoon => 1,
                _ => 2
            })
            .ThenBy(i => bike.UsesHours
                ? (i.HoursRemaining ?? int.MaxValue)
                : (i.KmRemaining ?? int.MaxValue))
            .ThenBy(i => i.DaysRemaining ?? int.MaxValue)
            .ToList();
    }

    private ScheduleItem BuildFromRule(Motorcycle bike, MaintenanceRule rule, List<ServiceLog> logs, DateTime today)
    {
        var lastLog = logs
            .Where(l => l.Category == rule.Category && !l.CustomReminderId.HasValue)
            .OrderByDescending(l => l.PerformedOn)
            .FirstOrDefault();

        int? nextDueAtKm = ComputeNextKm(rule.EveryKm, rule.FirstAtKm, lastLog?.OdometerKm);
        int? nextDueAtHours = ComputeNextHours(rule.EveryHours, rule.FirstAtHours, lastLog?.EngineHours);
        DateTime? nextDueOn = ComputeNextDate(rule.EveryMonths, rule.FirstAtMonths, lastLog?.PerformedOn, bike.PurchaseDate);

        int? kmRemaining = nextDueAtKm.HasValue ? nextDueAtKm.Value - bike.CurrentMileageKm : null;
        int? hoursRemaining = nextDueAtHours.HasValue ? nextDueAtHours.Value - bike.CurrentEngineHours : null;
        int? daysRemaining = nextDueOn.HasValue ? (int)(nextDueOn.Value - today).TotalDays : null;

        var status = DetermineStatus(bike.UsesHours, kmRemaining, hoursRemaining, daysRemaining);

        return new ScheduleItem
        {
            MotorcycleId = bike.Id,
            Category = rule.Category,
            Title = rule.Title,
            IconAsset = rule.IconAsset,
            IntervalDescription = rule.BuildIntervalDescription(bike.TrackingMode),
            NextDueAtKm = nextDueAtKm,
            NextDueAtHours = nextDueAtHours,
            NextDueOn = nextDueOn,
            CurrentKm = bike.CurrentMileageKm,
            CurrentHours = bike.CurrentEngineHours,
            KmRemaining = kmRemaining,
            HoursRemaining = hoursRemaining,
            DaysRemaining = daysRemaining,
            Status = status,
            TrackingMode = bike.TrackingMode,
            LastPerformedOn = lastLog?.PerformedOn,
            LastPerformedAtKm = lastLog?.OdometerKm,
            LastPerformedAtHours = lastLog?.EngineHours,
            Notes = rule.Notes
        };
    }

    private ScheduleItem BuildFromCustom(Motorcycle bike, CustomReminder reminder, List<ServiceLog> logs, DateTime today)
    {
        var lastLog = logs
            .Where(l => l.CustomReminderId == reminder.Id)
            .OrderByDescending(l => l.PerformedOn)
            .FirstOrDefault();

        int? nextDueAtKm = ComputeNextKm(reminder.EveryKm, null, lastLog?.OdometerKm);
        int? nextDueAtHours = ComputeNextHours(reminder.EveryHours, null, lastLog?.EngineHours);
        DateTime? nextDueOn = ComputeNextDate(reminder.EveryMonths, null, lastLog?.PerformedOn, bike.PurchaseDate);

        int? kmRemaining = nextDueAtKm.HasValue ? nextDueAtKm.Value - bike.CurrentMileageKm : null;
        int? hoursRemaining = nextDueAtHours.HasValue ? nextDueAtHours.Value - bike.CurrentEngineHours : null;
        int? daysRemaining = nextDueOn.HasValue ? (int)(nextDueOn.Value - today).TotalDays : null;

        var parts = new List<string>();
        if (bike.UsesHours && reminder.EveryHours.HasValue) parts.Add($"{reminder.EveryHours.Value:N0} hr");
        else if (reminder.EveryKm.HasValue) parts.Add($"{reminder.EveryKm.Value:N0} km");
        if (reminder.EveryMonths.HasValue) parts.Add(reminder.EveryMonths.Value == 12 ? "1 year" : $"{reminder.EveryMonths.Value} mo");
        var interval = parts.Count == 0 ? "As needed" : "Every " + string.Join(" or ", parts);

        var status = DetermineStatus(bike.UsesHours, kmRemaining, hoursRemaining, daysRemaining);

        return new ScheduleItem
        {
            MotorcycleId = bike.Id,
            Category = MaintenanceCategory.Custom,
            CustomReminderId = reminder.Id,
            Title = reminder.Title,
            IconAsset = string.IsNullOrWhiteSpace(reminder.IconAsset) ? "mm_wrench.png" : reminder.IconAsset,
            IntervalDescription = interval,
            NextDueAtKm = nextDueAtKm,
            NextDueAtHours = nextDueAtHours,
            NextDueOn = nextDueOn,
            CurrentKm = bike.CurrentMileageKm,
            CurrentHours = bike.CurrentEngineHours,
            KmRemaining = kmRemaining,
            HoursRemaining = hoursRemaining,
            DaysRemaining = daysRemaining,
            Status = status,
            TrackingMode = bike.TrackingMode,
            LastPerformedOn = lastLog?.PerformedOn,
            LastPerformedAtKm = lastLog?.OdometerKm,
            LastPerformedAtHours = lastLog?.EngineHours,
            Notes = reminder.Notes
        };
    }

    private static int? ComputeNextKm(int? interval, int? firstAt, int? lastAt)
    {
        if (!interval.HasValue) return null;
        if (lastAt.HasValue) return lastAt.Value + interval.Value;
        return firstAt ?? interval.Value;
    }

    private static int? ComputeNextHours(int? interval, int? firstAt, int? lastAt)
    {
        if (!interval.HasValue) return null;
        if (lastAt.HasValue) return lastAt.Value + interval.Value;
        return firstAt ?? interval.Value;
    }

    private static DateTime? ComputeNextDate(int? intervalMonths, int? firstAtMonths, DateTime? lastAt, DateTime purchase)
    {
        if (intervalMonths.HasValue)
        {
            var anchor = lastAt ?? purchase;
            return anchor.AddMonths(intervalMonths.Value);
        }
        if (firstAtMonths.HasValue && lastAt is null)
        {
            return purchase.AddMonths(firstAtMonths.Value);
        }
        return null;
    }

    private static ServiceStatus DetermineStatus(bool useHours, int? kmRemaining, int? hoursRemaining, int? daysRemaining)
    {
        bool anyOverdue =
            (!useHours && kmRemaining.HasValue && kmRemaining.Value < 0)
            || (useHours && hoursRemaining.HasValue && hoursRemaining.Value < 0)
            || (daysRemaining.HasValue && daysRemaining.Value < 0);
        if (anyOverdue) return ServiceStatus.Overdue;

        bool anyDueSoon =
            (!useHours && kmRemaining.HasValue && kmRemaining.Value <= DueSoonKmThreshold)
            || (useHours && hoursRemaining.HasValue && hoursRemaining.Value <= DueSoonHoursThreshold)
            || (daysRemaining.HasValue && daysRemaining.Value <= DueSoonDaysThreshold);
        if (anyDueSoon) return ServiceStatus.DueSoon;

        return ServiceStatus.OnTrack;
    }
}
