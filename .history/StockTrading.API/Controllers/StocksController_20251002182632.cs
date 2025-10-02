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
