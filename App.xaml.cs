using System;
using System.IO;
using System.Windows;
using CefSharp;
using CefSharp.Wpf;

namespace MyUniqueBrowser;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var settings = new CefSettings
        {
            CachePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MyUniqueBrowser",
                "Cache"),
            PersistSessionCookies = true,
            LogSeverity = LogSeverity.Warning
        };

        // Enable smooth scrolling and high-DPI support
        settings.CefCommandLineArgs.Add("enable-smooth-scrolling", "1");

        if (!Cef.IsInitialized ?? true)
        {
            Cef.Initialize(settings, performDependencyCheck: true, browserProcessHandler: null);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (Cef.IsInitialized == true)
        {
            Cef.Shutdown();
        }
        base.OnExit(e);
    }

    public static void SetTheme(bool isDark)
    {
        var dictionaries = Current.Resources.MergedDictionaries;
        if (dictionaries.Count == 0) return;

        var themeSource = isDark
            ? new Uri("Themes/DarkTheme.xaml", UriKind.Relative)
            : new Uri("Themes/LightTheme.xaml", UriKind.Relative);

        dictionaries[0] = new ResourceDictionary { Source = themeSource };
    }
}
