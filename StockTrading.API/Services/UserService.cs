using StockTrading.API.Models;
using StockTrading.API.Repositories;

namespace StockTrading.API.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public Task<User?> GetUserAsync(int id) => _userRepo.GetByIdAsync(id);

    public Task<User> CreateUserAsync(User user) => _userRepo.AddAsync(user);
}
