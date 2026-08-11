using SQLite;

namespace MotoMinder.Models;

public class ServiceLog
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int MotorcycleId { get; set; }

    public MaintenanceCategory Category { get; set; }

    public int? CustomReminderId { get; set; }

    public string? CustomTitle { get; set; }

    public DateTime PerformedOn { get; set; } = DateTime.Today;

    public int OdometerKm { get; set; }

    public int EngineHours { get; set; }

    public string? Notes { get; set; }

    public decimal Cost { get; set; }

    public string? PerformedBy { get; set; }
}
