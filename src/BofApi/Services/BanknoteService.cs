using System.Net.Http.Json;
using BofApi.Models;

namespace BofApi.Services;

public class BanknoteService : IBanknoteService
{
    private const string Dataset = "BOF_BKN1_PUBL";
    private readonly HttpClient _httpClient;

    public BanknoteService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ObservationItem>> GetBanknoteObservationsAsync(DateTime startDate, DateTime endDate)
    {
        var start = startDate.ToString("yyyy-MM-dd");
        var end = endDate.ToString("yyyy-MM-dd");

        var allItems = new List<ObservationItem>();
        int page = 1;
        int totalPages;

        do
        {
            var url = $"observations/{Dataset}?startPeriod={start}&endPeriod={end}&pageNumber={page}&pageSize=100";
            var response = await _httpClient.GetFromJsonAsync<BofObservationResponse>(url);

            if (response?.Items != null)
            {
                foreach (var series in response.Items)
                {
                    var (denomCode, unitCode) = BanknoteCodelistMapper.ParseSeriesName(series.Name);

                    foreach (var obs in series.Observations)
                    {
                        allItems.Add(new ObservationItem
                        {
                            SeriesName = series.Name,
                            Denomination = BanknoteCodelistMapper.GetDenominationLabel(denomCode),
                            Unit = BanknoteCodelistMapper.GetUnitLabel(unitCode),
                            Period = obs.Period,
                            Value = obs.Value
                        });
                    }
                }
            }

            totalPages = response?.TotalPages ?? 0;
            page++;
        }
        while (page <= totalPages);

        return allItems;
    }
}
