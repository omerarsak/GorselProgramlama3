namespace GorselProgramlama3.Models;

public class NewsItem
{
    public string Title { get; set; } = "";
    public string Link { get; set; } = "";
    public string PubDate { get; set; } = "";
    public string Description { get; set; } = "";

    public string Category { get; set; } = "";

    // Uygulamada bazı sayfalar Thumbnail, bazıları ImageUrl bekliyor.
    public string ImageUrl { get; set; } = "";

    // Thumbnail isteyen yerler kırılmasın:
    public string Thumbnail
    {
        get => ImageUrl;
        set => ImageUrl = value ?? "";
    }
}
