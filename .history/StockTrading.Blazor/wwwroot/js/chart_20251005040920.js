window.charts = {}; // Store multiple charts (each symbol)

window.initChart = function (symbol) {
    const ctx = document.getElementById(`chart_${symbol}`);
    if (!ctx) return;

    // Destroy old chart if it exists
    if (window.charts[symbol]) {
        window.charts[symbol].destroy();
        console.log(`♻️ Reinitialized chart for ${symbol}`);
    }

    const chart = new Chart(ctx, {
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
                fill: true,
                pointRadius: 0,
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            animation: false,
            scales: {
                x: {
                    display: false
                },
                y: {
                    ticks: {
                        color: '#333',
                        font: { size: 10 }
                    }
                }
            }
        }
    });

    window.charts[symbol] = chart;
    console.log(`✅ Chart initialized for ${symbol}`);
};

// Called from Index.razor to initialize all symbols
window.initAllCharts = function (symbols) {
    if (!Array.isArray(symbols)) {
        console.warn("⚠️ initAllCharts expects an array");
        return;
    }

    symbols.forEach(symbol => {
        const canvas = document.getElementById(`chart_${symbol}`);
        if (canvas) window.initChart(symbol);
    });

    console.log(`✅ Initialized ${symbols.length} charts.`);
};

// Update realtime price for one chart
window.updateChart = function (symbol, price) {
    const chart = window.charts[symbol];
    if (!chart) {
        console.warn(`⚠️ Chart not initialized for ${symbol}`);
        return;
    }

    const now = new Date().toLocaleTimeString();
    const data = chart.data.datasets[0].data;
    const labels = chart.data.labels;

    labels.push(now);
    data.push(price);

    // Keep only 30 points
    if (data.length > 30) {
        data.shift();
        labels.shift();
    }

    chart.update('none');
};


// =======================================================
// === SINGLE CHART for SEARCHING PAGE
// =======================================================
window.searchChart = null;

window.initSearchChart = function (canvasId, symbol) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.warn(`⚠️ Canvas not found: ${canvasId}`);
        return;
    }

    // Destroy previous chart to avoid memory leak
    if (window.searchChart) {
        window.searchChart.destroy();
        console.log(`♻️ Recreated search chart for ${symbol}`);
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
                fill: true,
                pointRadius: 0,
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            animation: false,
            scales: {
                x: { display: false },
                y: {
                    ticks: { color: '#333', font: { size: 10 } }
                }
            }
        }
    });

    console.log(`✅ Search chart initialized for ${symbol}`);
};

window.updateSearchChart = function (canvasId, price) {
    const chart = window.searchChart;
    if (!chart) {
        console.warn("⚠️ No active search chart");
        return;
    }

    const now = new Date().toLocaleTimeString();
    const data = chart.data.datasets[0].data;
    const labels = chart.data.labels;

    labels.push(now);
    data.push(price);

    if (data.length > 50) { // Keep 50 latest ticks
        data.shift();
        labels.shift();
    }

    chart.update('none');
};