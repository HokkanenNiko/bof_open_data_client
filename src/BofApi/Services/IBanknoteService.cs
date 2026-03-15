using BofApi.Models;

namespace BofApi.Services;

public interface IBanknoteService
{
    Task<List<ObservationItem>> GetBanknoteObservationsAsync(DateTime startDate, DateTime endDate);
}
