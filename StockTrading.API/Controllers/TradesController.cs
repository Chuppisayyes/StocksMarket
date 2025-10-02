using Microsoft.AspNetCore.Mvc;
using StockTrading.API.DTOs;
using StockTrading.API.Services;

namespace StockTrading.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradesController : ControllerBase
{
    private readonly ITradeService _service;

    public TradesController(ITradeService service)
    {
        _service = service;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<List<TradeResponseDto>>> GetUserTrades(int userId)
        => Ok(await _service.GetUserTrades(userId));

    [HttpPost]
    public async Task<ActionResult<TradeResponseDto>> PlaceTrade([FromBody] TradeRequestDto request)
    {
        var trade = await _service.PlaceTrade(request);
        return Ok(trade);
    }
}
