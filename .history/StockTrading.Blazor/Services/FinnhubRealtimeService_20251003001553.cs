using System;
using System.Text.Json;
using System.Threading.Tasks;
using Websocket.Client;
using StockTrading.Blazor.Models;

namespace StockTrading.Blazor.Services
{
    public class FinnhubRealtimeService : IDisposable
    {
        private readonly string _apiKey = "d3f5vnpr01qh40fh0n60d3f5vnpr01qh40fh0n6g"; // 🔑 API Key của bạn
        private WebsocketClient? _client;

        // Event để đẩy giá mới ra UI
        public event Action<string, decimal>? OnPriceUpdate;

        public async Task ConnectAsync()
        {
            if (_client != null) return; // tránh connect nhiều lần

            var url = new Uri($"wss://ws.finnhub.io?token={_apiKey}");
            _client = new WebsocketClient(url);

            _client.MessageReceived.Subscribe(msg =>
            {
                Console.WriteLine("WS: " + msg.Text); // log raw message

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
                catch (Exception ex)
                {
                    Console.WriteLine("Parse error: " + ex.Message);
                }
            });

            await _client.Start();
        }

        public void SubscribeSymbol(string symbol)
        {
            if (_client != null)
            {
                var subMsg = $"{{\"type\":\"subscribe\",\"symbol\":\"{symbol}\"}}";
                _client.Send(subMsg);
                Console.WriteLine("Subscribed: " + symbol);
            }
        }

        public void UnsubscribeSymbol(string symbol)
        {
            if (_client != null)
            {
                var unsubMsg = $"{{\"type\":\"unsubscribe\",\"symbol\":\"{symbol}\"}}";
                _client.Send(unsubMsg);
                Console.WriteLine("Unsubscribed: " + symbol);
            }
        }

        public void Disconnect()
        {
            _client?.Dispose();
            _client = null;
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
