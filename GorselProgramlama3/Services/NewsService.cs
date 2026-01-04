using System.Xml.Linq;
using GorselProgramlama3.Models;

namespace GorselProgramlama3.Services;

public class NewsService
{
    private readonly HttpClient _http = new();

    // Mevcut sayfaların beklediği metod:
    public async Task<List<NewsItem>> GetNewsAsync(string category)
    {
        return await GetByCategoryAsync(category);
    }

    // Kategori -> RSS URL
    public string GetRssUrlByCategory(string category)
    {
        // Sayfalarında hangi stringler kullanılıyor bilmiyoruz; o yüzden esnek yapıyoruz.
        category = (category ?? "").Trim().ToLowerInvariant();

        if (category.Contains("gündem") || category == "gundem")
            return "https://www.trthaber.com/sondakika.rss";

        if (category.Contains("ekonomi"))
            return "https://www.trthaber.com/ekonomi_articles.rss";

        if (category.Contains("spor"))
            return "https://www.trthaber.com/spor_articles.rss";

        if (category.Contains("bilim") || category.Contains("tekn"))
            return "https://www.trthaber.com/bilim_teknoloji_articles.rss";

        // default
        return "https://www.trthaber.com/sondakika.rss";
    }

    public async Task<List<NewsItem>> GetByCategoryAsync(string category)
    {
        var url = GetRssUrlByCategory(category);
        var xml = await _http.GetStringAsync(url);

        var doc = XDocument.Parse(xml);
        var items = doc.Descendants("item");

        var list = new List<NewsItem>();

        foreach (var it in items)
        {
            var title = it.Element("title")?.Value?.Trim() ?? "";
            var link = it.Element("link")?.Value?.Trim() ?? "";
            var pubDate = it.Element("pubDate")?.Value?.Trim() ?? "";
            var desc = it.Element("description")?.Value?.Trim() ?? "";

            // enclosure url varsa resim
            var enclosure = it.Elements("enclosure").FirstOrDefault();
            var imageUrl = enclosure?.Attribute("url")?.Value?.Trim() ?? "";

            list.Add(new NewsItem
            {
                Title = title,
                Link = link,
                PubDate = pubDate,
                Description = desc,
                ImageUrl = imageUrl,
                Category = category
            });
        }

        return list;
    }
}
