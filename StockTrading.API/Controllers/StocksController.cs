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
        // GET: api/stocks/top5
        [HttpGet("top5")]
        public async Task<IActionResult> GetTop5()
        {
            var stocks = await _stockService.GetTop5Async();
            return Ok(stocks);
        }

        // GET: api/stocks/candles/{symbol}
        [HttpGet("candles/{symbol}")]
        public async Task<IActionResult> GetCandle(
            string symbol,
            [FromQuery] string resolution,
            [FromQuery] long from,
            [FromQuery] long to)
        {
            var data = await _stockService.GetCandleAsync(symbol, resolution, from, to);
            return Ok(data);
        }

        [HttpGet("quote")]
        public async Task<IActionResult> GetQuote([FromQuery] string symbol)
        {
            var data = await _stockService.GetQuoteAsync(symbol);

            if (data == null)
                return NotFound(new { message = $"No data for symbol {symbol}" });

            return Ok(data);
        }


        [HttpGet("candle")]
        public async Task<IActionResult> GetCandle([FromQuery] string symbol, [FromQuery] string resolution = "5", [FromQuery] long from = 0, [FromQuery] long to = 0)
        {
            var data = await _stockService.GetCandleAsync(symbol, resolution, from, to);

            if (data == null || data.S != "ok")
                return NotFound(new { message = $"No candle data for {symbol}" });

            return Ok(data);
        }
    }
}
