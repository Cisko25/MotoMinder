namespace MotoMinder.Models;

public class ScheduleItem
{
    public int MotorcycleId { get; init; }

    public MaintenanceCategory Category { get; init; }

    public int? CustomReminderId { get; init; }

    public string Title { get; init; } = string.Empty;

    public string IconAsset { get; init; } = "mm_wrench.png";

    public string IntervalDescription { get; init; } = string.Empty;

    public int? NextDueAtKm { get; init; }

    public int? NextDueAtHours { get; init; }

    public DateTime? NextDueOn { get; init; }

    public int? CurrentKm { get; init; }

    public int? CurrentHours { get; init; }

    public int? KmRemaining { get; init; }

    public int? HoursRemaining { get; init; }

    public int? DaysRemaining { get; init; }

    public ServiceStatus Status { get; init; }

    public TrackingMode TrackingMode { get; init; }

    public DateTime? LastPerformedOn { get; init; }

    public int? LastPerformedAtKm { get; init; }

    public int? LastPerformedAtHours { get; init; }

    public string? Notes { get; init; }

    public string StatusLabel => Status switch
    {
        ServiceStatus.Overdue => "OVERDUE",
        ServiceStatus.DueSoon => "DUE SOON",
        _ => "ON TRACK"
    };

    public string DueSummary
    {
        get
        {
            var chunks = new List<string>();
            if (TrackingMode == TrackingMode.Hours && HoursRemaining.HasValue)
            {
                chunks.Add(HoursRemaining.Value >= 0
                    ? $"in {HoursRemaining.Value:N0} hr"
                    : $"{Math.Abs(HoursRemaining.Value):N0} hr overdue");
            }
            else if (KmRemaining.HasValue)
            {
                chunks.Add(KmRemaining.Value >= 0
                    ? $"in {KmRemaining.Value:N0} km"
                    : $"{Math.Abs(KmRemaining.Value):N0} km overdue");
            }
            if (DaysRemaining.HasValue)
            {
                chunks.Add(DaysRemaining.Value >= 0
                    ? $"in {DaysRemaining.Value} d"
                    : $"{Math.Abs(DaysRemaining.Value)} d overdue");
            }
            return chunks.Count == 0 ? "No due date" : string.Join(" · ", chunks);
        }
    }
}
