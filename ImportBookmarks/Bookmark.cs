namespace ImportBookmarks;

public class Bookmark
{
    public string Title { get; set; }
    public string Url { get; set; }
    public List<Bookmark> Children { get; set; }

    public Bookmark(string title, string url)
    {
        Title = title;
        Url = url;
        Children = new List<Bookmark>();
    }
}