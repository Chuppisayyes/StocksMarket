using StockTrading.API.DTOs;

namespace StockTrading.API.Services
{
    public interface IStockService
    {
        Task<List<StockDto>> GetTop5Async();
        Task<StockChartDto?> GetChartAsync(string symbol, string timeframe);
        Task UpdatePricesAsync();
    }
}
