using BofApi.Models;

namespace BofApi.Services;

public interface IExchangeRateService
{
    Task<List<ExchangeRateInfo>> GetExchangeRatesAsync(DateTime startDate, DateTime endDate, string currencies);
}
