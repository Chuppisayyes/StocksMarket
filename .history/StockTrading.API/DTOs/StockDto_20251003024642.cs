namespace StockTrading.API.DTOs
{
    public class StockDto
    {
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public decimal LastPrice { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}