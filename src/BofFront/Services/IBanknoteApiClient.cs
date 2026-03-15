using BofFront.Models;

namespace BofFront.Services;

public interface IBanknoteApiClient
{
    Task<List<BanknoteObservation>> GetBanknoteDataAsync(DateTime startDate, DateTime endDate);
}
