var charts = {};

function initChart(symbol) {
    const id = 'chart-' + symbol;
    const ctx = document.getElementById(id)?.getContext('2d');
    if (!ctx) return;

    destroyChart(symbol); // nếu đã có chart thì xóa trước
    const data = Array(30).fill(0);
    const labels = Array.from({ length: 30 }, (_, i) => i);

    charts[symbol] = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: symbol,
                data: data,
                borderColor: 'rgba(0,180,255,0.9)',
                borderWidth: 2,
                tension: 0.3,
                pointRadius: 0,
                fill: true,
                backgroundColor: 'rgba(0,180,255,0.05)'
            }]
        },
        options: { animation: false, scales: { x: { display: false }, y: { display: true } } }
    });
}

function updateChartData(symbol, newPrice) {
    const chart = charts[symbol];
    if (!chart) return;

    const data = chart.data.datasets[0].data;
    data.push(newPrice);
    if (data.length > 30) data.shift();

    chart.update('none');
}

function destroyChart(symbol) {
    if (charts[symbol]) {
        charts[symbol].destroy();
        delete charts[symbol];
    }
}

window.initChart = initChart;
window.updateChartData = updateChartData;
window.destroyChart = destroyChart;
