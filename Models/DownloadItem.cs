using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MyUniqueBrowser.Models;

public class DownloadItem : INotifyPropertyChanged
{
    private int _percentComplete;
    private long _receivedBytes;
    private long _totalBytes;
    private bool _isComplete;
    private bool _isCancelled;

    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    public int PercentComplete
    {
        get => _percentComplete;
        set { _percentComplete = value; OnPropertyChanged(); }
    }

    public long ReceivedBytes
    {
        get => _receivedBytes;
        set { _receivedBytes = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProgressText)); }
    }

    public long TotalBytes
    {
        get => _totalBytes;
        set { _totalBytes = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProgressText)); }
    }

    public bool IsComplete
    {
        get => _isComplete;
        set { _isComplete = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProgressText)); }
    }

    public bool IsCancelled
    {
        get => _isCancelled;
        set { _isCancelled = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProgressText)); }
    }

    public string ProgressText
    {
        get
        {
            if (IsCancelled) return "Cancelled";
            if (IsComplete) return "Completed";
            if (TotalBytes > 0)
                return $"{PercentComplete}% ({ReceivedBytes / 1024} KB / {TotalBytes / 1024} KB)";
            return $"{ReceivedBytes / 1024} KB";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
