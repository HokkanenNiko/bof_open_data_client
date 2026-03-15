using System.Globalization;
using System.Net.Http.Json;
using BofApi.Models;

namespace BofApi.Services;

public class ExchangeRateService : IExchangeRateService
{
    private readonly HttpClient _httpClient;

    public ExchangeRateService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ExchangeRateInfo>> GetExchangeRatesAsync(DateTime startDate, DateTime endDate, string currencies)
    {
        var start = startDate.ToString("yyyy-MM-dd");
        var end = endDate.ToString("yyyy-MM-dd");

        var url = $"api/V2?startDate={start}&endDate={end}&currencies={currencies}";
        var upstream = await _httpClient.GetFromJsonAsync<List<BofExchangeRateInfo>>(url);

        if (upstream == null)
            return new List<ExchangeRateInfo>();

        return upstream.Select(u => new ExchangeRateInfo
        {
            Currency = u.Currency,
            CurrencyNameEn = u.CurrencyNameEn,
            Rates = u.ExchangeRates.Select(r => new ExchangeRatePoint
            {
                Date = r.ObservationDate,
                Value = double.TryParse(r.Value, NumberStyles.Any, CultureInfo.GetCultureInfo("fi-FI"), out var v) ? v : 0
            }).ToList()
        }).ToList();
    }
}
