using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace StockTrading.API.Services
{
    public class StockService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public StockService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["Finnhub:ApiKey"]!;
        }

        public async Task<StockQuoteDto?> GetQuoteAsync(string symbol)
        {
            var url = $"https://finnhub.io/api/v1/quote?symbol={symbol}&token={_apiKey}";
            return await _http.GetFromJsonAsync<StockQuoteDto>(url);
        }

        public async Task<StockCandleDto?> GetCandlesAsync(string symbol, string resolution, long from, long to)
        {
            var url = $"https://finnhub.io/api/v1/stock/candle?symbol={symbol}&resolution={resolution}&from={from}&to={to}&token={_apiKey}";
            return await _http.GetFromJsonAsync<StockCandleDto>(url);
        }
    }

    // Dto cho giá hiện tại
    public class StockQuoteDto
    {
        public decimal c { get; set; } // current price
        public decimal h { get; set; } // high price of the day
        public decimal l { get; set; } // low price of the day
        public decimal o { get; set; } // open price of the day
        public decimal pc { get; set; } // previous close price
    }

    // Dto cho nến (candles)
    public class StockCandleDto
    {
        public List<long> t { get; set; } = new(); // timestamps
        public List<decimal> c { get; set; } = new(); // close prices
        public List<decimal> o { get; set; } = new(); // open prices
        public List<decimal> h { get; set; } = new(); // high prices
        public List<decimal> l { get; set; } = new(); // low prices
        public string s { get; set; } = ""; // status: "ok"
    }
}
