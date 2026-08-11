using SQLite;

namespace MotoMinder.Models;

public class ServiceManual
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int MotorcycleId { get; set; }

    public string Title { get; set; } = string.Empty;

    public ManualKind Kind { get; set; } = ManualKind.OwnerManual;

    public string FileName { get; set; } = string.Empty;

    public string StoredPath { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DateTime AddedOn { get; set; } = DateTime.Today;

    public string? MimeType { get; set; }

    public string? Notes { get; set; }

    [Ignore]
    public string FileSizeDisplay
    {
        get
        {
            if (FileSizeBytes < 1024) return $"{FileSizeBytes} B";
            if (FileSizeBytes < 1024L * 1024) return $"{FileSizeBytes / 1024.0:0.#} KB";
            if (FileSizeBytes < 1024L * 1024 * 1024) return $"{FileSizeBytes / (1024.0 * 1024):0.#} MB";
            return $"{FileSizeBytes / (1024.0 * 1024 * 1024):0.##} GB";
        }
    }

    [Ignore]
    public string KindDisplay => Kind switch
    {
        ManualKind.OwnerManual => "Owner's manual",
        ManualKind.ServiceManual => "Service manual",
        ManualKind.PartsCatalog => "Parts catalog",
        ManualKind.WiringDiagram => "Wiring diagram",
        ManualKind.Photo => "Photo",
        _ => "Other"
    };
}

public enum ManualKind
{
    OwnerManual,
    ServiceManual,
    PartsCatalog,
    WiringDiagram,
    Photo,
    Other
}
