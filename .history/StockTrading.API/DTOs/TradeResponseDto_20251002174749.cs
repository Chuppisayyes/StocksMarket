namespace StockTrading.API.DTOs
{
    public class TradeResponseDto
    {
        public int Id { get; set; }
        public string StockSymbol { get; set; } = string.Empty;
        public string TradeType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime TradeTime { get; set; }
        public decimal NewBalance { get; set; }
    }
}
