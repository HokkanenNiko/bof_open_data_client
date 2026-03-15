using BofFront.Services;
using BofFront.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BofFront.Controllers;

public class HomeController : Controller
{
    private readonly IBanknoteApiClient _banknoteClient;
    private readonly IExchangeRateApiClient _exchangeRateClient;

    public HomeController(IBanknoteApiClient banknoteClient, IExchangeRateApiClient exchangeRateClient)
    {
        _banknoteClient = banknoteClient;
        _exchangeRateClient = exchangeRateClient;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new HomeViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Index(HomeViewModel model)
    {
        try
        {
            var banknoteTask = _banknoteClient.GetBanknoteDataAsync(model.StartDate, model.EndDate);
            var ratesTask = _exchangeRateClient.GetExchangeRatesAsync(model.StartDate, model.EndDate, model.SelectedCurrency);

            await Task.WhenAll(banknoteTask, ratesTask);

            model.BanknoteData = banknoteTask.Result;
            model.ExchangeRateData = ratesTask.Result;
        }
        catch (Exception ex)
        {
            model.ErrorMessage = $"Failed to fetch data: {ex.Message}";
        }

        model.Currencies = Models.CurrencyOption.GetAll();
        return View(model);
    }
}
