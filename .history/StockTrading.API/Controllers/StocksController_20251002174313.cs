using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;
using StockTrading.API.Models;
using System.Net.Http.Json;

namespace StockTrading.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly HttpClient _http;

        public StocksController(ApplicationDbContext db, IHttpClientFactory httpFactory)
        {
            _db = db;
            _http = httpFactory.CreateClient();
        }

        // GET: api/stocks/top5
        [HttpGet("top5")]
        public async Task<IActionResult> GetTop5()
        {
            var stocks = await _db.Stocks
                                  .OrderBy(s => s.Id)
                                  .Take(5)
                                  .ToListAsync();
            return Ok(stocks);
        }

        // GET: api/stocks/{symbol}?timeframe=1d
        [HttpGet("{symbol}")]
        public async Task<IActionResult> GetChartData(string symbol, [FromQuery] string timeframe = "1d")
        {
            // gọi API bên thứ 3, ví dụ Finnhub.io hoặc Yahoo Finance
            var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}?interval={timeframe}&range=1mo";
            var response = await _http.GetFromJsonAsync<YahooResponse>(url);

            if (response == null || response.chart.result == null) return NotFound();

            var result = response.chart.result.First();

            var labels = result.timestamp.Select(ts => 
                DateTimeOffset.FromUnixTimeSeconds(ts).ToLocalTime().ToString("dd/MM HH:mm")).ToList();

            var prices = result.indicators.quote.First().close;

            return Ok(new StockChartDto
            {
                Labels = labels,
                Prices = prices
            });
        }

        // API cập nhật giá realtime về DB
        [HttpPost("update")]
        public async Task<IActionResult> UpdatePrices()
        {
            var stocks = await _db.Stocks.ToListAsync();
            foreach (var s in stocks)
            {
                var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{s.Symbol}?interval=1d&range=1d";
                var response = await _http.GetFromJsonAsync<YahooResponse>(url);
                if (response?.chart?.result != null)
                {
                    var lastClose = response.chart.result.First().indicators.quote.First().close.LastOrDefault();
                    if (lastClose > 0)
                    {
                        s.LastPrice = (decimal)lastClose;
                        s.UpdatedAt = DateTime.Now;
                    }
                }
            }
            await _db.SaveChangesAsync();
            return Ok(stocks);
        }
    }

    public class StockChartDto
    {
        public List<string> Labels { get; set; } = new();
        public List<double> Prices { get; set; } = new();
    }

    // map JSON từ Yahoo
    public class YahooResponse
    {
        public Chart chart { get; set; }
    }

    public class Chart
    {
        public List<Result> result { get; set; }
    }

    public class Result
    {
        public List<long> timestamp { get; set; }
        public List<Indicator> indicators { get; set; }
    }

    public class Indicator
    {
        public List<Quote> quote { get; set; }
    }

    public class Quote
    {
        public List<double> close { get; set; }
    }
}
