var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/cantidad-egresados-por-rango-de-fechas/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.startYear = $("#startYear").val();
                        data.endYear = $("#endYear").val();
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Alumnos",
                        data: "dataReport"
                    },
                    {
                        title: "Cantidad",
                        data: "valueData"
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
                url: `/reporte/cantidad-egresados-por-rango-de-fechas/chart`,
                type: "GET",
                data: {
                    startYear: $("#startYear").val(),
                    endYear: $("#endYear").val()
                }
            }).done(function (result) {
                Highcharts.chart('chart-report', {
                    chart: {
                        plotBackgroundColor: null,
                        plotBorderWidth: 0,
                        plotShadow: false,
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
                        text: result.title,
                        align: 'center',
                        verticalAlign: 'middle',
                        y: 80
                    },
                    subtitle: {
                        text: ""
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y} Alumnos</b>'
                    },
                    plotOptions: {
                        pie: {
                            dataLabels: {
                                enabled: false,
                                distance: -50,
                                style: {
                                    fontWeight: 'bold',
                                    color: 'white'
                                }
                            },
                            startAngle: -90,
                            endAngle: 90,
                            center: ['50%', '75%'],
                            size: '110%',
                            showInLegend: true
                        }
                    },
                    credits: highchart.credits,
                    series: [{
                        type: 'pie',
                        name: 'Cantidad',
                        innerSize: '50%',
                        data: result.data,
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
    var datepickers = {
        init: function () {
            this.load();
            this.events();
        },
        load: function () {
            $("#startYear").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });

            $("#endYear").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
        },
        events: function () {
            $("#startYear").on("change", function () {
                datatable.reports.reload();
                highchart.loadReport();
            });

            $("#endYear").on("change", function () {
                datatable.reports.reload();
                highchart.loadReport();
            });
        }
    }
    return {
        init: function () {
            highchart.init();
            datatable.init();
            datepickers.init();
        }
    }
}();

$(function () {
    InitApp.init();
})