using StockTrading.API.Models;

namespace StockTrading.API.Repositories
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetTop5Async();
        Task<Stock?> GetBySymbolAsync(string symbol);
        Task UpdateAsync(Stock stock);
    }
}
