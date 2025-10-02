using StockTrading.API.Models;

namespace StockTrading.API.Repositories
{
    public interface ITradeRepository
    {
        Task<List<Trade>> GetByUserAsync(int userId);
        Task AddAsync(Trade trade);
    }
}
