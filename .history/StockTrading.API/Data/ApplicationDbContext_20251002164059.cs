using Microsoft.EntityFrameworkCore;
using StockTrading.API.Models;

namespace StockTrading.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Trade> Trades { get; set; }
    public DbSet<Stock> Stocks { get; set; }
}
