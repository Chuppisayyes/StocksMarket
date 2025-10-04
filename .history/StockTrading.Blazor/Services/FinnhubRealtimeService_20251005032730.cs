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

        // Event cũ (giữ tương thích ngược)
        public event Action<string, decimal>? OnPriceUpdate;

        // Event mới (thêm timestamp)
        public event Action<string, decimal, DateTime>? OnPriceUpdateWithTime;

        // =======================
        // Kết nối WebSocket
        // =======================
        public async Task ConnectAsync()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(FinnhubRealtimeService));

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

            _client.ReconnectionHappened.Subscribe(info =>
            {
                Console.WriteLine($"🔄 WebSocket reconnected: {info.Type}");
            });

            _client.DisconnectionHappened.Subscribe(info =>
            {
                Console.WriteLine($"⚠️ WebSocket disconnected: {info.Type}");
            });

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

                        // Convert timestamp Unix ms -> DateTime local
                        var tradeTime = DateTimeOffset.FromUnixTimeMilliseconds(trade.t).LocalDateTime;

                        Console.WriteLine($"📊 Trade update {trade.s} = {trade.p} at {tradeTime}");

                        // Gọi event cũ
                        OnPriceUpdate?.Invoke(trade.s, trade.p);

                        // Gọi event mới (có timestamp)
                        OnPriceUpdateWithTime?.Invoke(trade.s, trade.p, tradeTime);
                    }
                }
                catch (JsonException jex)
                {
                    Console.WriteLine($"❌ JSON parse error: {jex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Message error: {ex.Message}");
                }
            });

            await _client.Start();
            Console.WriteLine("✅ WebSocket connected to Finnhub");
        }

        // =======================
        // Đăng ký mã chứng khoán
        // =======================
        public void SubscribeSymbol(string symbol)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(FinnhubRealtimeService));

            if (string.IsNullOrWhiteSpace(symbol))
            {
                Console.WriteLine("⚠️ Invalid symbol (empty).");
                return;
            }

            if (_client == null || !_client.IsRunning)
            {
                Console.WriteLine("⚠️ WebSocket client not connected.");
                return;
            }

            var subMsg = $"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}";
            _client.Send(subMsg);
            Console.WriteLine($"📩 Subscribed: {symbol}");
        }

        // =======================
        // Hủy đăng ký mã
        // =======================
        public void UnsubscribeSymbol(string symbol)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(FinnhubRealtimeService));

            if (string.IsNullOrWhiteSpace(symbol))
            {
                Console.WriteLine("⚠️ Invalid symbol (empty).");
                return;
            }

            if (_client == null || !_client.IsRunning)
            {
                Console.WriteLine("⚠️ WebSocket client not connected.");
                return;
            }

            var unsubMsg = $"{{\"type\":\"unsubscribe\",\"symbol\":\"{symbol}\"}}";
            _client.Send(unsubMsg);
            Console.WriteLine($"❌ Unsubscribed: {symbol}");
        }

        // =======================
        // Ngắt kết nối
        // =======================
        public void Disconnect()
        {
            if (_disposed) return;

            try
            {
                _client?.Dispose();
                _client = null;
                Console.WriteLine("🔌 WebSocket disconnected");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error while disconnecting: {ex.Message}");
            }
        }

        // =======================
        // Giải phóng tài nguyên
        // =======================
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            Disconnect();
            GC.SuppressFinalize(this);
        }
    }
}
