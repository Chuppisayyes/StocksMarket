using Microsoft.AspNetCore.Mvc;
using StockTrading.API.DTOs;
using StockTrading.API.Services;

namespace StockTrading.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly IStockService _service;

    public StocksController(IStockService service)
    {
        _service = service;
    }

    [HttpGet("top5")]
    public async Task<ActionResult<List<StockDto>>> GetTop5()
        => Ok(await _service.GetTop5Async());

    [HttpGet("{symbol}")]
    public async Task<ActionResult<StockChartDto>> GetChart(string symbol, [FromQuery] string timeframe = "1d")
    {
        var chart = await _service.GetChartAsync(symbol, timeframe);
        if (chart == null) return NotFound();
        return Ok(chart);
    }

    [HttpPost("update")]
    public async Task<IActionResult> UpdatePrices()
    {
        await _service.UpdatePricesAsync();
        return Ok("Prices updated");
    }
}
