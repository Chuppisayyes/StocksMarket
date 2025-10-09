# StockTrading.Blazor — Real-time Investment Dashboard  

### Author: **Nguyen Hoang Van – UEH**  
---
## 1. Tổng quan dự án  

**StockTrading.Blazor** là một ứng dụng web được phát triển bằng **.NET 8 (Blazor Server)**, mô phỏng hệ thống giao dịch và theo dõi thị trường tài chính toàn cầu.  

Mục tiêu của dự án là xây dựng **dashboard đầu tư hiện đại**, cung cấp cho người dùng khả năng:
- Theo dõi giá cổ phiếu & tiền điện tử **thời gian thực (real-time)**  
- Phân tích xu hướng biến động qua **biểu đồ cập nhật trực tiếp**  
- Quản lý **danh mục đầu tư cá nhân (Portfolio)**  
- Cập nhật **tin tức kinh tế - tài chính toàn cầu**  
- Giao diện tối ưu, trực quan, thân thiện và responsive trên mọi thiết bị  

---

## 2. Công nghệ sử dụng  

| Layer | Công nghệ / Thư viện |
|-------|-----------------------|
| **Frontend** | Blazor Server (.NET 8), Razor Components, Bootstrap 5, Chart.js |
| **Backend** | C#, Finnhub WebSocket API |
| **Realtime** | WebSocket Client (`ClientWebSocket`) |
| **UI/UX Design** | Bootstrap Icons, Poppins Font, Gradient Themes |
| **IDE** | Visual Studio 2022 |
| **Database (giả lập)** | Dữ liệu thị trường giả lập kết hợp dữ liệu thật từ Finnhub |
| **Tools** | Git, Docker (nếu cần DB hoặc môi trường test) |

---

## 3. Cấu trúc thư mục chính  

```
StockTrading.Blazor/
│
├── Pages/
│   ├── Index.razor          → Trang chủ (carousel + top stocks/cryptos)
│   ├── Searching.razor      → Trang tìm kiếm realtime (Live price & chart)
│   ├── Stocks.razor         → Tổng quan thị trường (stock tables)
│   ├── Markets.razor        → Tổng quan thị trường (crypto tables)
│   ├── Portfolio.razor      → Quản lý danh mục đầu tư (Profit/Loss)
│   ├── News.razor           → Tin tức tài chính toàn cầu
│   ├── About.razor          → Giới thiệu nền tảng & nhóm phát triển
│   ├── Contact.razor        → Liên hệ & bản đồ Google Map
│
├── Shared/
│   ├── MainLayout.razor     → Layout tổng (Navbar + Footer)
│   ├── Footer.razor         → Chân trang 
│   ├── Navmenu.razor        → Header 
│
├── Services/
│   ├── FinnhubRealtimeService.cs → Xử lý WebSocket nhận dữ liệu realtime
│
├── wwwroot/
│   ├── css/                 → Custom style, theme Poppins, bootstrap override
│   ├── js/                  → Chart.js scripts (init/update realtime)
│
├── Program.cs               → Cấu hình service DI & khởi chạy ứng dụng
└── README.md                → Tệp mô tả (bạn đang đọc)
```
---

## 4. Các chức năng chính đã xây dựng  

### **Trang chủ – Index.razor**
- Carousel hiển thị **tin tức tài chính nổi bật**  
- Hai khu vực chính:  
  - **Top 5 Stocks** (AAPL, MSFT, GOOGL, AMZN, TSLA)  
  - **Top 5 Cryptos** (BTC, ETH, BNB, SOL, DOGE)  
- Mỗi thẻ hiển thị: tên mã, giá hiện tại, hướng biến động (↑/↓) và mini chart realtime.  
- Dữ liệu cập nhật qua `FinnhubRealtimeService`.  

### **Trang tìm kiếm realtime – Searching.razor**
- Nhập mã **Stock/Crypto (e.g., AAPL, BINANCE:BTCUSDT)**.  
- Hiển thị giá cập nhật realtime + **biểu đồ Chart.js**.  
- Dữ liệu: tên mã, giá, trạng thái (xanh/đỏ), thời gian cập nhật, biểu đồ động.  
- UI gradient sáng, responsive, hiện đại.

### **Trang thị trường – Markets.razor**
- 2 bảng: **Top Performing Stocks** và **Top Cryptocurrencies**.  
- Hiển thị: Symbol | Price | %Change (màu động).  
- Giao diện card đôi, responsive.

### **Trang danh mục đầu tư – Portfolio.razor**
- Bảng: Symbol | Quantity | Avg Price | Current | Profit/Loss.  
- Logic tính lợi nhuận: `(Current - Avg) * Qty`.  
- Màu xanh/đỏ thể hiện lời/lỗ.

### **Trang tin tức – News.razor**
- Tin tức thật từ Reuters, Bloomberg, CNBC.  
- Tin nổi bật (featured) + grid card tin khác, có ảnh và hiệu ứng hover.  
- Giao diện chuyên nghiệp như tạp chí tài chính.

### **Trang giới thiệu – About.razor**
- Giới thiệu nền tảng **SMD Investment**.  
- Hiển thị thành viên nhóm (Dev, UI/UX, Data Engineer).  
- Responsive và có nút liên hệ.

### **Trang liên hệ – Contact.razor**
- Form nhập Name, Email, Message.  
- Google Map vị trí Hà Nội/HCM.  
- Có icon social media (Facebook, LinkedIn...).

### **Footer – Footer.razor**
- Gradient nền (#0b1623 → #12273e).  
- Gồm 4 phần: Giới thiệu, Quick Links, Services, Newsletter.  
- Hiệu ứng hover, responsive, đồng bộ typography.

---

## 5. Logic realtime – `FinnhubRealtimeService.cs`

### Chức năng chính:
| Hàm | Chức năng |
|------|------------|
| `EnsureConnectedAsync()` | Đảm bảo kết nối WebSocket Finnhub luôn mở |
| `ListenAsync()` | Lắng nghe dữ liệu JSON stream từ Finnhub |
| `SubscribeSymbolAsync(symbol)` | Đăng ký nhận giá realtime |
| `UnsubscribeAllAsync()` | Hủy toàn bộ subscription |
| `TradeReceived` (Event) | Phát tín hiệu realtime tới các UI component |

---

## 6. Những kỹ năng & đóng góp cá nhân

| Kỹ năng | Mô tả |
|----------|--------|
| Phân tích & thiết kế hệ thống | Xác định module, cấu trúc, logic realtime. |
| Lập trình C#/.NET | Viết `FinnhubRealtimeService` + xử lý event WebSocket. |
| Thiết kế UI/UX | Tạo toàn bộ layout, màu sắc, font, hiệu ứng, responsive. |
| API Integration | Kết nối & stream dữ liệu từ Finnhub API. |
| Quản lý trạng thái | Dùng event binding & `StateHasChanged()` để cập nhật realtime. |
| Documentation | Viết tài liệu kỹ thuật và báo cáo README hoàn chỉnh. |

---

## 7. Cách chạy dự án

```bash
git clone https://github.com/yourusername/StockTrading.Blazor.git
cd StockTrading.Blazor
dotnet restore
dotnet run
# => Mở trình duyệt: https://localhost:5074
```

---

## 8. Thông tin nhóm & bản quyền  

**Người phát triển chính:** Nguyen Hoang Van  
**Giảng viên hướng dẫn:** TS. Dang Ngoc Hoang Thanh  
**Trường:** University of Economics Ho Chi Minh City 
**Nguồn dữ liệu realtime:** [Finnhub.io](https://finnhub.io)  
**License:** MIT © 2025 – StockTrading.Blazor Project  

---

## 9. Tổng kết

Dự án thể hiện:  
- Hiểu biết về **Blazor Server & WebSocket realtime programming**  
- Thiết kế **UI hiện đại chuẩn Fintech**  
- Khả năng **tích hợp API & xây dựng dashboard động**  

