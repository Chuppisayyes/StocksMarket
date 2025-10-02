using StockTrading.API.Models;

namespace StockTrading.API.Services;

public interface IStockService
{
    Task<Stock?> GetStockAsync(string symbol);
}
