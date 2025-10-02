namespace StockTrading.API.Models;

public class Stock
{
    public int Id { get; set; }
    public string Symbol { get; set; } = "";
    public string? CompanyName { get; set; }
    public decimal LastPrice { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
