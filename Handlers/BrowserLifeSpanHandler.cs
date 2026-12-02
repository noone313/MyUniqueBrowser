using System;
using CefSharp;

namespace MyUniqueBrowser.Handlers;

public class BrowserLifeSpanHandler : ILifeSpanHandler
{
    private readonly Action<string> _openInNewTab;

    public BrowserLifeSpanHandler(Action<string> openInNewTab)
    {
        _openInNewTab = openInNewTab;
    }

    public bool OnBeforePopup(
        IWebBrowser chromiumWebBrowser,
        IBrowser browser,
        IFrame frame,
        string targetUrl,
        string targetFrameName,
        WindowOpenDisposition targetDisposition,
        bool userGesture,
        IPopupFeatures popupFeatures,
        IWindowInfo windowInfo,
        IBrowserSettings browserSettings,
        ref bool noJavascriptAccess,
        out IWebBrowser? newBrowser)
    {
        newBrowser = null;
        if (!string.IsNullOrWhiteSpace(targetUrl))
        {
            _openInNewTab(targetUrl);
        }
        return true; // Cancel default popup window; open in our tab system instead
    }

    public void OnAfterCreated(IWebBrowser chromiumWebBrowser, IBrowser browser) { }

    public bool DoClose(IWebBrowser chromiumWebBrowser, IBrowser browser) => false;

    public void OnBeforeClose(IWebBrowser chromiumWebBrowser, IBrowser browser) { }
}
