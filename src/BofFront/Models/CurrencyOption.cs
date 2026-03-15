namespace BofFront.Models;

public class CurrencyOption
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public static List<CurrencyOption> GetAll() =>
    [
        new() { Code = "USD", Name = "US Dollar" },
        new() { Code = "GBP", Name = "British Pound" },
        new() { Code = "JPY", Name = "Japanese Yen" },
        new() { Code = "SEK", Name = "Swedish Krona" },
        new() { Code = "NOK", Name = "Norwegian Krone" },
        new() { Code = "DKK", Name = "Danish Krone" },
        new() { Code = "CHF", Name = "Swiss Franc" },
        new() { Code = "AUD", Name = "Australian Dollar" },
        new() { Code = "CAD", Name = "Canadian Dollar" },
    ];
}
