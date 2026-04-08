var newreport84 = function () {
    var datatable = {
        object: null,
        options: {
            serverSide: true,
            filter: false,
            lengthChange: false,
            ajax: {
                url: `/admin/indicadores/datatable-r84`.proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.applicationTermId = $("#applicationTerms").val();
                }
            },
            dom: 'Bfrtip',
            buttons: [
                'csv', 'excel', 'pdf'
            ],
            pageLength: 20,
            orderable: [],
            columns: [
                {
                    title: "Escuela Profesional",
                    data: "career"
                },
                {
                    title: "Periodo",
                    data: "applicationTerm"
                },
                {
                    title: "Cantidad Ingresantes",
                    data: "accepted"
                },
                {
                    title: "Cantidad de Postulantes",
                    data: "total"
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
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
                url: `/admin/indicadores/chart-r84`,
                type: "GET",
                data: {
                    applicationTermId: $("#applicationTerms").val()
                }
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
                        text: 'Número de Ingresantes/Postulantes'
                    },
                    subtitle: {
                        text: ""
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y} Postulantes</b>'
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
            highchart.loadReport();
        }
    };

    var select2 = {
        applicationTerms: {
            load: function () {
                $.ajax({
                    url: `/periodoadmision/get`.proto().parseURL()
                }).done(function (result) {
                    $("#applicationTerms").select2({
                        data: result.items
                    });
                });
            },
            events: {
                onChange: function () {
                    $("#applicationTerms").on("change", function () {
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
            this.applicationTerms.init();
        }
    };

    return {
        init: function () {
            select2.init();
            datatable.init();
            highchart.init();
        }
    };
}();

$(function () {
    newreport84.init();
});