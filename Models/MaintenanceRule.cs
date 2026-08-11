namespace MotoMinder.Models;

public class MaintenanceRule
{
    public MaintenanceCategory Category { get; init; }

    public string Title { get; init; } = string.Empty;

    public int? EveryKm { get; init; }

    public int? EveryHours { get; init; }

    public int? EveryMonths { get; init; }

    public int? FirstAtKm { get; init; }

    public int? FirstAtHours { get; init; }

    public int? FirstAtMonths { get; init; }

    public string IconAsset { get; init; } = "mm_wrench.png";

    public string? Notes { get; init; }

    public string BuildIntervalDescription(TrackingMode mode)
    {
        var parts = new List<string>();
        if (mode == TrackingMode.Hours && EveryHours.HasValue)
        {
            parts.Add($"{EveryHours.Value:N0} hr");
        }
        else if (EveryKm.HasValue)
        {
            parts.Add($"{EveryKm.Value:N0} km");
        }
        if (EveryMonths.HasValue)
        {
            parts.Add(EveryMonths.Value == 12 ? "1 year" : $"{EveryMonths.Value} mo");
        }
        return parts.Count == 0 ? "As needed" : "Every " + string.Join(" or ", parts);
    }
}

public class ModelSpec
{
    public string Brand { get; init; } = string.Empty;

    public string Model { get; init; } = string.Empty;

    public int? YearFrom { get; init; }

    public int? YearTo { get; init; }

    public string DriveType { get; init; } = "Chain";

    public BikeCategory Category { get; init; } = BikeCategory.Naked;

    public IReadOnlyList<MaintenanceRule> Rules { get; init; } = Array.Empty<MaintenanceRule>();

    public bool Matches(string brand, string model, int year)
    {
        if (!string.Equals(Brand, brand, StringComparison.OrdinalIgnoreCase)) return false;
        if (!string.Equals(Model, model, StringComparison.OrdinalIgnoreCase)) return false;
        if (YearFrom.HasValue && year < YearFrom.Value) return false;
        if (YearTo.HasValue && year > YearTo.Value) return false;
        return true;
    }
}
