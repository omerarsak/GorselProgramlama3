namespace GorselProgramlama3.Models;

public class WeatherCity
{
    public string Name { get; set; } = "";
    public string Normalized { get; set; } = "";

    // MGM iframe sayfası/URL mantığı: senin projene göre uyarlayabilirsin
    public string Source => $"https://www.mgm.gov.tr/tahmin/il-ve-ilceler.aspx?il={Uri.EscapeDataString(Normalized)}";
}
