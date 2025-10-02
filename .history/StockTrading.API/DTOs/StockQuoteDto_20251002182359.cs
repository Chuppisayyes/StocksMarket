namespace StockTrading.API.DTOs
{
    // Response từ endpoint: /quote
    public class StockQuoteDto
    {
        public decimal C { get; set; } // Current price
        public decimal H { get; set; } // High price of the day
        public decimal L { get; set; } // Low price of the day
        public decimal O { get; set; } // Open price of the day
        public decimal Pc { get; set; } // Previous close price
        public long T { get; set; }     // Timestamp
    }
}
