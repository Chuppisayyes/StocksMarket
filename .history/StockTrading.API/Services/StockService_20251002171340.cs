using StockTrading.API.Models;
using StockTrading.API.Repositories;

namespace StockTrading.API.Services;

public class StockService : IStockService
{
    private readonly IStockRepository _stockRepo;

    public StockService(IStockRepository stockRepo)
    {
        _stockRepo = stockRepo;
    }

    public Task<Stock?> GetStockAsync(string symbol) =>
        _stockRepo.GetBySymbolAsync(symbol);
}
