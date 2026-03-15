using System.Net.Http.Json;
using BofFront.Models;

namespace BofFront.Services;

public class BanknoteApiClient : IBanknoteApiClient
{
    private readonly HttpClient _httpClient;

    public BanknoteApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<BanknoteObservation>> GetBanknoteDataAsync(DateTime startDate, DateTime endDate)
    {
        var url = $"api/banknotes?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";
        var result = await _httpClient.GetFromJsonAsync<List<BanknoteObservation>>(url);
        return result ?? new List<BanknoteObservation>();
    }
}
