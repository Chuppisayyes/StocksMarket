protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (firstRender)
    {
        // Khởi tạo biểu đồ ngang mặc định cho tất cả symbol
        foreach (var item in cryptoList.Concat(stockList))
        {
            await JS.InvokeVoidAsync("initChart", item.Symbol);
        }
    }
}

protected override async Task OnInitializedAsync()
{
    await RealtimeService.ConnectAsync();

    RealtimeService.OnPriceUpdateWithTime += async (symbol, price, time) =>
    {
        var target = cryptoList.Concat(stockList).FirstOrDefault(s => s.Symbol == symbol);
        if (target != null)
        {
            target.LastPrice = target.Price;
            target.Price = price;

            target.Prices.Add(price);
            target.Times.Add(time.ToString("HH:mm:ss"));

            if (target.Prices.Count > 30)
            {
                target.Prices.RemoveAt(0);
                target.Times.RemoveAt(0);
            }

            await InvokeAsync(async () =>
            {
                // Luôn đảm bảo chart đã được tạo
                await JS.InvokeVoidAsync("initChart", target.Symbol);

                // Cập nhật realtime
                await JS.InvokeVoidAsync("updateChart", target.Times, target.Prices, target.Symbol, target.Price > target.LastPrice);

                StateHasChanged();
            });
        }
    };

    foreach (var item in cryptoList.Concat(stockList))
    {
        RealtimeService.SubscribeSymbol(item.Symbol);
    }
}
