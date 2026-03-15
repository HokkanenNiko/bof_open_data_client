using System.Net.Http.Json;
using BofFront.Models;

namespace BofFront.Services;

public class ExchangeRateApiClient : IExchangeRateApiClient
{
    private readonly HttpClient _httpClient;

    public ExchangeRateApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ExchangeRateInfo>> GetExchangeRatesAsync(DateTime startDate, DateTime endDate, string currencies)
    {
        var url = $"api/exchangerates?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&currencies={currencies}";
        var result = await _httpClient.GetFromJsonAsync<List<ExchangeRateInfo>>(url);
        return result ?? new List<ExchangeRateInfo>();
    }
}
