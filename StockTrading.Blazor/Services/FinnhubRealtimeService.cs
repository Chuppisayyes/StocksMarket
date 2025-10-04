using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace StockTrading.Blazor.Services
{
    public class FinnhubRealtimeService
    {
        private ClientWebSocket? _socket;
        private readonly Uri _url = new("wss://ws.finnhub.io?token=d3f5vnpr01qh40fh0n60d3f5vnpr01qh40fh0n6g");
        private readonly ConcurrentDictionary<string, Action<decimal, DateTime>> _subscribers = new();
        private bool _isConnecting = false;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public event Action<string, decimal, DateTime>? TradeReceived;

        // 🔹 Đảm bảo kết nối ổn định
        public async Task EnsureConnectedAsync()
        {
            if (_isConnecting || (_socket != null && _socket.State == WebSocketState.Open))
                return;

            _isConnecting = true;
            await _lock.WaitAsync();

            try
            {
                _socket = new ClientWebSocket();
                await _socket.ConnectAsync(_url, CancellationToken.None);
                Console.WriteLine("✅ Finnhub connected");

                _ = ListenAsync(_socket);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Finnhub connect failed: {ex.Message}");
            }
            finally
            {
                _isConnecting = false;
                _lock.Release();
            }
        }

        // 🔹 Lắng nghe dữ liệu realtime
        private async Task ListenAsync(ClientWebSocket socket)
        {
            var buffer = new byte[8192];
            while (socket.State == WebSocketState.Open)
            {
                var result = await socket.ReceiveAsync(buffer, CancellationToken.None);
                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    if (!doc.RootElement.TryGetProperty("data", out var arr))
                        continue;

                    foreach (var trade in arr.EnumerateArray())
                    {
                        var symbol = trade.GetProperty("s").GetString()!;
                        var price = trade.GetProperty("p").GetDecimal();
                        var now = DateTime.Now;

                        TradeReceived?.Invoke(symbol, price, now);

                        if (_subscribers.TryGetValue(symbol, out var cb))
                            cb(price, now);
                    }
                }
                catch { /* ignore malformed JSON */ }
            }

            Console.WriteLine("⚠️ Finnhub socket closed → reconnecting...");
            await Task.Delay(3000);
            await EnsureConnectedAsync();
        }

        // 🔹 Subscribe 1 mã
        public async Task SubscribeSymbolAsync(string symbol)
        {
            await EnsureConnectedAsync();
            if (_socket?.State != WebSocketState.Open)
                return;

            var msg = $"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}";
            await _socket.SendAsync(Encoding.UTF8.GetBytes(msg),
                                    WebSocketMessageType.Text,
                                    true,
                                    CancellationToken.None);
            Console.WriteLine($"📩 Subscribed: {symbol}");
        }

        // 🔹 Unsubscribe tất cả
        public async Task UnsubscribeAllAsync()
        {
            if (_socket?.State == WebSocketState.Open)
            {
                foreach (var symbol in _subscribers.Keys)
                {
                    var msg = $"{{\"type\":\"unsubscribe\",\"symbol\":\"{symbol}\"}}";
                    await _socket.SendAsync(Encoding.UTF8.GetBytes(msg),
                                            WebSocketMessageType.Text,
                                            true,
                                            CancellationToken.None);
                    Console.WriteLine($"🚫 Unsubscribed: {symbol}");
                }
            }
            _subscribers.Clear();
        }

        // 🔹 Cho phép subscribe kèm callback cục bộ
        public void Subscribe(string symbol, Action<decimal, DateTime> callback)
        {
            _subscribers[symbol] = callback;
        }
    }
}
