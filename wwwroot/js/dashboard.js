function renderDashboardCharts(data) {
    //Users Created Per Day (bar)
    var perDayCanvas = document.getElementById("perDayChart");
    if (perDayCanvas) {
        new Chart(perDayCanvas, {
            type: "bar",
            data: {
                labels: data.perDayLabels,
                datasets: [{
                    label: "Users Created",
                    data: data.perDayCounts,
                    backgroundColor: "rgba(37, 99, 235, 0.25)",
                    borderColor: "rgba(37, 99, 235, 1)",
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    y: { beginAtZero: true, ticks: { precision: 0 } }
                },
                plugins: {
                    legend: { display: true }
                }
            }
        });
    }

    // Avatar Distribution (pie)
    var avatarCanvas = document.getElementById("avatarChart");
    if (avatarCanvas) {
        new Chart(avatarCanvas, {
            type: "pie",
            data: {
                labels: ["With Avatar", "Without Avatar"],
                datasets: [{
                    data: data.avatarCounts,
                    backgroundColor: ["rgba(34,197,94,0.7)", "rgba(239,68,68,0.7)"]
                }]
            },
            options: { responsive: true, maintainAspectRatio: false }
        });
    }

    //Signup Hourly Distribution (line)
    var hourCanvas = document.getElementById("hourChart");
    if (hourCanvas) {
        var hours = [];
        for (var i = 0; i < 24; i++) hours.push(i.toString().padStart(2, "0"));
        new Chart(hourCanvas, {
            type: "line",
            data: {
                labels: hours,
                datasets: [{
                    label: "Signups per Hour (UTC)",
                    data: data.hourCounts,
                    borderColor: "rgba(99,102,241,1)",
                    backgroundColor: "rgba(99,102,241,0.25)",
                    fill: false,
                    tension: 0.3
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    y: { beginAtZero: true, ticks: { precision: 0 } }
                }
            }
        });
    }
}
































