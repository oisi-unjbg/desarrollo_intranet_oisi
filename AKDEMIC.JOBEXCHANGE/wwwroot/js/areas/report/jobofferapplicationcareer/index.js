var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/postulaciones-por-escuela/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careers = JSON.stringify($("#careers").val());
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Escuela profesional",
                        data: "name"
                    },
                    {
                        title: "Cantidad de postulacionesa ofertas",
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
                url: `/reporte/postulaciones-por-escuela/chart`,
                type: "GET",
                data: {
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
                        text: 'Número de postulantes a ofertas por escuela profesional'
                    },
                    subtitle: {
                        text: ""
                    },
                    xAxis: {
                        title: {
                            text: 'Escuela profesional'
                        },
                        categories: result.categoriesData
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de postulantes'
                        }
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y}</b>'
                    },

                    credits: highchart.credits,
                    series: [{
                        type: 'column',
                        name: 'Número de postulantes',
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

    var reportExcel = {
        init: function () {
            this.jobOffers.init();
        },
        jobOffers: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#ExcelReport").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/reporte/postulaciones-por-escuela/reporte-excel`.proto().parseURL(), {
                        httpMethod: 'GET',
                        data: {
                            careers: JSON.stringify($("#careers").val())
                        },
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        }
    };

    var select = {
        init: function () {
            this.careers.init();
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
            reportExcel.init();
        }
    }
}();

$(function () {
    InitApp.init();
})