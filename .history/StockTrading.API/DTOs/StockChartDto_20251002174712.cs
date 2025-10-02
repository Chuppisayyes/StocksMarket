namespace StockTrading.API.DTOs
{
    public class TradeRequestDto
    {
        public int UserId { get; set; }
        public string StockSymbol { get; set; } = string.Empty;
        public string TradeType { get; set; } = string.Empty; // BUY / SELL
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
