namespace ImportBookmarks;

using System;

static class Program
{
    static void Main()
    {
        try
        {
            const string filePath = "bookmarks.html"; // Path to exported bookmark file
            BookmarkParser parser = new(filePath);
            List<Bookmark> bookmarks = parser.Parse();
            parser.PrintBookmarks(bookmarks);
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Error: File not found - {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}