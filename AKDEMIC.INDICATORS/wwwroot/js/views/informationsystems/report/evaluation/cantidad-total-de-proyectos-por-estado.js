var ReportApp = function () {

    var highChart = {
        chartObject: null,
        defaults: function () {
            Highcharts.setOptions({
                lang: {
                    contextButtonTitle: "Opciones",
                    viewFullscreen: "Ver en pantalla completa",
                    printChart: "Imprimir",
                    downloadPNG: "Descargar PNG",
                    downloadJPEG: "Descargar JPEG",
                    downloadPDF: "Descargar PDF",
                    downloadSVG: "Descargar SVG",
                    downloadCSV: "Descargar CSV",
                    downloadXLS: "Descargar XLS",
                    openInCloud: "Abrir editor online"
                },
                credits: {
                    text: 'Fuente: AKDEMIC',
                    href: ''
                }
            });
        },
        destroy: function () {
            if (highChart.chartObject !== null) {
                highChart.chartObject.destroy();
            }
        },
        refresh: function () {
            $.ajax({
                url: `${location.href}/chart`,
                type: `GET`,
                data: {
                    year : $(".select2-years").val()
                }
            })
                .done(function (data) {
                    highChart.destroy();
                    highChart.init(data);
                });
        },
        init: function (data) {
            // Create the chart
            highChart.chartObject = Highcharts.chart('highchard-container', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: 'Cantidad Total de Proyectos de Proyección Social y Extensión Universitaria'
                },
                xAxis: {
                    categories: [
                        "Aprobado",
                        "No Aprobado",
                        "En Progreso",
                        "Finalizado"
                    ],
                    crosshair: true
                },
                yAxis: {
                    title: {
                        text: 'Cantidad de Proyectos'
                    }
                },
                plotOptions: {
                    column: {
                        pointPadding: 0.2,
                        borderWidth: 0
                    }
                },

                tooltip: {
                    headerFormat: '<span style="font-size:10px">{point.key}</span><table>',
                    pointFormat: '<tr><td style="color:{series.color};padding:0">{series.name}: </td>' +
                        '<td style="padding:0"><b>{point.y:.1f} mm</b></td></tr>',
                    footerFormat: '</table>',
                    shared: true,
                    useHTML: true
                },

                series: data,
                exporting: {
                    buttons: {
                        contextButton: {
                            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                        }
                    }
                }
            });
        },
        run: function () {
            this.defaults();
            this.refresh();
        }
    };

    var select2 = {
        init: function () {
            this.years.init();
        },
        years: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/years/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-years").select2({
                        data: result
                    });
                })
            },
            events: function () {
                $(".select2-years").change(function () {
                    highChart.refresh();
                });
            }
        }
    };

    return {
        run: function () {
            select2.init();
            highChart.run();
        }
    };
}();

$(function () {
    ReportApp.run();
});