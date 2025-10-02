var chart;
var ctx;

function initChart() {
    ctx = document.getElementById('priceChart')?.getContext('2d');
    if (!ctx) return;

    if (chart) chart.destroy();

    chart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: [],
            datasets: [{
                label: 'Price',
                borderColor: 'blue',
                data: [],
                fill: false,
                tension: 0.1
            }]
        },
        options: {
            responsive: true,
            animation: false,
            plugins: {
                legend: { display: true }
            },
            scales: {
                x: { title: { display: true, text: 'Time' } },
                y: { title: { display: true, text: 'Price' } }
            }
        }
    });
}

function updateChart(labels, data, symbol) {
    if (!chart) initChart();
    if (!chart) return; // nếu vẫn chưa có canvas thì bỏ qua

    chart.data.labels.push(...labels);
    chart.data.datasets[0].data.push(...data);

    if (chart.data.labels.length > 20) {
        chart.data.labels.shift();
        chart.data.datasets[0].data.shift();
    }

    chart.data.datasets[0].label = "Price " + symbol;
    chart.update();
}

function resetChart() {
    initChart();
}

window.updateChart = updateChart;
window.resetChart = resetChart;
