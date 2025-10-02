using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;
using StockTrading.API.Models;

namespace StockTrading.API.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _db;

        public StockRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Stock>> GetTop5Async()
            => await _db.Stocks.OrderBy(s => s.Id).Take(5).ToListAsync();

        public async Task<Stock?> GetBySymbolAsync(string symbol)
            => await _db.Stocks.FirstOrDefaultAsync(s => s.Symbol == symbol);

        public async Task UpdateAsync(Stock stock)
        {
            _db.Stocks.Update(stock);
            await _db.SaveChangesAsync();
        }
    }
}
