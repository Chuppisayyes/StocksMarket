using System.Net.Http.Json;
using StockTrading.API.DTOs;

namespace StockTrading.API.Services
{
    public class StockService : IStockService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public StockService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["Finnhub:ApiKey"] ?? throw new ArgumentNullException("Finnhub API Key missing");
        }

        public async Task<StockQuoteDto> GetQuoteAsync(string symbol)
        {
            var url = $"https://finnhub.io/api/v1/quote?symbol={symbol}&token={_apiKey}";
            var data = await _http.GetFromJsonAsync<StockQuoteDto>(url);
            return data ?? new StockQuoteDto();
        }

        public async Task<StockCandleDto> GetCandleAsync(string symbol, string resolution, long from, long to)
        {
            var url = $"https://finnhub.io/api/v1/stock/candle?symbol={symbol}&resolution={resolution}&from={from}&to={to}&token={_apiKey}";
            var data = await _http.GetFromJsonAsync<StockCandleDto>(url);
            return data ?? new StockCandleDto { S = "no_data" };
        }
    }
}
