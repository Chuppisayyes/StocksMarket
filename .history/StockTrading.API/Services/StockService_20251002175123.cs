using StockTrading.API.DTOs;
using StockTrading.API.Models;
using StockTrading.API.Repositories;
using System.Net.Http.Json;
using StockTrading.API.Data;

namespace StockTrading.API.Services
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _repo;
        private readonly HttpClient _http;

        public StockService(IStockRepository repo, IHttpClientFactory factory)
        {
            _repo = repo;
            _http = factory.CreateClient();
        }

        public async Task<List<StockDto>> GetTop5Async()
        {
            var stocks = await _repo.GetTop5Async();
            return stocks.Select(s => new StockDto
            {
                Symbol = s.Symbol,
                CompanyName = s.CompanyName ?? "",
                LastPrice = s.LastPrice,
                UpdatedAt = s.UpdatedAt
            }).ToList();
        }

        public async Task<StockChartDto?> GetChartAsync(string symbol, string timeframe)
        {
            var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}?interval={timeframe}&range=1mo";
            var response = await _http.GetFromJsonAsync<YahooResponse>(url);
            if (response?.chart?.result == null) return null;

            var result = response.chart.result.First();
            var labels = result.timestamp.Select(ts =>
                DateTimeOffset.FromUnixTimeSeconds(ts).ToLocalTime().ToString("dd/MM HH:mm")).ToList();
            var prices = result.indicators.First().quote.First().close
            .Select(c => (decimal)c)
            .ToList();

            return new StockChartDto { Labels = labels, Prices = prices };
        }

        public async Task UpdatePricesAsync()
        {
            var stocks = await _repo.GetTop5Async();
            foreach (var s in stocks)
            {
                var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{s.Symbol}?interval=1d&range=1d";
                var response = await _http.GetFromJsonAsync<YahooResponse>(url);
                if (response?.chart?.result != null)
                {
                    var lastClose = response.chart.result.First().indicators.First().quote.First().close.LastOrDefault();
                    if (lastClose > 0)
                    {
                        s.LastPrice = (decimal)lastClose;
                        s.UpdatedAt = DateTime.Now;
                        await _repo.UpdateAsync(s);
                    }
                }
            }
        }
    }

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
