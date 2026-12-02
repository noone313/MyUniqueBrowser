using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CefSharp;
using CefSharp.Wpf;
using MyUniqueBrowser.Handlers;
using MyUniqueBrowser.Models;
using MyUniqueBrowser.ViewModels;

namespace MyUniqueBrowser;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly BrowserLifeSpanHandler _lifeSpanHandler;
    private readonly BrowserDownloadHandler _downloadHandler;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        _lifeSpanHandler = new BrowserLifeSpanHandler(url =>
            Dispatcher.Invoke(() => _viewModel.CreateNewTab(url)));

        _downloadHandler = new BrowserDownloadHandler(
            onDownloadStarted: item => Dispatcher.Invoke(() =>
            {
                _viewModel.Downloads.Insert(0, item);
                _viewModel.ActiveSidePanelTab = "Downloads";
                _viewModel.IsSidePanelOpen = true;
            }),
            onDownloadUpdated: (id, percent, received, total, isComplete, isCancelled) => Dispatcher.Invoke(() =>
            {
                var item = _viewModel.Downloads.FirstOrDefault(d => d.Id == id);
                if (item == null) return;
                item.PercentComplete = percent;
                item.ReceivedBytes = received;
                item.TotalBytes = total;
                item.IsComplete = isComplete;
                item.IsCancelled = isCancelled;
            }));

        _viewModel.TabCreated += OnTabCreated;
        _viewModel.TabClosed += OnTabClosed;
        _viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.ActiveTab))
            {
                UpdateVisibleBrowser();
            }
        };

        _viewModel.CreateNewTab("https://www.google.com");
    }

    private void OnTabCreated(BrowserTabItem tab)
    {
        var browser = new ChromiumWebBrowser(tab.Url)
        {
            Visibility = Visibility.Collapsed,
            LifeSpanHandler = _lifeSpanHandler,
            DownloadHandler = _downloadHandler
        };

        browser.TitleChanged += (_, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                tab.Title = e.NewValue?.ToString() ?? "New Tab";
                _viewModel.RecordHistory(tab.Title, tab.Url);
            });
        };

        browser.AddressChanged += (_, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                string newUrl = e.NewValue?.ToString() ?? string.Empty;
                tab.Url = newUrl;

                if (Uri.TryCreate(newUrl, UriKind.Absolute, out var uri))
                {
                    tab.FaviconUrl = $"https://www.google.com/s2/favicons?sz=32&domain={uri.Host}";
                }

                if (_viewModel.ActiveTab == tab && !AddressBarTextBox.IsKeyboardFocusWithin)
                {
                    _viewModel.AddressBarText = newUrl;
                }
                _viewModel.NotifyBookmarkStateChanged();
            });
        };

        browser.LoadingStateChanged += (_, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                tab.IsLoading = e.IsLoading;
                tab.CanGoBack = e.CanGoBack;
                tab.CanGoForward = e.CanGoForward;

                if (_viewModel.ActiveTab == tab)
                {
                    _viewModel.StatusText = e.IsLoading ? "Loading..." : "Ready";
                    CommandManager.InvalidateRequerySuggested();
                }
            });
        };

        tab.Browser = browser;
        BrowserHostGrid.Children.Add(browser);
    }

    private void OnTabClosed(BrowserTabItem tab)
    {
        if (tab.Browser == null) return;

        BrowserHostGrid.Children.Remove(tab.Browser);
        tab.Browser.Dispose();
        tab.Browser = null;
    }

    private void UpdateVisibleBrowser()
    {
        foreach (var tab in _viewModel.Tabs)
        {
            if (tab.Browser != null)
            {
                tab.Browser.Visibility = tab == _viewModel.ActiveTab
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            ToggleMaximize();
        }
        else if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        => WindowState = WindowState.Minimized;

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        => ToggleMaximize();

    private void CloseButton_Click(object sender, RoutedEventArgs e)
        => Close();

    private void ToggleMaximize()
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
            WindowShellBorder.CornerRadius = new CornerRadius(12);
            MaximizeButton.Content = "☐";
        }
        else
        {
            WindowState = WindowState.Maximized;
            WindowShellBorder.CornerRadius = new CornerRadius(0);
            MaximizeButton.Content = "❐";
        }
    }

    private void AddressBarTextBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!AddressBarTextBox.IsKeyboardFocusWithin)
        {
            e.Handled = true;
            AddressBarTextBox.Focus();
        }
    }

    private void AddressBarTextBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        AddressBarTextBox.SelectAll();
        AddressBarBorder.Background = (Brush)FindResource("AddressBarFocusSurface");
        AddressBarBorder.BorderBrush = (Brush)FindResource("ActiveBorderBrush");
    }

    private void AddressBarTextBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        AddressBarBorder.Background = (Brush)FindResource("AddressBarSurface");
        AddressBarBorder.BorderBrush = (Brush)FindResource("GlassBorderBrush");
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.T)
        {
            _viewModel.ReopenClosedTabCommand.Execute(null);
            e.Handled = true;
            return;
        }

        if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            switch (e.Key)
            {
                case Key.T:
                    _viewModel.NewTabCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.W:
                    if (_viewModel.ActiveTab != null)
                        _viewModel.CloseTabCommand.Execute(_viewModel.ActiveTab);
                    e.Handled = true;
                    break;
                case Key.L:
                    AddressBarTextBox.Focus();
                    AddressBarTextBox.SelectAll();
                    e.Handled = true;
                    break;
                case Key.R:
                    _viewModel.RefreshCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
        }
        else if (e.Key == Key.F5)
        {
            _viewModel.RefreshCommand.Execute(null);
            e.Handled = true;
        }
        else if (e.Key == Key.F6)
        {
            AddressBarTextBox.Focus();
            AddressBarTextBox.SelectAll();
            e.Handled = true;
        }
        else if (Keyboard.Modifiers == ModifierKeys.Alt)
        {
            if (e.Key == Key.Left)
            {
                _viewModel.BackCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.Right)
            {
                _viewModel.ForwardCommand.Execute(null);
                e.Handled = true;
            }
        }
    }
}
