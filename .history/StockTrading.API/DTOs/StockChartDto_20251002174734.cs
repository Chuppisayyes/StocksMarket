namespace StockTrading.API.DTOs
{
    public class StockChartDto
    {
        public List<string> Labels { get; set; } = new();
        public List<decimal> Prices { get; set; } = new();
    }
}
