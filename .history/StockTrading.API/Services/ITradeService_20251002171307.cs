using StockTrading.API.Models;

namespace StockTrading.API.Services;

public interface ITradeService
{
    Task<IEnumerable<Trade>> GetTradesByUserAsync(int userId);
    Task<Trade> CreateTradeAsync(Trade trade);
}
