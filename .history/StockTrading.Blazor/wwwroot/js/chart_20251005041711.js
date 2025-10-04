// === GLOBAL CHART STORE ===
window.charts = {};
window.searchChart = null;

// === INDEX PAGE CHARTS ===
window.initChart = function (symbol) {
    const ctx = document.getElementById(`chart_${symbol}`);
    if (!ctx) return;

    if (window.charts[symbol]) {
        window.charts[symbol].destroy();
    }

    window.charts[symbol] = new Chart(ctx, {
        type: 'line',
        data: {
            labels: [],
            datasets: [{
                label: symbol,
                data: [],
                borderColor: '#006A71',
                backgroundColor: 'rgba(72,166,167,0.15)',
                borderWidth: 2,
                tension: 0.3,
                pointRadius: 0,
                fill: true
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            animation: false,
            plugins: { legend: { display: false } },
            scales: {
                x: { display: false },
                y: { display: false }
            }
        }
    });
    console.log(`✅ Chart initialized for ${symbol}`);
};

window.updateChart = function (symbol, price) {
    const chart = window.charts[symbol];
    if (!chart) return;

    const now = new Date().toLocaleTimeString();
    chart.data.labels.push(now);
    chart.data.datasets[0].data.push(price);

    if (chart.data.datasets[0].data.length > 20) {
        chart.data.labels.shift();
        chart.data.datasets[0].data.shift();
    }

    chart.update('none');
};

window.initAllCharts = function (symbols) {
    if (!Array.isArray(symbols)) return;
    symbols.forEach(symbol => {
        const canvas = document.getElementById(`chart_${symbol}`);
        if (canvas) window.initChart(symbol);
    });
    console.log(`✅ Initialized ${symbols.length} charts.`);
};

// === SEARCH PAGE CHART ===
window.initSearchChart = function (canvasId, symbol) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    if (window.searchChart) {
        window.searchChart.destroy();
    }

    window.searchChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: [],
            datasets: [{
                label: symbol,
                data: [],
                borderColor: '#48A6A7',
                backgroundColor: 'rgba(72,166,167,0.15)',
                borderWidth: 2,
                tension: 0.3,
                fill: true
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            animation: false,
            plugins: { legend: { display: false } },
            scales: {
                x: { display: false },
                y: { display: false }
            }
        }
    });
    console.log(`✅ Search chart initialized for ${symbol}`);
};

window.updateSearchChart = function (canvasId, price) {
    if (!window.searchChart) {
        console.warn('⚠️ Search chart not ready.');
        return;
    }

    const chart = window.searchChart;
    const now = new Date().toLocaleTimeString();
    chart.data.labels.push(now);
    chart.data.datasets[0].data.push(price);

    if (chart.data.datasets[0].data.length > 25) {
        chart.data.labels.shift();
        chart.data.datasets[0].data.shift();
    }

    chart.update('none');
};
