using Microsoft.AspNetCore.Mvc;
using StockTrading.API.Services;

namespace StockTrading.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly StockService _stockService;

        public StocksController(StockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet("quote")]
        public async Task<IActionResult> GetQuote([FromQuery] string symbol)
        {
            var data = await _stockService.GetQuoteAsync(symbol);

            if (data == null)
                return NotFound(new { message = $"No data for symbol {symbol}" });

            return Ok(data); // ✅ giờ không bị lỗi cast nữa
        }


        [HttpGet("candles/{symbol}")]
        public async Task<IActionResult> GetCandles(string symbol, string resolution, long from, long to)
        {
            var data = await _stockService.GetCandlesAsync(symbol, resolution, from, to);
            return Ok(data);
        }
    }
}
