using SQLite;

namespace MotoMinder.Models;

public class CustomReminder
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int MotorcycleId { get; set; }

    public string Title { get; set; } = string.Empty;

    public int? EveryKm { get; set; }

    public int? EveryHours { get; set; }

    public int? EveryMonths { get; set; }

    public string IconAsset { get; set; } = "mm_wrench.png";

    public string? Notes { get; set; }
}
