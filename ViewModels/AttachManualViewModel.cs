using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MotoMinder.Models;
using MotoMinder.Services;

namespace MotoMinder.ViewModels;

[QueryProperty(nameof(BikeId), "bikeId")]
public partial class AttachManualViewModel : BaseViewModel
{
    private readonly MotoMinderDatabase _db;
    private readonly ManualStorageService _storage;

    private ManualUploadResult? _pending;

    public ObservableCollection<ManualKind> Kinds { get; } =
        new(Enum.GetValues<ManualKind>());

    [ObservableProperty]
    private int _bikeId;

    [ObservableProperty]
    private Motorcycle? _bike;

    [ObservableProperty]
    private string? _manualTitle;

    [ObservableProperty]
    private ManualKind _selectedKind = ManualKind.OwnerManual;

    [ObservableProperty]
    private string? _notes;

    [ObservableProperty]
    private string? _pickedFileName;

    [ObservableProperty]
    private string? _pickedFileSize;

    [ObservableProperty]
    private bool _hasFilePicked;

    public AttachManualViewModel(MotoMinderDatabase db, ManualStorageService storage)
    {
        _db = db;
        _storage = storage;
        Title = "Attach manual";
    }

    partial void OnBikeIdChanged(int value)
    {
        if (value > 0) _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        Bike = await _db.GetMotorcycleAsync(BikeId);
    }

    [RelayCommand]
    private async Task PickFileAsync()
    {
        try
        {
            IsBusy = true;
            _pending = await _storage.PickAndCopyAsync(BikeId);
            if (_pending is null)
            {
                HasFilePicked = false;
                return;
            }

            PickedFileName = _pending.OriginalFileName;
            PickedFileSize = FormatBytes(_pending.FileSizeBytes);
            HasFilePicked = true;

            if (string.IsNullOrWhiteSpace(ManualTitle))
            {
                ManualTitle = Path.GetFileNameWithoutExtension(_pending.OriginalFileName);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Couldn't attach file", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_pending is null)
        {
            await Shell.Current.DisplayAlert("Choose a file first", "Pick a PDF or image before saving.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(ManualTitle))
        {
            await Shell.Current.DisplayAlert("Missing title", "Give the manual a short title.", "OK");
            return;
        }

        var manual = new ServiceManual
        {
            MotorcycleId = BikeId,
            Title = ManualTitle!.Trim(),
            Kind = SelectedKind,
            FileName = _pending.OriginalFileName,
            StoredPath = _pending.StoredPath,
            FileSizeBytes = _pending.FileSizeBytes,
            MimeType = _pending.MimeType,
            Notes = Notes,
            AddedOn = DateTime.Today
        };
        await _db.SaveManualAsync(manual);
        _pending = null;
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        if (_pending is not null && File.Exists(_pending.StoredPath))
        {
            try { File.Delete(_pending.StoredPath); } catch { /* ignore */ }
        }
        await Shell.Current.GoToAsync("..");
    }

    private static string FormatBytes(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024L * 1024) return $"{bytes / 1024.0:0.#} KB";
        if (bytes < 1024L * 1024 * 1024) return $"{bytes / (1024.0 * 1024):0.#} MB";
        return $"{bytes / (1024.0 * 1024 * 1024):0.##} GB";
    }
}
