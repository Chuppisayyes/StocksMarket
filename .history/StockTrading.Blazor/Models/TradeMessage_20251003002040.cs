using System.Collections.Generic;

namespace StockTrading.Blazor.Models
{
    public class TradeData
    {
        public decimal p { get; set; } // Price
        public string s { get; set; }  // Symbol
        public long t { get; set; }    // Timestamp
        public int v { get; set; }     // Volume
    }

    public class TradeMessage
    {
        public string type { get; set; }
        public List<TradeData> data { get; set; }
    }
}
