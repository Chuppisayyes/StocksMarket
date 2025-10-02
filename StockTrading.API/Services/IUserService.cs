using StockTrading.API.Models;

namespace StockTrading.API.Services;

public interface IUserService
{
    Task<User?> GetUserAsync(int id);
    Task<User> CreateUserAsync(User user);
}
