using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Input;
using CefSharp;
using MyUniqueBrowser.Models;
using MyUniqueBrowser.Services;

namespace MyUniqueBrowser.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private BrowserTabItem? _activeTab;
    private string _addressBarText = string.Empty;
    private bool _isDarkTheme = true;
    private string _statusText = "Ready";
    private bool _isSidePanelOpen;
    private string _activeSidePanelTab = "Bookmarks";
    private string _historySearchText = string.Empty;

    private readonly Stack<string> _recentlyClosedUrls = new();

    public ObservableCollection<BrowserTabItem> Tabs { get; } = new();
    public ObservableCollection<BookmarkItem> Bookmarks { get; } = new();
    public ObservableCollection<HistoryItem> History { get; } = new();
    public ObservableCollection<HistoryItem> FilteredHistory { get; } = new();
    public ObservableCollection<Models.DownloadItem> Downloads { get; } = new();

    public BrowserTabItem? ActiveTab
    {
        get => _activeTab;
        set
        {
            if (_activeTab != value)
            {
                _activeTab = value;
                OnPropertyChanged();
                if (_activeTab != null)
                {
                    AddressBarText = _activeTab.Url;
                    StatusText = _activeTab.IsLoading ? "Loading..." : "Ready";
                }
                OnPropertyChanged(nameof(IsCurrentPageBookmarked));
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public string AddressBarText
    {
        get => _addressBarText;
        set
        {
            if (_addressBarText != value)
            {
                _addressBarText = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (_isDarkTheme != value)
            {
                _isDarkTheme = value;
                OnPropertyChanged();
                App.SetTheme(_isDarkTheme);
            }
        }
    }

    public string StatusText
    {
        get => _statusText;
        set
        {
            if (_statusText != value)
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsSidePanelOpen
    {
        get => _isSidePanelOpen;
        set
        {
            if (_isSidePanelOpen != value)
            {
                _isSidePanelOpen = value;
                OnPropertyChanged();
            }
        }
    }

    public string ActiveSidePanelTab
    {
        get => _activeSidePanelTab;
        set
        {
            if (_activeSidePanelTab != value)
            {
                _activeSidePanelTab = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsBookmarksTabActive));
                OnPropertyChanged(nameof(IsHistoryTabActive));
                OnPropertyChanged(nameof(IsDownloadsTabActive));
            }
        }
    }

    public bool IsBookmarksTabActive => ActiveSidePanelTab == "Bookmarks";
    public bool IsHistoryTabActive => ActiveSidePanelTab == "History";
    public bool IsDownloadsTabActive => ActiveSidePanelTab == "Downloads";

    public string HistorySearchText
    {
        get => _historySearchText;
        set
        {
            if (_historySearchText != value)
            {
                _historySearchText = value;
                OnPropertyChanged();
                RefreshFilteredHistory();
            }
        }
    }

    public bool IsCurrentPageBookmarked =>
        ActiveTab != null &&
        Bookmarks.Any(b => string.Equals(b.Url, ActiveTab.Url, StringComparison.OrdinalIgnoreCase));

    public ICommand NewTabCommand { get; }
    public ICommand CloseTabCommand { get; }
    public ICommand ReopenClosedTabCommand { get; }
    public ICommand BackCommand { get; }
    public ICommand ForwardCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand NavigateCommand { get; }
    public ICommand ToggleThemeCommand { get; }
    public ICommand ToggleBookmarkCommand { get; }
    public ICommand RemoveBookmarkCommand { get; }
    public ICommand ToggleSidePanelCommand { get; }
    public ICommand SelectSidePanelTabCommand { get; }
    public ICommand OpenUrlCommand { get; }
    public ICommand ClearHistoryCommand { get; }
    public ICommand ClearDownloadsCommand { get; }

    public event Action<BrowserTabItem>? TabCreated;
    public event Action<BrowserTabItem>? TabClosed;

    public MainViewModel()
    {
        foreach (var b in StorageService.LoadBookmarks())
            Bookmarks.Add(b);

        foreach (var h in StorageService.LoadHistory())
            History.Add(h);
        RefreshFilteredHistory();

        NewTabCommand = new RelayCommand(_ => CreateNewTab("https://www.google.com"));
        CloseTabCommand = new RelayCommand(param =>
        {
            if (param is BrowserTabItem tab) CloseTab(tab);
        });
        ReopenClosedTabCommand = new RelayCommand(
            _ => ReopenClosedTab(),
            _ => _recentlyClosedUrls.Count > 0);
        BackCommand = new RelayCommand(
            _ => ActiveTab?.Browser?.Back(),
            _ => ActiveTab?.CanGoBack == true);
        ForwardCommand = new RelayCommand(
            _ => ActiveTab?.Browser?.Forward(),
            _ => ActiveTab?.CanGoForward == true);
        RefreshCommand = new RelayCommand(_ =>
        {
            if (ActiveTab?.Browser == null) return;
            if (ActiveTab.IsLoading)
                ActiveTab.Browser.Stop();
            else
                ActiveTab.Browser.Reload();
        });
        NavigateCommand = new RelayCommand(_ => NavigateToInput(AddressBarText));
        ToggleThemeCommand = new RelayCommand(_ => IsDarkTheme = !IsDarkTheme);
        ToggleBookmarkCommand = new RelayCommand(_ => ToggleCurrentBookmark());
        RemoveBookmarkCommand = new RelayCommand(param =>
        {
            if (param is BookmarkItem item)
            {
                Bookmarks.Remove(item);
                StorageService.SaveBookmarks(Bookmarks);
                OnPropertyChanged(nameof(IsCurrentPageBookmarked));
            }
        });
        ToggleSidePanelCommand = new RelayCommand(param =>
        {
            string? targetTab = param as string;
            if (targetTab != null && (!IsSidePanelOpen || ActiveSidePanelTab != targetTab))
            {
                ActiveSidePanelTab = targetTab;
                IsSidePanelOpen = true;
            }
            else
            {
                IsSidePanelOpen = !IsSidePanelOpen;
            }
        });
        SelectSidePanelTabCommand = new RelayCommand(param =>
        {
            if (param is string tabName)
                ActiveSidePanelTab = tabName;
        });
        OpenUrlCommand = new RelayCommand(param =>
        {
            if (param is string url && !string.IsNullOrWhiteSpace(url))
            {
                NavigateToInput(url);
                IsSidePanelOpen = false;
            }
        });
        ClearHistoryCommand = new RelayCommand(_ =>
        {
            History.Clear();
            FilteredHistory.Clear();
            StorageService.SaveHistory(History);
        });
        ClearDownloadsCommand = new RelayCommand(_ =>
        {
            var toRemove = Downloads.Where(d => d.IsComplete || d.IsCancelled).ToList();
            foreach (var d in toRemove)
                Downloads.Remove(d);
        });
    }

    public void CreateNewTab(string url = "https://www.google.com")
    {
        var tab = new BrowserTabItem { Url = url, Title = "New Tab" };
        Tabs.Add(tab);
        TabCreated?.Invoke(tab);
        ActiveTab = tab;
    }

    public void CloseTab(BrowserTabItem tab)
    {
        if (!Tabs.Contains(tab)) return;

        if (!string.IsNullOrWhiteSpace(tab.Url))
            _recentlyClosedUrls.Push(tab.Url);

        int index = Tabs.IndexOf(tab);
        Tabs.Remove(tab);
        TabClosed?.Invoke(tab);

        if (Tabs.Count == 0)
        {
            CreateNewTab("https://www.google.com");
            return;
        }

        if (ActiveTab == tab)
        {
            int nextIndex = Math.Clamp(index - 1, 0, Tabs.Count - 1);
            ActiveTab = Tabs[nextIndex];
        }

        CommandManager.InvalidateRequerySuggested();
    }

    public void ReopenClosedTab()
    {
        if (_recentlyClosedUrls.Count == 0) return;
        string url = _recentlyClosedUrls.Pop();
        CreateNewTab(url);
        CommandManager.InvalidateRequerySuggested();
    }

    public void NavigateToInput(string input)
    {
        if (ActiveTab?.Browser == null || string.IsNullOrWhiteSpace(input)) return;

        string targetUrl = ResolveInputToUrl(input.Trim());
        ActiveTab.Url = targetUrl;
        AddressBarText = targetUrl;
        ActiveTab.Browser.Load(targetUrl);
        OnPropertyChanged(nameof(IsCurrentPageBookmarked));
    }

    public void RecordHistory(string title, string url)
    {
        if (string.IsNullOrWhiteSpace(url) || url.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
            return;

        // Avoid duplicate consecutive entries
        if (History.Count > 0 && string.Equals(History[0].Url, url, StringComparison.OrdinalIgnoreCase))
            return;

        var entry = new HistoryItem
        {
            Title = string.IsNullOrWhiteSpace(title) ? url : title,
            Url = url,
            VisitedAt = DateTime.Now
        };

        History.Insert(0, entry);
        if (History.Count > 300)
            History.RemoveAt(History.Count - 1);

        StorageService.SaveHistory(History);
        RefreshFilteredHistory();
    }

    public void NotifyBookmarkStateChanged() => OnPropertyChanged(nameof(IsCurrentPageBookmarked));

    private void ToggleCurrentBookmark()
    {
        if (ActiveTab == null || string.IsNullOrWhiteSpace(ActiveTab.Url)) return;

        var existing = Bookmarks.FirstOrDefault(b =>
            string.Equals(b.Url, ActiveTab.Url, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            Bookmarks.Remove(existing);
        }
        else
        {
            Bookmarks.Insert(0, new BookmarkItem
            {
                Title = string.IsNullOrWhiteSpace(ActiveTab.Title) ? ActiveTab.Url : ActiveTab.Title,
                Url = ActiveTab.Url,
                CreatedAt = DateTime.Now
            });
        }

        StorageService.SaveBookmarks(Bookmarks);
        OnPropertyChanged(nameof(IsCurrentPageBookmarked));
    }

    private void RefreshFilteredHistory()
    {
        FilteredHistory.Clear();
        string query = HistorySearchText.Trim();
        var items = string.IsNullOrEmpty(query)
            ? History
            : History.Where(h =>
                h.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                h.Url.Contains(query, StringComparison.OrdinalIgnoreCase));

        foreach (var item in items)
            FilteredHistory.Add(item);
    }

    private static string ResolveInputToUrl(string input)
    {
        if (Regex.IsMatch(input, @"^(https?|file)://", RegexOptions.IgnoreCase) ||
            input.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
        {
            return input;
        }

        if (!input.Contains(' ') &&
            (input.StartsWith("localhost", StringComparison.OrdinalIgnoreCase) ||
             Regex.IsMatch(input, @"^[\w-]+(\.[\w-]+)+(:\d+)?(/.*)?$")))
        {
            return $"https://{input}";
        }

        return $"https://www.google.com/search?q={Uri.EscapeDataString(input)}";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
