using System.Collections.Generic;

namespace StockTrading.API.DTOs
{
    // Response từ endpoint: /stock/candle
    public class StockCandleDto
    {
        public List<decimal> C { get; set; } = new(); // Close prices
        public List<decimal> O { get; set; } = new(); // Open prices
        public List<decimal> H { get; set; } = new(); // High prices
        public List<decimal> L { get; set; } = new(); // Low prices
        public List<long> T { get; set; } = new();    // Timestamps
        public string S { get; set; } = "";           // Status (ok, no_data)
    }
}
