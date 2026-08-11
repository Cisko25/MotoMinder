using MotoMinder.Models;

namespace MotoMinder.Services;

/// <summary>
/// Manages the on-disk copy of service-manual files. Every file is copied
/// into the app's private data directory (per bike) so that the app owns
/// a stable local copy even if the source is deleted or moved.
/// </summary>
public class ManualStorageService
{
    private static readonly string[] SupportedExtensions =
    {
        ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".txt", ".md", ".epub"
    };

    private static readonly FilePickerFileType ManualFileTypes = new(
        new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".txt", ".md", ".epub" } },
            { DevicePlatform.Android, new[] { "application/pdf", "image/*", "text/plain", "application/epub+zip" } },
            { DevicePlatform.iOS, new[] { "public.pdf", "public.image", "public.text", "org.idpf.epub-container" } },
            { DevicePlatform.MacCatalyst, new[] { "public.pdf", "public.image", "public.text", "org.idpf.epub-container" } }
        });

    public static string RootDirectory =>
        Path.Combine(FileSystem.AppDataDirectory, "manuals");

    public static string DirectoryFor(int motorcycleId) =>
        Path.Combine(RootDirectory, motorcycleId.ToString());

    /// <summary>
    /// Opens the platform file picker and copies the chosen file into the
    /// app's private storage. Returns null if the user cancels.
    /// </summary>
    public async Task<ManualUploadResult?> PickAndCopyAsync(int motorcycleId)
    {
        FileResult? picked;
        try
        {
            picked = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Choose a manual",
                FileTypes = ManualFileTypes
            });
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"File picker failed: {ex.Message}", ex);
        }

        if (picked is null) return null;

        var extension = Path.GetExtension(picked.FileName)?.ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(extension) || !SupportedExtensions.Contains(extension))
        {
            throw new InvalidOperationException(
                $"File type '{extension}' isn't supported. Use PDF, images, TXT, MD, or EPUB.");
        }

        var targetDir = DirectoryFor(motorcycleId);
        Directory.CreateDirectory(targetDir);

        var safeName = $"{Guid.NewGuid():N}{extension}";
        var targetPath = Path.Combine(targetDir, safeName);

        long size;
        using (var source = await picked.OpenReadAsync())
        await using (var dest = File.Create(targetPath))
        {
            await source.CopyToAsync(dest);
            size = dest.Length;
        }

        return new ManualUploadResult
        {
            OriginalFileName = picked.FileName,
            StoredPath = targetPath,
            FileSizeBytes = size,
            MimeType = picked.ContentType
        };
    }

    public Task DeleteFileAsync(ServiceManual manual)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(manual.StoredPath) && File.Exists(manual.StoredPath))
            {
                File.Delete(manual.StoredPath);
            }
        }
        catch
        {
            // Swallow — the DB row will still be removed by the caller.
        }
        return Task.CompletedTask;
    }

    public async Task<bool> OpenAsync(ServiceManual manual)
    {
        if (string.IsNullOrWhiteSpace(manual.StoredPath) || !File.Exists(manual.StoredPath))
        {
            return false;
        }

        await Launcher.Default.OpenAsync(new OpenFileRequest
        {
            Title = manual.Title,
            File = new ReadOnlyFile(manual.StoredPath, manual.MimeType ?? "application/octet-stream")
        });
        return true;
    }
}

public class ManualUploadResult
{
    public string OriginalFileName { get; init; } = string.Empty;
    public string StoredPath { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
    public string? MimeType { get; init; }
}
