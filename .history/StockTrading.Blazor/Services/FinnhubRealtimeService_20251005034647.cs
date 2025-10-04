using System;
using System.Text.Json;
using System.Threading.Tasks;
using Websocket.Client;
using StockTrading.Blazor.Models;

namespace StockTrading.Blazor.Services
{
    public class FinnhubRealtimeService : IDisposable
    {
        private readonly string _apiKey = "d3f5vnpr01qh40fh0n60d3f5vnpr01qh40fh0n6g";
        private WebsocketClient? _client;
        private bool _disposed;

        public event Action<string, decimal>? OnPriceUpdate;
        public event Action<string, decimal, DateTime>? OnPriceUpdateWithTime;

        // ✅ Thêm event mới tương thích với file Searching.razor
        public event Action<string, decimal, DateTime>? OnTradeReceived;

        public async Task ConnectAsync()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(FinnhubRealtimeService));
            if (_client != null && _client.IsRunning)
            {
                Console.WriteLine("⚠️ Finnhub WebSocket already connected.");
                return;
            }

            var url = new Uri($"wss://ws.finnhub.io?token={_apiKey}");
            _client = new WebsocketClient(url)
            {
                ReconnectTimeout = TimeSpan.FromSeconds(30),
                IsReconnectionEnabled = true
            };

            _client.ReconnectionHappened.Subscribe(info => Console.WriteLine($"🔄 WebSocket reconnected: {info.Type}"));
            _client.DisconnectionHappened.Subscribe(info => Console.WriteLine($"⚠️ WebSocket disconnected: {info.Type}"));

            _client.MessageReceived.Subscribe(msg =>
            {
                if (string.IsNullOrWhiteSpace(msg.Text)) return;
                try
                {
                    var tradeMsg = JsonSerializer.Deserialize<TradeMessage>(
                        msg.Text,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (tradeMsg?.data == null) return;

                    foreach (var trade in tradeMsg.data)
                    {
                        if (trade == null || string.IsNullOrEmpty(trade.s)) continue;

                        var tradeTime = DateTimeOffset.FromUnixTimeMilliseconds(trade.t).LocalDateTime;
                        Console.WriteLine($"📊 Trade update {trade.s} = {trade.p} at {tradeTime}");

                        OnPriceUpdate?.Invoke(trade.s, trade.p);
                        OnPriceUpdateWithTime?.Invoke(trade.s, trade.p, tradeTime);
                        OnTradeReceived?.Invoke(trade.s, trade.p, tradeTime);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error parsing message: {ex.Message}");
                }
            });

            await _client.Start();
            Console.WriteLine("✅ WebSocket connected to Finnhub");
        }

        public void SubscribeSymbol(string symbol)
        {
            if (_client == null || !_client.IsRunning)
            {
                Console.WriteLine("⚠️ WebSocket client not connected.");
                return;
            }

            if (string.IsNullOrWhiteSpace(symbol)) return;

            var subMsg = $"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}";
            _client.Send(subMsg);
            Console.WriteLine($"📩 Subscribed: {symbol}");
        }

        public void Disconnect()
        {
            _client?.Dispose();
            _client = null;
            Console.WriteLine("🔌 WebSocket disconnected");
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Disconnect();
            GC.SuppressFinalize(this);
        }
    }
}
