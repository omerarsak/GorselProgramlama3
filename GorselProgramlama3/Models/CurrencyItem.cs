namespace GorselProgramlama3.Models;

public class CurrencyItem
{
    public string Type { get; set; } = "";
    public string BuyText { get; set; } = "--";
    public string SellText { get; set; } = "--";
    public string DiffText { get; set; } = "--";
    public string Arrow { get; set; } = "";
    public bool IsSeparator { get; set; }
}
