var charts = {};

function initChart(symbol) {
    const ctx = document.getElementById('chart-' + symbol)?.getContext('2d');
    if (!ctx) return;

    if (charts[symbol]) return; // tránh khởi tạo lại nhiều lần

    const baseData = Array(20).fill(0);
    const baseLabels = Array.from({ length: 20 }, (_, i) => i);

    charts[symbol] = new Chart(ctx, {
        type: 'line',
        data: {
            labels: baseLabels,
            datasets: [{
                label: symbol,
                data: baseData,
                borderColor: 'rgba(180,180,180,0.6)',
                backgroundColor: 'rgba(200,200,200,0.1)',
                borderWidth: 1.5,
                tension: 0.25,
                fill: true,
                pointRadius: 0
            }]
        },
        options: {
            responsive: true,
            animation: false,
            scales: { x: { display: false }, y: { display: true } },
            plugins: { legend: { display: false } }
        }
    });
}

function updateChart(labels, data, symbol, isUp) {
    if (!charts[symbol]) return;

    const chart = charts[symbol];
    chart.data.labels = labels;
    chart.data.datasets[0].data = data;
    chart.data.datasets[0].borderColor = isUp ? 'rgba(0,200,0,1)' : 'rgba(255,0,0,1)';
    chart.data.datasets[0].backgroundColor = isUp ? 'rgba(0,200,0,0.1)' : 'rgba(255,0,0,0.1)';
    chart.update('none');
}

window.initChart = initChart;
window.updateChart = updateChart;
