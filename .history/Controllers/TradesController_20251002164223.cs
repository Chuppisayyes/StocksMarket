using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;
using StockTrading.API.Models;

namespace StockTrading.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TradesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<IEnumerable<Trade>>> GetUserTrades(int userId)
    {
        return await _db.Trades.Where(t => t.UserId == userId)
                               .OrderByDescending(t => t.TradeTime)
                               .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Trade>> CreateTrade(Trade trade)
    {
        _db.Trades.Add(trade);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetUserTrades), new { userId = trade.UserId }, trade);
    }
}
