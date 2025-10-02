namespace StockTrading.API.DTOs
{
    // Response từ endpoint: /quote
    public class StockQuoteDto
    {
        public decimal C { get; set; } // Current price
        public decimal H { get; set; } // High
        public decimal L { get; set; } // Low
        public decimal O { get; set; } // Open
        public decimal Pc { get; set; } // Previous close
    }
}
