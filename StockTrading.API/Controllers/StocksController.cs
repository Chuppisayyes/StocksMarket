using Microsoft.AspNetCore.Mvc;
using StockTrading.API.Services;

namespace StockTrading.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly IStockService _stockService;

        public StocksController(IStockService stockService)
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


    }
}
