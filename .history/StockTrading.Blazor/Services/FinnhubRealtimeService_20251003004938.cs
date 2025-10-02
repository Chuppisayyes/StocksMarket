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

        // Event cũ: giữ nguyên để không ảnh hưởng code đã viết
        public event Action<string, decimal>? OnPriceUpdate;

        // Event mới: thêm timestamp
        public event Action<string, decimal, DateTime>? OnPriceUpdateWithTime;

        public async Task ConnectAsync()
        {
            if (_client != null) return;

            var url = new Uri($"wss://ws.finnhub.io?token={_apiKey}");
            _client = new WebsocketClient(url)
            {
                ReconnectTimeout = TimeSpan.FromSeconds(30)
            };

            _client.MessageReceived.Subscribe(msg =>
            {
                Console.WriteLine("WS RAW: " + msg.Text);

                try
                {
                    var tradeMsg = JsonSerializer.Deserialize<TradeMessage>(msg.Text,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (tradeMsg?.data != null)
                    {
                        foreach (var trade in tradeMsg.data)
                        {
                            // Convert timestamp Unix ms -> DateTime local
                            var tradeTime = DateTimeOffset.FromUnixTimeMilliseconds(trade.t).LocalDateTime;

                            Console.WriteLine($"Trade update {trade.s} = {trade.p} at {tradeTime}");

                            // gọi event cũ
                            OnPriceUpdate?.Invoke(trade.s, trade.p);

                            // gọi event mới có thời gian
                            OnPriceUpdateWithTime?.Invoke(trade.s, trade.p, tradeTime);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Parse error: " + ex.Message);
                }
            });

            await _client.Start();
            Console.WriteLine("✅ WebSocket connected to Finnhub");
        }

        public void SubscribeSymbol(string symbol)
        {
            if (_client != null)
            {
                var subMsg = $"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}";
                _client.Send(subMsg);
                Console.WriteLine("📩 Subscribed: " + symbol);
            }
        }

        public void UnsubscribeSymbol(string symbol)
        {
            if (_client != null)
            {
                var unsubMsg = $"{{\"type\":\"unsubscribe\",\"symbol\":\"{symbol}\"}}";
                _client.Send(unsubMsg);
                Console.WriteLine("❌ Unsubscribed: " + symbol);
            }
        }

        public void Disconnect()
        {
            _client?.Dispose();
            _client = null;
            Console.WriteLine("🔌 WebSocket disconnected");
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
