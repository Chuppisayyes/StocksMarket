// === Chart functions ===
window.charts = {};

window.initChart = function (symbol) {
    const ctx = document.getElementById(`chart_${symbol}`);
    if (!ctx) return;

    const chart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: [],
            datasets: [{
                label: symbol,
                data: [],
                borderColor: '#006A71',
                backgroundColor: 'rgba(72,166,167,0.15)',
                borderWidth: 2,
                tension: 0.3,
                fill: true
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { display: false } },
            scales: {
                x: { display: false },
                y: { ticks: { color: '#333' } }
            }
        }
    });

    window.charts[symbol] = chart;
    console.log(`✅ Chart initialized for ${symbol}`);
};

window.updateChart = function (symbol, price) {
    const chart = window.charts[symbol];
    if (!chart) {
        console.warn(`⚠️ Chart not initialized for ${symbol}`);
        return;
    }

    const labels = chart.data.labels;
    const data = chart.data.datasets[0].data;

    const now = new Date().toLocaleTimeString();
    labels.push(now);
    data.push(price);

    if (data.length > 30) {
        labels.shift();
        data.shift();
    }

    chart.update();
};

// === Fix cho Index.razor gọi được ===
window.initAllCharts = function (symbols) {
    if (!Array.isArray(symbols)) return;
    symbols.forEach(symbol => {
        if (!window.charts[symbol]) {
            const canvas = document.getElementById(`chart_${symbol}`);
            if (canvas) window.initChart(symbol);
        }
    });
    console.log(`✅ Initialized ${symbols.length} charts.`);
};
