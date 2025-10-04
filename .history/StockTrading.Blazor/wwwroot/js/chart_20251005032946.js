var charts = {};

function initChart(symbol) {
    const id = "chart-" + symbol;
    const ctx = document.getElementById(id)?.getContext("2d");
    if (!ctx) {
        console.warn("⚠️ Chart context not found for", symbol);
        return;
    }

    destroyChart(symbol); // Xóa biểu đồ cũ nếu có

    const baseData = Array(30).fill(0);
    const labels = Array.from({ length: 30 }, (_, i) => i + 1);

    charts[symbol] = new Chart(ctx, {
        type: "line",
        data: {
            labels: labels,
            datasets: [{
                label: symbol,
                data: baseData,
                borderColor: "rgba(72,166,167,1)",
                backgroundColor: "rgba(72,166,167,0.15)",
                borderWidth: 2,
                tension: 0.4,
                fill: true,
                pointRadius: 0,
            }]
        },
        options: {
            animation: false,
            responsive: true,
            scales: {
                x: { display: false },
                y: {
                    display: true,
                    ticks: { color: "#555" },
                    grid: { color: "rgba(200,200,200,0.2)" }
                }
            },
            plugins: {
                legend: { display: false },
                tooltip: {
                    mode: 'index',
                    intersect: false,
                    backgroundColor: 'rgba(0,0,0,0.7)',
                    titleColor: '#fff',
                    bodyColor: '#fff'
                }
            }
        }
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
        console.log("🧹 Destroyed chart:", symbol);
    }
}

window.initChart = initChart;
window.updateChartData = updateChartData;
window.destroyChart = destroyChart;
