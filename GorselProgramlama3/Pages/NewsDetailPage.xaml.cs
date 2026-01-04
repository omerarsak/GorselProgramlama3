using GorselProgramlama3.Models;

namespace GorselProgramlama3.Pages;

public partial class NewsDetailPage : ContentPage
{
    private readonly NewsItem _news;

    public NewsDetailPage(NewsItem news)
    {
        InitializeComponent();
        _news = news;

        TitleLabel.Text = news.Title;
        DateLabel.Text = news.PubDate;
        Thumb.Source = news.Thumbnail;
        DescLabel.Text = StripHtml(news.Description);
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = _news.Link,
            Title = _news.Title
        });
    }

    private async void OnOpenClicked(object sender, EventArgs e)
    {
        await Launcher.Default.OpenAsync(_news.Link);
    }

    private static string StripHtml(string html)
    {
        return html.Replace("<p>", "")
                   .Replace("</p>", "\n")
                   .Replace("<br>", "\n")
                   .Replace("<br/>", "\n");
    }
}
