namespace BofApi.Models;

public class BofExchangeRateInfo
{
    public List<BofObservationRate> ExchangeRates { get; set; } = new();
    public string Currency { get; set; } = string.Empty;
    public string CurrencyDenom { get; set; } = string.Empty;
    public string CurrencyNameFi { get; set; } = string.Empty;
    public string CurrencyNameSe { get; set; } = string.Empty;
    public string CurrencyNameEn { get; set; } = string.Empty;
    public string ECBPublished { get; set; } = string.Empty;
}

public class BofObservationRate
{
    public string ObservationDate { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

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
