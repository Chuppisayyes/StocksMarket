namespace StockTrading.API.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = "";
    public decimal Balance { get; set; } = 100000;

    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
}
