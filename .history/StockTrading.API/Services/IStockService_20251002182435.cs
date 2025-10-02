using System.Threading.Tasks;
using StockTrading.API.DTOs;
namespace StockTrading.API.Services
{
    public interface IStockService
    {
        Task<StockQuoteDto?> GetQuoteAsync(string symbol);
        Task<StockCandleDto?> GetCandlesAsync(string symbol, string resolution, long from, long to);
    }
}
