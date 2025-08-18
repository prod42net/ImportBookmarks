namespace ImportBookmarks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

public class BookmarkParser
{
    private readonly string _filePath;

    public BookmarkParser(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    public List<Bookmark> Parse()
    {
        List<Bookmark> bookmarks = new List<Bookmark>();
        string htmlContent = File.ReadAllText(_filePath);

        // Regex to match bookmark entries: <A HREF="url">title</A>
        string pattern = @"<A HREF=""([^""]+)""[^>]*>([^<]+)</A>";
        MatchCollection matches = Regex.Matches(htmlContent, pattern, RegexOptions.IgnoreCase);

        foreach (Match match in matches)
        {
            string url = match.Groups[1].Value;
            string title = match.Groups[2].Value;
            bookmarks.Add(new Bookmark(title, url));
        }

        return bookmarks;
    }

    // Print bookmarks for demonstration
    public void PrintBookmarks(List<Bookmark> bookmarks)
    {
        foreach (Bookmark bookmark in bookmarks)
        {
            Console.WriteLine($"Title: {bookmark.Title}, URL: {bookmark.Url}");
        }
    }
}