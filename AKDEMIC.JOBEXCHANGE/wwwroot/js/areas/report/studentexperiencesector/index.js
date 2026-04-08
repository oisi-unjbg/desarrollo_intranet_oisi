var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/alumnos-laborando-en-sector-privado-publico/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Tipo de Sector",
                        data: "name"
                    },
                    {
                        title: "Cantidad de alumnos laborando",
                        data: "count"
                    },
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
                url: `/reporte/alumnos-laborando-en-sector-privado-publico/chart`,
                type: "GET"
            }).done(function (result) {
                Highcharts.chart('chart-report', {
                    chart: {
                        type: 'column',
                        events: {
                            render: function () {
                                this.reflow();
                            },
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
                        text: 'Número de alumnos laborando por sector privado o público'
                    },
                    subtitle: {
                        text: ""
                    },
                    xAxis: {
                        title: {
                            text: 'Sector'
                        },
                        categories: result.categoriesData
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de alumnos laborando'
                        }
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y}</b>'
                    },

                    credits: highchart.credits,
                    series: [{
                        type: 'column',
                        name: 'Número de alumnos laborando',
                        colorByPoint: true,
                        data: result.seriesData,
                        showInLegend: true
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