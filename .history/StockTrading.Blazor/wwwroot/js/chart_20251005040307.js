PS E:\New folder\StockTrading.Blazor> dotnet watch run
dotnet watch 🔥 Hot reload enabled. For a list of supported edits, see https://aka.ms/dotnet/hot-reload.
  💡 Press "Ctrl + R" to restart.
dotnet watch ⌚ Building E:\New folder\StockTrading.Blazor\StockTrading.Blazor.csproj ...
dotnet watch 🔨 Build succeeded: E:\New folder\StockTrading.Blazor\StockTrading.Blazor.csproj
Using launch settings from E:\New folder\StockTrading.Blazor\Properties\launchSettings.json...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5074
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: E:\New folder\StockTrading.Blazor
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
warn: Microsoft.AspNetCore.Components.Server.Circuits.RemoteRenderer[100]
      Unhandled exception rendering component: Could not find 'initAllCharts' ('initAllCharts' was undefined).
Error: Could not find 'initAllCharts' ('initAllCharts' was undefined).
    at http://localhost:5074/_framework/blazor.server.js:1:537
    at Array.forEach (<anonymous>)
    at l.findFunction (http://localhost:5074/_framework/blazor.server.js:1:505)
    at _ (http://localhost:5074/_framework/blazor.server.js:1:5248)
    at http://localhost:5074/_framework/blazor.server.js:1:3041
    at new Promise (<anonymous>)
    at y.beginInvokeJSFromDotNet (http://localhost:5074/_framework/blazor.server.js:1:3004)
    at Xt._invokeClientMethod (http://localhost:5074/_framework/blazor.server.js:1:60890)
    at Xt._processIncomingData (http://localhost:5074/_framework/blazor.server.js:1:58279)
    at un.onreceive (http://localhost:5074/_framework/blazor.server.js:1:51920)
      Microsoft.JSInterop.JSException: Could not find 'initAllCharts' ('initAllCharts' was undefined).
Error: Could not find 'initAllCharts' ('initAllCharts' was undefined).
    at http://localhost:5074/_framework/blazor.server.js:1:537
    at Array.forEach (<anonymous>)
    at l.findFunction (http://localhost:5074/_framework/blazor.server.js:1:505)
    at _ (http://localhost:5074/_framework/blazor.server.js:1:5248)
    at http://localhost:5074/_framework/blazor.server.js:1:3041
    at new Promise (<anonymous>)
    at y.beginInvokeJSFromDotNet (http://localhost:5074/_framework/blazor.server.js:1:3004)
    at Xt._invokeClientMethod (http://localhost:5074/_framework/blazor.server.js:1:60890)
    at Xt._processIncomingData (http://localhost:5074/_framework/blazor.server.js:1:58279)
    at un.onreceive (http://localhost:5074/_framework/blazor.server.js:1:51920)
         at Microsoft.JSInterop.JSRuntime.InvokeAsync[TValue](Int64 targetInstanceId, String identifier, Object[] args)
         at Microsoft.JSInterop.JSRuntimeExtensions.InvokeVoidAsync(IJSRuntime jsRuntime, String identifier, Object[] args)
         at StockTrading.Blazor.Pages.Index.OnAfterRenderAsync(Boolean firstRender) in E:\New folder\StockTrading.Blazor\Pages\Index.razor:line 90
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.GetErrorHandledTask(Task taskToHandle, ComponentState owningComponentState)     
fail: Microsoft.AspNetCore.Components.Server.Circuits.CircuitHost[111]
      Unhandled exception in circuit 'Oizlv4jQjZFBjw4uQ_qjFxb5Qoq9m3OZW-SeHGTFHN0'.
      Microsoft.JSInterop.JSException: Could not find 'initAllCharts' ('initAllCharts' was undefined).
Error: Could not find 'initAllCharts' ('initAllCharts' was undefined).
    at http://localhost:5074/_framework/blazor.server.js:1:537
    at Array.forEach (<anonymous>)
    at l.findFunction (http://localhost:5074/_framework/blazor.server.js:1:505)
    at _ (http://localhost:5074/_framework/blazor.server.js:1:5248)
    at http://localhost:5074/_framework/blazor.server.js:1:3041
    at new Promise (<anonymous>)
    at y.beginInvokeJSFromDotNet (http://localhost:5074/_framework/blazor.server.js:1:3004)
    at Xt._invokeClientMethod (http://localhost:5074/_framework/blazor.server.js:1:60890)
    at Xt._processIncomingData (http://localhost:5074/_framework/blazor.server.js:1:58279)
    at un.onreceive (http://localhost:5074/_framework/blazor.server.js:1:51920)
         at Microsoft.JSInterop.JSRuntime.InvokeAsync[TValue](Int64 targetInstanceId, String identifier, Object[] args)
         at Microsoft.JSInterop.JSRuntimeExtensions.InvokeVoidAsync(IJSRuntime jsRuntime, String identifier, Object[] args)
         at StockTrading.Blazor.Pages.Index.OnAfterRenderAsync(Boolean firstRender) in E:\New folder\StockTrading.Blazor\Pages\Index.razor:line 90
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.GetErrorHandledTask(Task taskToHandle, ComponentState owningComponentState)     
✅ Finnhub connected
📩 Subscribed: AAPL
📩 Subscribed: MSFT
📩 Subscribed: GOOGL
📩 Subscribed: AMZN
📩 Subscribed: TSLA
📩 Subscribed: BINANCE:BTCUSDT
📩 Subscribed: BINANCE:ETHUSDT
📩 Subscribed: BINANCE:BNBUSDT
📩 Subscribed: BINANCE:SOLUSDT
📩 Subscribed: BINANCE:DOGEUSDT
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BNBUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BNBUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BNBUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BNBUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BNBUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:SOLUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:BTCUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:SOLUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:ETHUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected
⚠️ Skipped JS update for BINANCE:DOGEUSDT, circuit disconnected