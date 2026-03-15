using BofFront.Models;

namespace BofFront.ViewModels;

public class HomeViewModel
{
    public DateTime StartDate { get; set; } = DateTime.Today.AddMonths(-1);
    public DateTime EndDate { get; set; } = DateTime.Today;
    public string SelectedCurrency { get; set; } = "USD";

    public List<CurrencyOption> Currencies { get; set; } = CurrencyOption.GetAll();
    public List<BanknoteObservation> BanknoteData { get; set; } = new();
    public List<ExchangeRateInfo> ExchangeRateData { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
