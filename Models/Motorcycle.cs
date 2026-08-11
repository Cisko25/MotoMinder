using SQLite;

namespace MotoMinder.Models;

public class Motorcycle
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nickname { get; set; } = string.Empty;

    [Indexed]
    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public int CurrentMileageKm { get; set; }

    public int CurrentEngineHours { get; set; }

    public DateTime PurchaseDate { get; set; } = DateTime.Today;

    public DateTime LastOdometerUpdate { get; set; } = DateTime.Today;

    public string DriveType { get; set; } = "Chain";

    public BikeCategory Category { get; set; } = BikeCategory.Naked;

    public TrackingMode TrackingMode { get; set; } = TrackingMode.Kilometers;

    public bool IsCustomModel { get; set; }

    public string? PlateNumber { get; set; }

    public string? Notes { get; set; }

    [Ignore]
    public string DisplayName =>
        string.IsNullOrWhiteSpace(Nickname)
            ? $"{Year} {Brand} {Model}".Trim()
            : Nickname;

    [Ignore]
    public string SubtitleLine => $"{Year} {Brand} {Model}".Trim();

    [Ignore]
    public bool UsesHours => TrackingMode == TrackingMode.Hours;

    [Ignore]
    public string UsageUnit => UsesHours ? "hr" : "km";

    [Ignore]
    public int CurrentUsage => UsesHours ? CurrentEngineHours : CurrentMileageKm;

    [Ignore]
    public string UsageDisplay => UsesHours
        ? $"{CurrentEngineHours:N0} hr"
        : $"{CurrentMileageKm:N0} km";

    /// <summary>
    /// Category-specific silhouette that also looks good on dark tiles
    /// (white body, crimson accents, amber highlights).
    /// </summary>
    [Ignore]
    public string IconAsset => Category switch
    {
        BikeCategory.Sport            => "mm_bike_sport.png",
        BikeCategory.Cafe             => "mm_bike_sport.png",
        BikeCategory.Naked            => "mm_bike_naked.png",
        BikeCategory.Vintage          => "mm_bike_naked.png",
        BikeCategory.Cruiser          => "mm_bike_cruiser.png",
        BikeCategory.Touring          => "mm_bike_adv.png",
        BikeCategory.Adventure        => "mm_bike_adv.png",
        BikeCategory.DualSport        => "mm_bike_adv.png",
        BikeCategory.Motocross        => "mm_bike_mx.png",
        BikeCategory.Enduro           => "mm_bike_mx.png",
        BikeCategory.ScooterCvt       => "mm_bike_scooter.png",
        BikeCategory.Underbone        => "mm_bike_scooter.png",
        BikeCategory.Mini             => "mm_bike_scooter.png",
        BikeCategory.Electric         => "mm_bike_electric.png",
        BikeCategory.Trike            => "mm_bike_cruiser.png",
        _                             => "mm_bike_naked.png"
    };
}
