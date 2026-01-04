using System.Net.Http;
using Newtonsoft.Json.Linq;
using GorselProgramlama3.Models;

namespace GorselProgramlama3.Services;

public class CurrencyService
{
    private static readonly HttpClient _http = new();

    // Senin paylaştığın JSON formatı (Alış/Satış/Değişim) bugün.json ile uyumlu:
    private const string RatesUrl = "https://finans.truncgil.com/today.json";

    public async Task<List<CurrencyItem>> GetRatesAsync()
    {
        var json = await _http.GetStringAsync(RatesUrl);
        var root = JObject.Parse(json);

        string Read(string code, string field)
        {
            var token = root[code]?[field];
            var s = token?.ToString();
            return string.IsNullOrWhiteSpace(s) ? "--" : s;
        }

        string ArrowFromChange(string change)
        {
            if (string.IsNullOrWhiteSpace(change) || change == "--") return "";
            // örn: "%-0,18" / "%0,00" / "%1,32"
            if (change.Contains("-")) return "↓";
            if (change.Contains("0,00") || change.Contains("0.00")) return "→";
            return "↑";
        }

        CurrencyItem Row(string code, string display)
        {
            var buy = Read(code, "Alış");
            var sell = Read(code, "Satış");
            var diff = Read(code, "Değişim");
            return new CurrencyItem
            {
                Type = display,
                BuyText = buy,
                SellText = sell,
                DiffText = diff,
                Arrow = ArrowFromChange(diff),
                IsSeparator = false
            };
        }

        // Sen hangi listeyi istiyorsan burayı kısaltabiliriz.
        var list = new List<CurrencyItem>
        {
            Row("USD", "Dolar"),
            Row("EUR", "Euro"),
            Row("GBP", "Sterlin"),
            Row("CHF", "Frank"),
            Row("CAD", "Kanada Doları"),
            Row("RUB", "Ruble"),

            // Altın örnekleri (today.json’da anahtarlar böyle geliyor)
            Row("gram-altin", "Gram Altın"),
            Row("ceyrek-altin", "Çeyrek Altın"),
            Row("gumus", "Gümüş"),
            Row("BTC", "BTC (USD)"),
            Row("ETH", "ETH (USD)")
        };

        return list;
    }
}
