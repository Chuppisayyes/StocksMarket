using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

public class StockService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey = "YOUR_API_KEY"; // thay bằng key của bạn

    public StockService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<StockQuote?> GetStockQuoteAsync(string symbol)
    {
        var url = $"https://finnhub.io/api/v1/quote?symbol={symbol}&token={_apiKey}";
        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<StockQuote>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}

public class StockQuote
{
    public decimal C { get; set; } // Current
    public decimal H { get; set; } // High
    public decimal L { get; set; } // Low
    public decimal O { get; set; } // Open
    public decimal Pc { get; set; } // Previous Close
    public long T { get; set; } // Timestamp
}
