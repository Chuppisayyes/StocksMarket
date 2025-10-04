var charts = {};

function initChart(symbol) {
    const id = "chart-" + symbol.replace(":", "-");
    const ctx = document.getElementById(id)?.getContext("2d");
    if (!ctx) return;

    destroyChart(symbol);

    const baseData = Array(20).fill(0);
    const labels = Array.from({ length: 20 }, (_, i) => i + 1);

    charts[symbol] = new Chart(ctx, {
        type: "line",
        data: {
            labels: labels,
            datasets: [{
                label: symbol,
                data: baseData,
                borderColor: "rgba(0,106,113,1)",
                backgroundColor: "rgba(72,166,167,0.15)",
                borderWidth: 2,
                tension: 0.4,
                pointRadius: 0,
                fill: true
            }]
        },
        options: {
            animation: false,
            responsive: true,
            plugins: { legend: { display: false } },
            scales: { x: { display: false }, y: { display: true } }
        }
    });
}

function updateChartData(symbol, newPrice) {
    const chart = charts[symbol];
    if (!chart) return;
    const data = chart.data.datasets[0].data;
    data.push(newPrice);
    if (data.length > 20) data.shift();
    chart.update("none");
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
