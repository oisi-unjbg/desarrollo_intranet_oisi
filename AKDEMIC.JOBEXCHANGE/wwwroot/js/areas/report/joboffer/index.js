var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/oferta-por-empresa/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.jobOfferStatus = $("#jobOfferStatus").val();
                        data.careers = JSON.stringify($("#careers").val());
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Empresa",
                        data: "company"
                    },
                    {
                        title: "Cantidad de ofertas",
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
                url: `/reporte/oferta-por-empresa/chart`,
                type: "GET",
                data: {
                    jobOfferStatus: $("#jobOfferStatus").val(),
                    careers: JSON.stringify($("#careers").val())
                }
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
                        text: 'Número de ofertas por empresa'
                    },
                    subtitle: {
                        text: ""
                    },
                    xAxis: {
                        title: {
                            text: 'Empresas'
                        },
                        categories: result.categoriesData
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de ofertas'
                        }
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y}</b>'
                    },

                    credits: highchart.credits,
                    series: [{
                        type: 'column',
                        name: 'Número de ofertas',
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
    var select = {
        init: function () {
            this.jobOfferStatus.init();
            this.careers.init();
        },
        jobOfferStatus: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#jobOfferStatus").select2();
            },
            events: function () {
                $("#jobOfferStatus").on("change", function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                });
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $("#careers").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                });
            }

        }
    }
    return {
        init: function () {
            highchart.init();
            datatable.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})