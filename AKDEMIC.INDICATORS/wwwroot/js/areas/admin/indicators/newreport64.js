var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/indicadores/datatable-r64`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#terms").val();
                        data.dedicationId = $("#dedications").val();
                    },
                },
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ],
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Dedicación",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var result = "Sin Asignar*";
                            if (data.dedication != "" && data.dedication != null) {
                                result = `${data.dedication} - Reg ${data.regime == null ? "--" : data.regime}`;
                            }
                            return result;
                        }
                    },
                    {
                        title: "Periodo",
                        data: "term",
                        orderable: false
                    },
                    {
                        title: "Cantidad de Docentes",
                        data: "count",
                        orderable: false
                    },
                ],
            },
            init: function () {
                datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
            },
            reload: function () {
                if (datatable.reports.object == null) {
                    datatable.init();
                } else {
                    datatable.reports.object.ajax.reload();
                }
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
                url: `/admin/indicadores/chart-r64`,
                type: "GET",
                data: {
                    termId: $("#terms").val(),
                    dedicationId: $("#dedications").val()
                }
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
                        text: 'Número de Docentes por regimen de dedicación'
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
                            text: 'Número de Docentes'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Número',
                        data: result.data,
                        colorByPoint: true,
                        showInLegend: true
                    }],
                    exporting: {
                        showTable: true,
                        buttons: highchart.buttons
                    }
                })
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
        },
        init: function () {
            highchart.lang();
        }
    };
    var select2 = {
        init: function () {
            this.dedications.init();
            this.terms.init();
        },
        dedications: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/dedicaciones-profesor/get`.proto().parseURL()
                }).done(function (result) {
                    $("#dedications").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#dedications").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                });
            }
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/v2/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });

                    if (result.selected !== null) {
                        $("#terms").val(result.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#terms").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                })
            }
        }
    };
    return {
        init: function () {
            highchart.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})