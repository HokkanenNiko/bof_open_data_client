using BofFront.Models;

namespace BofFront.Services;

public interface IExchangeRateApiClient
{
    Task<List<ExchangeRateInfo>> GetExchangeRatesAsync(DateTime startDate, DateTime endDate, string currencies);
}
