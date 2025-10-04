window.initAllCharts = (symbols) => {
    window.stockCharts = {};
    symbols.forEach(symbol => {
        const canvas = document.getElementById(`chart_${symbol}`);
        if (canvas) {
            const ctx = canvas.getContext("2d");
            window.stockCharts[symbol] = new Chart(ctx, {
                type: 'line',
                data: { labels: [], datasets: [{ data: [], borderColor: '#48A6A7', borderWidth: 2, tension: 0.3, fill: false }] },
                options: { responsive: true, plugins: { legend: { display: false } }, animation: false }
            });
        }
    });
};

window.initChart = (id) => {
    const ctx = document.getElementById(id).getContext("2d");
    window.singleChart = new Chart(ctx, {
        type: 'line',
        data: { labels: [], datasets: [{ data: [], borderColor: '#006A71', borderWidth: 2, tension: 0.3, fill: false }] },
        options: { responsive: true, plugins: { legend: { display: false } }, animation: false }
    });
};

window.updateChart = (symbol, price) => {
    const chart = window.stockCharts?.[symbol];
    if (chart) {
        const now = new Date().toLocaleTimeString();
        chart.data.labels.push(now);
        chart.data.datasets[0].data.push(price);
        if (chart.data.labels.length > 15) {
            chart.data.labels.shift();
            chart.data.datasets[0].data.shift();
        }
        chart.update();
    } else if (symbol === "searchChart" && window.singleChart) {
        const now = new Date().toLocaleTimeString();
        window.singleChart.data.labels.push(now);
        window.singleChart.data.datasets[0].data.push(price);
        if (window.singleChart.data.labels.length > 15) {
            window.singleChart.data.labels.shift();
            window.singleChart.data.datasets[0].data.shift();
        }
        window.singleChart.update();
    }
};
    