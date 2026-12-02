using System;
using System.IO;
using CefSharp;
using MyUniqueBrowser.Models;

namespace MyUniqueBrowser.Handlers;

public class BrowserDownloadHandler : IDownloadHandler
{
    private readonly Action<Models.DownloadItem> _onDownloadStarted;
    private readonly Action<int, int, long, long, bool, bool> _onDownloadUpdated;

    public BrowserDownloadHandler(
        Action<Models.DownloadItem> onDownloadStarted,
        Action<int, int, long, long, bool, bool> onDownloadUpdated)
    {
        _onDownloadStarted = onDownloadStarted;
        _onDownloadUpdated = onDownloadUpdated;
    }

    public bool CanDownload(IWebBrowser chromiumWebBrowser, IBrowser browser, string url, string requestMethod)
        => true;

    public bool OnBeforeDownload(
        IWebBrowser chromiumWebBrowser,
        IBrowser browser,
        CefSharp.DownloadItem downloadItem,
        IBeforeDownloadCallback callback)
    {
        if (!callback.IsDisposed)
        {
            string downloadsFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads");
            Directory.CreateDirectory(downloadsFolder);

            string fileName = string.IsNullOrWhiteSpace(downloadItem.SuggestedFileName)
                ? "download.bin"
                : downloadItem.SuggestedFileName;
            string fullPath = Path.Combine(downloadsFolder, fileName);

            _onDownloadStarted(new Models.DownloadItem
            {
                Id = downloadItem.Id,
                FileName = fileName,
                FullPath = fullPath,
                Url = downloadItem.Url,
                TotalBytes = downloadItem.TotalBytes
            });

            using (callback)
            {
                callback.Continue(fullPath, showDialog: false);
            }
        }
        return true;
    }

    public void OnDownloadUpdated(
        IWebBrowser chromiumWebBrowser,
        IBrowser browser,
        CefSharp.DownloadItem downloadItem,
        IDownloadItemCallback callback)
    {
        _onDownloadUpdated(
            downloadItem.Id,
            downloadItem.PercentComplete,
            downloadItem.ReceivedBytes,
            downloadItem.TotalBytes,
            downloadItem.IsComplete,
            downloadItem.IsCancelled);
    }
}
