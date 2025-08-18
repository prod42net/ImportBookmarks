namespace ImportBookmarks;

using System;

class Program
{
    static void Main()
    {
        try
        {
            string filePath = "bookmarks.html"; // Path to exported bookmark file
            BookmarkParser parser = new BookmarkParser(filePath);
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