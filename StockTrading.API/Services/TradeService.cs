using StockTrading.API.DTOs;
using StockTrading.API.Models;
using StockTrading.API.Repositories;
using StockTrading.API.Data; 

namespace StockTrading.API.Services
{
    public class TradeService : ITradeService
    {
        private readonly ITradeRepository _repo;
        private readonly ApplicationDbContext _db;

        public TradeService(ITradeRepository repo, ApplicationDbContext db)
        {
            _repo = repo;
            _db = db;
        }

        public async Task<List<TradeResponseDto>> GetUserTrades(int userId)
        {
            var trades = await _repo.GetByUserAsync(userId);
            return trades.Select(t => new TradeResponseDto
            {
                Id = t.Id,
                StockSymbol = t.StockSymbol,
                TradeType = t.TradeType,
                Quantity = t.Quantity,
                Price = t.Price,
                TradeTime = t.TradeTime,
                NewBalance = _db.Users.Find(t.UserId)?.Balance ?? 0
            }).ToList();
        }

        public async Task<TradeResponseDto> PlaceTrade(TradeRequestDto request)
        {
            var user = await _db.Users.FindAsync(request.UserId)
                ?? throw new Exception("User not found");

            if (request.TradeType == "BUY")
            {
                var cost = request.Price * request.Quantity;
                if (user.Balance < cost)
                    throw new Exception("Not enough balance");

                user.Balance -= cost;
            }
            else if (request.TradeType == "SELL")
            {
                user.Balance += request.Price * request.Quantity;
            }

            var trade = new Trade
            {
                UserId = request.UserId,
                StockSymbol = request.StockSymbol,
                TradeType = request.TradeType,
                Quantity = request.Quantity,
                Price = request.Price,
                TradeTime = DateTime.Now
            };

            await _repo.AddAsync(trade);

            return new TradeResponseDto
            {
                Id = trade.Id,
                StockSymbol = trade.StockSymbol,
                TradeType = trade.TradeType,
                Quantity = trade.Quantity,
                Price = trade.Price,
                TradeTime = trade.TradeTime,
                NewBalance = user.Balance
            };
        }
    }
}
