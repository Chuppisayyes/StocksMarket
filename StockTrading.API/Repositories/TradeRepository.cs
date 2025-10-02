using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;
using StockTrading.API.Models;

namespace StockTrading.API.Repositories
{
    public class TradeRepository : ITradeRepository
    {
        private readonly ApplicationDbContext _db;
        public TradeRepository(ApplicationDbContext db) { _db = db; }

        public async Task<List<Trade>> GetByUserAsync(int userId)
            => await _db.Trades.Where(t => t.UserId == userId).OrderByDescending(t => t.TradeTime).ToListAsync();

        public async Task AddAsync(Trade trade)
        {
            _db.Trades.Add(trade);
            await _db.SaveChangesAsync();
        }
    }
}
