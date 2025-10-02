namespace StockTrading.API.DTOs
{
    public class StockDto
    {
           public string? Symbol { get; set; } = string.Empty;
           public string? CompanyName { get; set; } = null;
        public decimal LastPrice { get; set; }
        public DateTime UpdatedAt { get; set; }
           public decimal PercentChange { get; set; }
    }
}