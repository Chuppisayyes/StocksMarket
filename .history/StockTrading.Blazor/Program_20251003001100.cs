using StockTrading.b.Services;
using StockTrading.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// // HttpClient cho backend API
// builder.Services.AddHttpClient("", client =>
// {
//     client.BaseAddress = new Uri("http://localhost:5235/"); // ✅ đổi sang 5235
// });
builder.Services.AddSingleton<FinnhubRealtimeService>();
var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
