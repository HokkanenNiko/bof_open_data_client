namespace BofFront.Models;

public class BanknoteObservation
{
    public string SeriesName { get; set; } = string.Empty;
    public string Denomination { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public decimal? Value { get; set; }
}
