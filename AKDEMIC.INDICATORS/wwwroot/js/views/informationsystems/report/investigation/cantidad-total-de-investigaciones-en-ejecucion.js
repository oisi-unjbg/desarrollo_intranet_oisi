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
                url: `${location.href}/chart-data`,
                type: "GET",
                data: {
                    investigationType: $(".select2-investigationType").val(),
                    academicProgramId: $(".select2-academicPrograms").val()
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
                    text: 'Cantidad Total de Investigaciones en Ejecucion'
                },
                xAxis: {
                    type: 'category',
                    labels: {
                        rotation: -45,
                        style: {
                            fontSize: '13px',
                            fontFamily: 'Verdana, sans-serif'
                        }
                    },
                    title: {
                        text: 'Facultades'
                    }
                },
                yAxis: {
                    title: {
                        text: 'Cantidad de Investigaciones'
                    }
                },
                legend: {
                    enabled: false
                },
                plotOptions: {
                    series: {
                        borderWidth: 0,
                        dataLabels: {
                            enabled: true,
                            format: '{point.y:.1f}%'
                        }
                    }
                },

                tooltip: {
                    headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                    pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.2f}%</b> del total<br/>'
                },

                series: [
                    {
                        name: "Facultades",
                        data: data,
                        showInLegend: true
                    }
                ],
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
            this.investigationType.init();
            this.academicPrograms.init();
        },
        investigationType: {
            init: function () {
                $(".select2-investigationType").select2();
                this.events();
            },
            events: function () {
                $(".select2-investigationType").on('change', function () {
                    highChart.refresh();
                });
            }
        },
        academicPrograms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/programas-academico/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-academicPrograms").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $(".select2-academicPrograms").on('change', function () {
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