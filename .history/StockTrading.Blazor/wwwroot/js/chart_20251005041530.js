window.charts = {};

window.initChart = function (symbol) {
    const ctx = document.getElementById(`chart_${symbol}`);
    if (!ctx) return;

    if (window.charts[symbol]) window.charts[symbol].destroy();

    window.charts[symbol] = new Chart(ctx, {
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
                pointRadius: 0,
                fill: true
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            animation: false,
            scales: {
                x: { display: false },
                y: { display: false }
            }
        }
    });
};

window.updateChart = function (symbol, price) {
    const chart = window.charts[symbol];
    if (!chart) return;

    const now = new Date().toLocaleTimeString();
    const data = chart.data.datasets[0].data;
    const labels = chart.data.labels;

    labels.push(now);
    data.push(price);

    if (data.length > 20) {
        data.shift();
        labels.shift();
    }
    chart.update('none');
};

window.initAllCharts = function (symbols) {
    if (!Array.isArray(symbols)) return;
    symbols.forEach(symbol => {
        const canvas = document.getElementById(`chart_${symbol}`);
        if (canvas) window.initChart(symbol);
    });
};
