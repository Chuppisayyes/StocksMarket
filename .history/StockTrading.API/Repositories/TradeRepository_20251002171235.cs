using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;
using StockTrading.API.Models;

namespace StockTrading.API.Repositories;

public class TradeRepository : ITradeRepository
{
    private readonly ApplicationDbContext _db;

    public TradeRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Trade>> GetByUserIdAsync(int userId)
    {
        return await _db.Trades.Where(t => t.UserId == userId).ToListAsync();
    }

    public async Task<Trade> AddAsync(Trade trade)
    {
        _db.Trades.Add(trade);
        await _db.SaveChangesAsync();
        return trade;
    }
}
