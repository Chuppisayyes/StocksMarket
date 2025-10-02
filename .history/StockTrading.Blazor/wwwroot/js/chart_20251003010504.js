var chart;
var ctx = document.getElementById('priceChart')?.getContext('2d');

function initChart() {
    if (!ctx) {
        ctx = document.getElementById('priceChart').getContext('2d');
    }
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
            plugins: {
                legend: { display: true }
            },
            scales: {
                x: { display: true, title: { display: true, text: 'Time' } },
                y: { display: true, title: { display: true, text: 'Price' } }
            }
        }
    });
}

function updateChart(labels, data, symbol) {
    if (!chart) initChart();

    chart.data.labels.push(...labels);
    chart.data.datasets[0].data.push(...data);

    // Giữ tối đa 20 điểm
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

// Khởi tạo chart ngay khi load
initChart();
