using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;
using StockTrading.API.Repositories;
using StockTrading.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add DBContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITradeRepository, TradeRepository>();
builder.Services.AddScoped<IStockRepository, StockRepository>();

// Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITradeService, TradeService>();
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddHttpClient<IStockService, StockService>();
builder.Services.AddHttpClient(); // cho Stock API service
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
