var charts = {};

function initChart(symbol) {
    const ctx = document.getElementById('chart-' + symbol)?.getContext('2d');
    if (!ctx) return;

    if (charts[symbol]) charts[symbol].destroy();

    charts[symbol] = new Chart(ctx, {
        type: 'line',
        data: {
            labels: [],
            datasets: [{
                label: symbol,
                data: [],
                borderColor: 'rgba(0,123,255,1)',
                backgroundColor: 'rgba(0,123,255,0.1)',
                borderWidth: 2,
                tension: 0.3,
                fill: true,
                pointRadius: 0
            }]
        },
        options: {
            responsive: true,
            animation: false,
            scales: {
                x: { display: false },
                y: { display: true }
            },
            plugins: {
                legend: { display: false }
            }
        }
    });
}

function updateChart(labels, data, symbol, isUp) {
    if (!charts[symbol]) initChart(symbol);
    const chart = charts[symbol];
    chart.data.labels = labels;
    chart.data.datasets[0].data = data;
    chart.data.datasets[0].borderColor = isUp ? 'rgba(0,200,0,1)' : 'rgba(255,0,0,1)';
    chart.data.datasets[0].backgroundColor = isUp ? 'rgba(0,200,0,0.1)' : 'rgba(255,0,0,0.1)';
    chart.update();
}

window.initChart = initChart;
window.updateChart = updateChart;
