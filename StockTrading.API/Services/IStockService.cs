using System.Threading.Tasks;
using StockTrading.API.DTOs;
namespace StockTrading.API.Services
{
    public interface IStockService
    {
        Task<StockQuoteDto> GetQuoteAsync(string symbol);
        Task<StockCandleDto> GetCandleAsync(string symbol, string resolution, long from, long to);
        Task<List<StockDto>> GetTop5Async();
    }
}

