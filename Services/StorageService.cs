using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MyUniqueBrowser.Models;

namespace MyUniqueBrowser.Services;

public static class StorageService
{
    private static readonly string AppDataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MyUniqueBrowser");

    private static readonly string BookmarksPath = Path.Combine(AppDataFolder, "bookmarks.json");
    private static readonly string HistoryPath = Path.Combine(AppDataFolder, "history.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static List<BookmarkItem> LoadBookmarks() => LoadList<BookmarkItem>(BookmarksPath);

    public static void SaveBookmarks(IEnumerable<BookmarkItem> bookmarks) => SaveList(BookmarksPath, bookmarks);

    public static List<HistoryItem> LoadHistory() => LoadList<HistoryItem>(HistoryPath);

    public static void SaveHistory(IEnumerable<HistoryItem> history) => SaveList(HistoryPath, history);

    private static List<T> LoadList<T>(string path)
    {
        try
        {
            if (!File.Exists(path)) return new List<T>();
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();
        }
        catch
        {
            return new List<T>();
        }
    }

    private static void SaveList<T>(string path, IEnumerable<T> items)
    {
        try
        {
            Directory.CreateDirectory(AppDataFolder);
            string json = JsonSerializer.Serialize(items, JsonOptions);
            File.WriteAllText(path, json);
        }
        catch
        {
            // Ignore disk write errors to keep UI responsive
        }
    }
}
