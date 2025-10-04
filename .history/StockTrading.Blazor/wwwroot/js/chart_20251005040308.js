// wwwroot/js/chart.js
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
                borderColor: '#04878a',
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
                y: { display: true, ticks: { color: '#333' } }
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
        window.initChart(symbol);
        return;
    }

    const data = chart.data.datasets[0].data;
    const labels = chart.data.labels;

    const now = new Date().toLocaleTimeString();
    labels.push(now);
    data.push(price);

    if (data.length > 30) {
        labels.shift();
        data.shift();
    }

    chart.update();
};
