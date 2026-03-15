using BofApi.Models;
using BofApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BofApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExchangeRatesController : ControllerBase
{
    private readonly IExchangeRateService _exchangeRateService;

    public ExchangeRatesController(IExchangeRateService exchangeRateService)
    {
        _exchangeRateService = exchangeRateService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExchangeRateInfo>>> Get(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string currencies)
    {
        if (startDate >= endDate)
            return BadRequest("startDate must be before endDate.");

        if (string.IsNullOrWhiteSpace(currencies))
            return BadRequest("At least one currency must be specified.");

        var results = await _exchangeRateService.GetExchangeRatesAsync(startDate, endDate, currencies);
        return Ok(results);
    }
}
