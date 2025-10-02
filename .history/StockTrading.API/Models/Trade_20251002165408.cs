namespace StockTrading.API.Models;

public class Trade
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string StockSymbol { get; set; } = "";
    public string TradeType { get; set; } = ""; // BUY or SELL
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime TradeTime { get; set; } = DateTime.Now;

    public User? User { get; set; }
}
