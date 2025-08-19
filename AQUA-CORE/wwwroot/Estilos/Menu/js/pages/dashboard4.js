document.addEventListener('DOMContentLoaded', function () {
    const ctx = document.getElementById('graficaFechaEstado').getContext('2d');

    const graficaFechaEstado = new Chart(ctx, {
        type: 'line',
        data: {
            labels: [], // fechas
            datasets: [] // datos por estado
        },
        options: {
            responsive: true,
            interaction: {
                mode: 'index',
                intersect: false,
            },
            stacked: false,
            plugins: {
                title: {
                    display: true,
                    text: 'Correspondencias por Fecha y Estado'
                }
            },
            scales: {
                x: {
                    type: 'time',
                    time: {
                        unit: 'day',
                        tooltipFormat: 'dd/MM/yyyy',
                        displayFormats: {
                            day: 'dd/MM/yyyy'
                        }
                    },
                    title: {
                        display: true,
                        text: 'Fecha'
                    }
                },
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'Cantidad'
                    }
                }
            }
        }
    });

    // Función para obtener datos del servidor
    fetch('/DashBoardGC/DatosPorFechaYEstado')
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            return response.json();
        })
        .then(datos => {
            // Obtener fechas únicas ordenadas
            const fechasUnicas = [...new Set(datos.map(d => d.Fecha))].sort();

            // Obtener estados únicos
            const estadosUnicos = [...new Set(datos.map(d => d.Estado))];

            // Colores para líneas
            const colores = [
                'rgba(75, 192, 192, 0.7)',
                'rgba(255, 99, 132, 0.7)',
                'rgba(54, 162, 235, 0.7)',
                'rgba(255, 206, 86, 0.7)',
                'rgba(153, 102, 255, 0.7)',
                'rgba(255, 159, 64, 0.7)'
            ];

            // Crear datasets por estado
            const datasets = estadosUnicos.map((estado, index) => {
                const dataPorEstado = fechasUnicas.map(fecha => {
                    const item = datos.find(d => d.Fecha === fecha && d.Estado === estado);
                    return item ? item.Total : 0;
                });

                return {
                    label: estado,
                    data: dataPorEstado,
                    fill: false,
                    borderColor: colores[index % colores.length],
                    backgroundColor: colores[index % colores.length],
                    tension: 0.2
                };
            });

            graficaFechaEstado.data.labels = fechasUnicas;
            graficaFechaEstado.data.datasets = datasets;
            graficaFechaEstado.update();
        })
        .catch(error => {
            console.error('Error al cargar datos del gráfico:', error);
        });
});
