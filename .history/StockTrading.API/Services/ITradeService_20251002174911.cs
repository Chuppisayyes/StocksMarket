using StockTrading.API.DTOs;

namespace StockTrading.API.Services
{
    public interface ITradeService
    {
        Task<List<TradeResponseDto>> GetUserTrades(int userId);
        Task<TradeResponseDto> PlaceTrade(TradeRequestDto request);
    }
}
