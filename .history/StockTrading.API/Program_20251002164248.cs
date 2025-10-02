using Microsoft.EntityFrameworkCore;
using StockTrading.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add DBContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddHttpClient();
var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
