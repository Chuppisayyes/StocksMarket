using StockTrading.API.Models;

namespace StockTrading.API.Repositories;

public interface IStockRepository
{
    Task<Stock?> GetBySymbolAsync(string symbol);
    Task<Stock> AddOrUpdateAsync(Stock stock);
}
