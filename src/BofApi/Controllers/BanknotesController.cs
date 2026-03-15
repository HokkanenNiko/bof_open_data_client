using BofApi.Models;
using BofApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BofApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BanknotesController : ControllerBase
{
    private readonly IBanknoteService _banknoteService;

    public BanknotesController(IBanknoteService banknoteService)
    {
        _banknoteService = banknoteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ObservationItem>>> Get(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        if (startDate >= endDate)
            return BadRequest("startDate must be before endDate.");

        var results = await _banknoteService.GetBanknoteObservationsAsync(startDate, endDate);
        return Ok(results);
    }
}
