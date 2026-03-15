namespace BofFront.Models;

public class ExchangeRateInfo
{
    public string Currency { get; set; } = string.Empty;
    public string CurrencyNameEn { get; set; } = string.Empty;
    public List<ExchangeRatePoint> Rates { get; set; } = new();
}

public class ExchangeRatePoint
{
    public string Date { get; set; } = string.Empty;
    public double Value { get; set; }
}
