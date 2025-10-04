using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace StockTrading.Blazor.Services
{
    public class FinnhubRealtimeService : IAsyncDisposable
    {
        private readonly ClientWebSocket _socket = new();
        private readonly Uri _url = new("wss://ws.finnhub.io?token=cd00q8iad3i9cdb7p7vgcd00q8iad3i9cdb7p80");
        private readonly ConcurrentDictionary<string, Action<decimal, DateTime>> _subscribers = new();
        private CancellationTokenSource? _cts;
        private Task? _listenerTask;
        private bool _isConnected = false;

        public event Action<string, decimal, DateTime>? TradeReceived;

        public async Task ConnectAsync()
        {
            if (_isConnected) return;
            try
            {
                _cts = new CancellationTokenSource();
                await _socket.ConnectAsync(_url, _cts.Token);
                _isConnected = true;
                Console.WriteLine("✅ WebSocket connected to Finnhub");
                _listenerTask = Task.Run(() => ListenAsync(_cts.Token));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Finnhub connection error: {ex.Message}");
            }
        }

        private async Task ListenAsync(CancellationToken token)
        {
            var buffer = new byte[8192];
            while (!token.IsCancellationRequested && _socket.State == WebSocketState.Open)
            {
                var result = await _socket.ReceiveAsync(buffer, token);
                if (result.MessageType == WebSocketMessageType.Close) break;

                var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                if (!json.Contains("\"data\"")) continue;

                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("data", out var trades))
                {
                    foreach (var trade in trades.EnumerateArray())
                    {
                        string symbol = trade.GetProperty("s").GetString() ?? "";
                        decimal price = trade.GetProperty("p").GetDecimal();
                        DateTime now = DateTime.Now;
                        TradeReceived?.Invoke(symbol, price, now);
                        if (_subscribers.TryGetValue(symbol, out var callback))
                            callback(price, now);
                    }
                }
            }
        }

        public async Task SubscribeSymbolAsync(string symbol)
        {
            if (_socket.State != WebSocketState.Open)
                await ConnectAsync();

            var msg = Encoding.UTF8.GetBytes($"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}");
            await _socket.SendAsync(msg, WebSocketMessageType.Text, true, CancellationToken.None);
            Console.WriteLine($"📩 Subscribed: {symbol}");
        }

        public void Subscribe(string symbol, Action<decimal, DateTime> callback)
        {
            _subscribers[symbol] = callback;
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                _cts?.Cancel();
                if (_socket.State == WebSocketState.Open)
                    await _socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Dispose", CancellationToken.None);
            }
            catch { }
        }
    }
}
