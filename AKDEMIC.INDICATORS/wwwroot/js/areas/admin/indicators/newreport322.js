var newreport83 = function () {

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
                url: `/admin/indicadores/chart-r322`,
                type: "GET",
                data: {
                    year: $("#year").val()
                }
            }).done(function (result) {

                if (result.data.length <= 0) {
                    $("#chart-report-container").addClass("d-none");
                } else {
                    $("#chart-report-container").removeClass("d-none");
                }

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
                        text: 'Investigaciones Publicadas/Total'
                    },
                    subtitle: {
                        text: ""
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y} investigaciones.</b>'
                    },
                    plotOptions: {
                        pie: {
                            allowPointSelect: true,
                            cursor: 'pointer',
                            dataLabels: {
                                enabled: true,
                                format: '<b>{point.name}</b>: {point.percentage:.1f} %'
                            }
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
            //highchart.loadReport();
        }
    };

    var select2 = {
        terms: {
            load: function () {
                $.ajax({
                    url: `/periodos-pasados/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });
                });
            },
            events: {
                onChange: function () {
                    $("#terms").on("change", function () {
                        datatable.reload();
                        highchart.loadReport();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            this.terms.init();
        }
    };

    return {
        init: function () {

            $("#year").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });

            $("#year").on("change", function () {
                highchart.loadReport();
            });

            highchart.init();
        }
    };
}();

$(function () {
    newreport83.init();
});