namespace StockTrading.Blazor.Models
{
    public class TradeData
    {
        public decimal P { get; set; } // Price
        public string S { get; set; }  // Symbol
        public long T { get; set; }    // Timestamp
        public int V { get; set; }     // Volume
    }

    public class TradeMessage
    {
        public string Type { get; set; }
        public List<TradeData> Data { get; set; }
    }
}
