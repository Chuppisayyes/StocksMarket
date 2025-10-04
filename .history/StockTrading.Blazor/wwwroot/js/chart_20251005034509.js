function normalizeSymbol(symbol) {
    return symbol.replace(/[^a-zA-Z0-9_-]/g, "_");
}

var charts = {};

function initChart(symbol) {
    const safeId = "chart-" + normalizeSymbol(symbol);
    const ctx = document.getElementById(safeId)?.getContext("2d");
    if (!ctx) return;

    destroyChart(symbol);

    charts[symbol] = new Chart(ctx, {
        type: "line",
        data: {
            labels: Array(20).fill(""),
            datasets: [{
                data: Array(20).fill(0),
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
            scales: {
                x: { display: false },
                y: { display: true, ticks: { color: "#006A71" } }
            }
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
