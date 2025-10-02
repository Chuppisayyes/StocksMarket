using StockTrading.API.Models;
using StockTrading.API.Repositories;

namespace StockTrading.API.Services;

public class TradeService : ITradeService
{
    private readonly ITradeRepository _tradeRepo;

    public TradeService(ITradeRepository tradeRepo)
    {
        _tradeRepo = tradeRepo;
    }

    public Task<IEnumerable<Trade>> GetTradesByUserAsync(int userId) =>
        _tradeRepo.GetByUserIdAsync(userId);

    public Task<Trade> CreateTradeAsync(Trade trade) =>
        _tradeRepo.AddAsync(trade);
}
