var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/porcentaje-egresados-laborando-por-escuela/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Escuela profesional",
                        data: "careerName"
                    },
                    {
                        title: "Cantidad egresados laborando",
                        data: "workingQuantity"
                    }
                ],
            },
            init: function () {
                datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
            },
            reload: function () {
                datatable.reports.object.ajax.reload();
            }
        },
        init: function () {
            datatable.reports.init();
        }
    };
    var highchart = {
        lang: function () {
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
                }
            })
        },
        credits: {
            text: 'Fuente: AKDEMIC',
            href: ''
        },
        buttons: {
            contextButton: {
                menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
            }
        },
        loadReport: function () {
            $.ajax({
                url: `/reporte/porcentaje-egresados-laborando-por-escuela/chart`,
                type: "GET"
            }).done(function (result) {
                Highcharts.chart('chart-report', {
                    chart: {
                        plotBackgroundColor: null,
                        plotBorderWidth: null,
                        plotShadow: false,
                        type: 'pie',
                        events: {
                            exportData: function () {
                                var total = $("body").find(".highcharts-data-table");
                                var current = $(".m-portlet").find(".highcharts-data-table");
                                var currentLength = current.length;
                                for (currentLength; currentLength < total.length; currentLength++) {
                                    $(total[currentLength]).remove();
                                }
                            }
                        }
                    },
                    title: {
                        text: 'Porcentaje de Egresados laborado'
                    },
                    subtitle: {
                        text: ""
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y} Alumnos</b>'
                    },
                    plotOptions: {
                        pie: {
                            allowPointSelect: true,
                            cursor: 'pointer',
                            dataLabels: {
                                enabled: true,
                                format: '<b>{point.name}</b>: {point.percentage:.1f} %'
                            },
                            showInLegend: true
                        }
                    },
                    credits: highchart.credits,
                    series: [{
                        type: 'pie',
                        name: 'Cantidad',
                        data: result.data,
                        colorByPoint: true
                    }],
                    exporting: {
                        showTable: false,
                        buttons: highchart.buttons
                    }
                });
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            });
        },
        init: function () {
            highchart.lang();
            highchart.loadReport();
        }
    };
    return {
        init: function () {
            highchart.init();
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
})