var stockChart;

window.stockChartInterop = {
    renderChart: function (canvasId, labels, prices, title) {
        const ctx = document.getElementById(canvasId).getContext("2d");
        if (stockChart) stockChart.destroy();

        stockChart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: title,
                    data: prices,
                    borderWidth: 2,
                    fill: false,
                    borderColor: 'rgb(75, 192, 192)'
                }]
            },
            options: {
                responsive: true,
                interaction: { mode: 'index', intersect: false },
                scales: {
                    x: { title: { display: true, text: "Time" }},
                    y: { title: { display: true, text: "Price" }}
                }
            }
        });
    }
};
