namespace BofApi.Services;

public static class BanknoteCodelistMapper
{
    private static readonly Dictionary<string, string> Denominations = new()
    {
        ["B500"] = "500 euro banknote",
        ["B200"] = "200 euro banknote",
        ["B100"] = "100 euro banknote",
        ["B50"] = "50 euro banknote",
        ["B20"] = "20 euro banknote",
        ["B10"] = "10 euro banknote",
        ["B5"] = "5 euro banknote",
    };

    private static readonly Dictionary<string, string> Units = new()
    {
        ["PN"] = "Pieces",
        ["PV"] = "Value (EUR)",
    };

    public static string GetDenominationLabel(string code) =>
        Denominations.TryGetValue(code, out var label) ? label : code;

    public static string GetUnitLabel(string code) =>
        Units.TryGetValue(code, out var label) ? label : code;

    // Series name format: M.FI.NC.BN.EUR.{DENOM}.ALL.{UNIT}.ST.F.XX
    public static (string DenominationCode, string UnitCode) ParseSeriesName(string seriesName)
    {
        var parts = seriesName.Split('.');
        if (parts.Length < 9)
            return (string.Empty, string.Empty);

        return (parts[5], parts[7]);
    }
}
