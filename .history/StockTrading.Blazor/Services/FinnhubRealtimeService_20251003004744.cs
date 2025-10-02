using System;
using System.Text.Json;
using System.Threading.Tasks;
using Websocket.Client;
using StockTrading.Blazor.Models;

namespace StockTrading.Blazor.Services
{
    public class FinnhubRealtimeService : IDisposable
    {
        // 🔑 Thay bằng API key của bạn (nếu dùng sandbox thì sẽ là "sandbox_xxx")
        private readonly string _apiKey = "d3f5vnpr01qh40fh0n60d3f5vnpr01qh40fh0n6g";
        private WebsocketClient? _client;

        // Event để đẩy giá mới ra UI
        public event Action<string, decimal>? OnPriceUpdate;

        /// <summary>
        /// Kết nối WebSocket đến Finnhub (chỉ connect 1 lần)
        /// </summary>
        public async Task ConnectAsync()
        {
            if (_client != null) return; // tránh connect lại nhiều lần

            var url = new Uri($"wss://ws.finnhub.io?token={_apiKey}");
            _client = new WebsocketClient(url)
            {
                ReconnectTimeout = TimeSpan.FromSeconds(30)
            };

            // Lắng nghe dữ liệu trả về
            _client.MessageReceived.Subscribe(msg =>
            {
                Console.WriteLine("WS RAW: " + msg.Text); // log dữ liệu thô

                try
                {
                    var tradeMsg = JsonSerializer.Deserialize<TradeMessage>(msg.Text,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (tradeMsg?.data != null)
                    {
                        foreach (var trade in tradeMsg.data)
                        {
                            Console.WriteLine($"Trade update {trade.s} = {trade.p}");
                            OnPriceUpdate?.Invoke(trade.s, trade.p);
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

        /// <summary>
        /// Subscribe symbol để nhận dữ liệu realtime
        /// </summary>
        public void SubscribeSymbol(string symbol)
        {
            if (_client != null)
            {
                var subMsg = $"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}";
                _client.Send(subMsg);
                Console.WriteLine("📩 Subscribed: " + symbol);
            }
        }

        /// <summary>
        /// Hủy đăng ký symbol
        /// </summary>
        public void UnsubscribeSymbol(string symbol)
        {
            if (_client != null)
            {
                var unsubMsg = $"{{\"type\":\"unsubscribe\",\"symbol\":\"{symbol}\"}}";
                _client.Send(unsubMsg);
                Console.WriteLine("❌ Unsubscribed: " + symbol);
            }
        }

        /// <summary>
        /// Ngắt kết nối WebSocket
        /// </summary>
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
