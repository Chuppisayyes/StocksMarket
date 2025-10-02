using System;
using System.Text.Json;
using System.Threading.Tasks;
using Websocket.Client;
using StockTrading.Blazor.Models;

namespace StockTrading.Blazor.Services
{
    public class FinnhubRealtimeService : IDisposable
    {
        private readonly string _apiKey = "d3f5vnpr01qh40fh0n60d3f5vnpr01qh40fh0n6g"; // 🔑 thay bằng API key của bạn
        private WebsocketClient? _client;

        // Event để đẩy giá mới ra UI
        public event Action<string, decimal>? OnPriceUpdate;

        public async Task ConnectAsync(string symbol)
        {
            var url = new Uri($"wss://ws.finnhub.io?token={_apiKey}");
            _client = new WebsocketClient(url);

            _client.MessageReceived.Subscribe(msg =>
            {
                try
                {
                    var tradeMsg = JsonSerializer.Deserialize<TradeMessage>(msg.Text,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (tradeMsg?.Data != null)
                    {
                        foreach (var trade in tradeMsg.Data)
                        {
                            OnPriceUpdate?.Invoke(trade.S, trade.P);
                        }
                    }
                }
                catch
                {
                    // bỏ qua lỗi parse
                }
            });

            await _client.Start();

            // Gửi request subscribe symbol
            var subMsg = $"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}";
            _client.Send(subMsg);
        }

        public void Unsubscribe(string symbol)
        {
            if (_client != null)
            {
                var unsubMsg = $"{{\"type\":\"unsubscribe\",\"symbol\":\"{symbol}\"}}";
                _client.Send(unsubMsg);
            }
        }

        public void Disconnect()
        {
            _client?.Dispose();
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
