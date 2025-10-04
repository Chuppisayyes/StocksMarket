var charts = {};

function initChart(symbol) {
    const ctx = document.getElementById('chart-' + symbol)?.getContext('2d');
    if (!ctx) return;

    // Hủy chart cũ (nếu có)
    if (charts[symbol]) charts[symbol].destroy();

    // Dữ liệu giả ban đầu (đường ngang)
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
            scales: {
                x: { display: false },
                y: { display: true, beginAtZero: false }
            },
            plugins: { legend: { display: false } }
        }
    });
}

function updateChart(labels, data, symbol, isUp) {
    if (!charts[symbol]) {
        initChart(symbol);
    }
    const chart = charts[symbol];
    const colorUp = 'rgba(0,200,0,1)';
    const colorDown = 'rgba(255,0,0,1)';
    const bgUp = 'rgba(0,200,0,0.1)';
    const bgDown = 'rgba(255,0,0,0.1)';

    chart.data.labels = labels.length ? labels : chart.data.labels;
    chart.data.datasets[0].data = data.length ? data : chart.data.datasets[0].data;
    chart.data.datasets[0].borderColor = isUp ? colorUp : colorDown;
    chart.data.datasets[0].backgroundColor = isUp ? bgUp : bgDown;
    chart.update('none');
}

// Khởi tạo sẵn cho Blazor gọi
window.initChart = initChart;
window.updateChart = updateChart;
