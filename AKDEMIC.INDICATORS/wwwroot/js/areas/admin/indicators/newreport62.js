var newreport62 = function () {

    var datatable = {
        object: null,
        options: {
            serverSide: true,
            filter: false,
            lengthChange: false,
            ajax: {
                url: `/admin/indicadores/datatable-r62`.proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.termId = $("#terms").val();
                    data.countryId = $("#countries").val();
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
                    title: "Periodo",
                    data: "term",
                    orderable: false
                },
                {
                    title: "Docentes Nacionales",
                    data: "national",
                    orderable: false
                },
                {
                    title: "Docentes Extranjeros",
                    data: "foreign",
                    orderable: false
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
            $("#chart-report-container").html("");
            $("#chart-report-container").append(`<div id="chart-report" class="chart"></div>`);
            $.ajax({
                url: `/admin/indicadores/chart-r62`,
                type: "GET",
                data: { 
                    termId: $("#terms").val(),
                    countryId: $("#countries").val()
                }
            }).done(function (result) {
                var categoriesCount = result.categories.length;
                var heightChart = 350;
                if (categoriesCount > 15) {
                    heightChart = categoriesCount * 20;
                }
                Highcharts.chart('chart-report', {
                    chart: {
                        height: heightChart,
                        type: 'bar',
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
                        text: 'Porcentaje de Docentes Nacionales y Extranjeros'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Nacional e Internacional'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Porcentaje de docentes'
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
            this.terms.init();
            this.countries.init();
        },
        terms: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });
                    datatable.init();
                    highchart.loadReport();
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
        countries: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/get/extranjero-nacional`.proto().parseURL()
                }).done(function (result) {
                    $("#countries").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#countries").on("change", function () {
                    datatable.reload();
                    highchart.loadReport();
                });
            }
        }
    };

    return {
        init: function () {
            select2.init();
            highchart.init();
        }
    };
}();

$(function () {
    newreport62.init();
})