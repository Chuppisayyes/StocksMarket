using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;
using StockTrading.API.Models;

namespace StockTrading.API.Repositories;

public class StockRepository : IStockRepository
{
    private readonly ApplicationDbContext _db;

    public StockRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Stock?> GetBySymbolAsync(string symbol)
    {
        return await _db.Stocks.FirstOrDefaultAsync(s => s.Symbol == symbol);
    }

    public async Task<Stock> AddOrUpdateAsync(Stock stock)
    {
        var existing = await _db.Stocks.FirstOrDefaultAsync(s => s.Symbol == stock.Symbol);
        if (existing == null)
        {
            _db.Stocks.Add(stock);
        }
        else
        {
            existing.LastPrice = stock.LastPrice;
            existing.UpdatedAt = DateTime.Now;
        }
        await _db.SaveChangesAsync();
        return stock;
    }
}
