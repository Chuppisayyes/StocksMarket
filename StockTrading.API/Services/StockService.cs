
using System.Net.Http.Json;
using StockTrading.API.DTOs;
using StockTrading.API.Models;
using StockTrading.API.Repositories;

namespace StockTrading.API.Services
{
    public class StockService : IStockService
    {
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly IStockRepository _stockRepo;

        public StockService(HttpClient http, IConfiguration config, IStockRepository stockRepo)
        {
            _http = http;
            _apiKey = config["Finnhub:ApiKey"] ?? throw new ArgumentNullException("Finnhub API Key missing");
            _stockRepo = stockRepo;
        }

        public async Task<StockQuoteDto> GetQuoteAsync(string symbol)
        {
            var url = $"https://finnhub.io/api/v1/quote?symbol={symbol}&token={_apiKey}";
            var data = await _http.GetFromJsonAsync<StockQuoteDto>(url);
            if (data != null)
            {
                // Lưu/update DB
                var stock = await _stockRepo.GetBySymbolAsync(symbol);
                if (stock != null)
                {
                    stock.LastPrice = data.C;
                    stock.UpdatedAt = DateTime.UtcNow;
                    await _stockRepo.UpdateAsync(stock);
                }
            }
            return data ?? new StockQuoteDto();
        }

        public async Task<StockCandleDto> GetCandleAsync(string symbol, string resolution, long from, long to)
        {
            var url = $"https://finnhub.io/api/v1/stock/candle?symbol={symbol}&resolution={resolution}&from={from}&to={to}&token={_apiKey}";
            var data = await _http.GetFromJsonAsync<StockCandleDto>(url);
            return data ?? new StockCandleDto { S = "no_data" };
        }

        // Lấy top 5 stock realtime, nếu DB chưa có thì gọi Finnhub, lưu lại
        public async Task<List<StockDto>> GetTop5Async()
        {
            var stocks = await _stockRepo.GetTop5Async();
            var result = new List<StockDto>();
            var defaultSymbols = new[] { "AAPL", "MSFT", "TSLA", "AMZN", "GOOG" };

            if (stocks.Count == 0)
            {
                foreach (var symbol in defaultSymbols)
                {
                    var quote = await GetQuoteAsync(symbol);
                    var stock = new Stock
                    {
                        Symbol = symbol,
                        CompanyName = symbol, // Có thể gọi Finnhub /stock/profile2 để lấy tên công ty
                        LastPrice = quote.C,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await _stockRepo.UpdateAsync(stock);
                    result.Add(new StockDto
                    {
                        Symbol = symbol,
                        CompanyName = stock.CompanyName,
                        LastPrice = stock.LastPrice,
                        UpdatedAt = stock.UpdatedAt,
                        PercentChange = quote.Pc != 0 ? ((quote.C - quote.Pc) / quote.Pc) * 100 : 0
                    });
                }
            }
            else
            {
                foreach (var stock in stocks)
                {
                    var quote = await GetQuoteAsync(stock.Symbol);
                    result.Add(new StockDto
                    {
                        Symbol = stock.Symbol,
                        CompanyName = stock.CompanyName,
                        LastPrice = quote.C,
                        UpdatedAt = DateTime.UtcNow,
                        PercentChange = quote.Pc != 0 ? ((quote.C - quote.Pc) / quote.Pc) * 100 : 0
                    });
                }
            }
            return result;
        }
    }
}
