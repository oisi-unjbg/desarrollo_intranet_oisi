var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/indicadores/datatable-r38`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ],
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Reporte",
                        data: "dataReport",
                        orderable : false
                    },
                    {
                        title: "Porcentaje",
                        data: "percentValueData",
                        orderable: false
                    },
                    {
                        title: "Cantidad",
                        data: "valueData",
                        orderable: false
                    }
                ]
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
            $("#chart-report-container").html("");
            $("#chart-report-container").append(`<div id="chart-report" class="chart"></div>`);
            $.ajax({
                url: `/admin/indicadores/chart-r38`,
                type: "GET"
            }).done(function (result) {
                Highcharts.chart('chart-report', {
                    chart: {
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
                        text: 'Porcentaje de Desertores durante los dos primeros años academicos'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Tipo Reporte'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Porcentaje de Desertores'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Porcentaje',
                        data: result.data,
                        colorByPoint: true,
                        showInLegend: true
                    }],
                    exporting: {
                        showTable: true,
                        buttons: highchart.buttons
                    }
                });
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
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