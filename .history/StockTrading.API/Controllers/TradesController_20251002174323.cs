[ApiController]
[Route("api/[controller]")]
public class TradesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TradesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/trades/{userId}
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetTrades(int userId)
    {
        var trades = await _db.Trades.Where(t => t.UserId == userId).ToListAsync();
        return Ok(trades);
    }

    // POST: api/trades
    [HttpPost]
    public async Task<IActionResult> PlaceTrade([FromBody] Trade trade)
    {
        var user = await _db.Users.FindAsync(trade.UserId);
        if (user == null) return NotFound("User not found");

        if (trade.TradeType == "BUY")
        {
            var cost = trade.Price * trade.Quantity;
            if (user.Balance < cost)
                return BadRequest("Not enough balance");

            user.Balance -= cost;
        }
        else if (trade.TradeType == "SELL")
        {
            user.Balance += trade.Price * trade.Quantity;
        }

        trade.TradeTime = DateTime.Now;
        _db.Trades.Add(trade);
        await _db.SaveChangesAsync();

        return Ok(trade);
    }
}
