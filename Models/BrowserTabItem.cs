using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CefSharp.Wpf;

namespace MyUniqueBrowser.Models;

public class BrowserTabItem : INotifyPropertyChanged
{
    private string _title = "New Tab";
    private string _url = "https://www.google.com";
    private bool _isLoading;
    private bool _canGoBack;
    private bool _canGoForward;
    private bool _isSecure;
    private string? _faviconUrl;

    public Guid Id { get; } = Guid.NewGuid();

    public ChromiumWebBrowser? Browser { get; set; }

    public string Title
    {
        get => _title;
        set
        {
            if (_title != value)
            {
                _title = string.IsNullOrWhiteSpace(value) ? "New Tab" : value;
                OnPropertyChanged();
            }
        }
    }

    public string Url
    {
        get => _url;
        set
        {
            if (_url != value)
            {
                _url = value;
                IsSecure = value.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
                OnPropertyChanged();
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading != value)
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }
    }

    public bool CanGoBack
    {
        get => _canGoBack;
        set
        {
            if (_canGoBack != value)
            {
                _canGoBack = value;
                OnPropertyChanged();
            }
        }
    }

    public bool CanGoForward
    {
        get => _canGoForward;
        set
        {
            if (_canGoForward != value)
            {
                _canGoForward = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsSecure
    {
        get => _isSecure;
        set
        {
            if (_isSecure != value)
            {
                _isSecure = value;
                OnPropertyChanged();
            }
        }
    }

    public string? FaviconUrl
    {
        get => _faviconUrl;
        set
        {
            if (_faviconUrl != value)
            {
                _faviconUrl = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
