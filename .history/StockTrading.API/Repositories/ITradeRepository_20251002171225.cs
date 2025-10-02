using StockTrading.API.Models;

namespace StockTrading.API.Repositories;

public interface ITradeRepository
{
    Task<IEnumerable<Trade>> GetByUserIdAsync(int userId);
    Task<Trade> AddAsync(Trade trade);
}
