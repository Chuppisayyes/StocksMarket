using Microsoft.AspNetCore.Mvc;
using StockTrading.API.Models;
using System.Text.Json;

namespace StockTrading.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly HttpClient _http;

    public StocksController(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient();
    }

    [HttpGet("{symbol}")]
    public async Task<ActionResult<Stock>> GetStock(string symbol)
    {
        string apiKey = "YOUR_API_KEY"; // lấy từ AlphaVantage hoặc Finnhub
        string url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={apiKey}";

        var json = await _http.GetStringAsync(url);
        var doc = JsonDocument.Parse(json);

        if (doc.RootElement.TryGetProperty("Global Quote", out var quote))
        {
            var stock = new Stock
            {
                Symbol = symbol,
                LastPrice = decimal.Parse(quote.GetProperty("05. price").GetString()!)
            };
            return stock;
        }

        return NotFound();
    }
}
