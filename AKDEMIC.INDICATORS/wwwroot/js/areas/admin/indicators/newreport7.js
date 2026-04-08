var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/indicadores/datatable-r7`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.year = $("#years").val();
                        data.careerId = $("#careers").val();
                        data.applicationTermId = $("#applicationTerms").val();
                        data.admissionTypeId = $("#admissionTypes").val();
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
                        title: "Escuela Profesional",
                        data: "career",
                        orderable: false
                    },
                    {
                        title: "Modalidad de Ingreso",
                        data: "admissionType",
                        orderable: false
                    },
                    {
                        title: "Periodo de Ingreso",
                        data: "applicationTerm",
                        orderable: false
                    },
                    {
                        title: "Vacantes",
                        data: "accepted",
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
                url: `/admin/indicadores/chart-r7`,
                type: "GET",
                data: {
                    year: $("#years").val(),
                    careerId: $("#careers").val(),
                    applicationTermId: $("#applicationTerms").val(),
                    admissionTypeId: $("#admissionTypes").val()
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
                        text: 'Número de Vacantes por Escuela Profesional'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Escuela Profesional'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de vacantes'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Cantidad',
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
            highchart.loadReport();
        }
    };
    var select2 = {
        init: function () {
            this.years.init();
            this.careers.init();
            this.applicationTerms.init();
            this.admissionTypes.init();
        },
        years: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos-admision/anios/get`.proto().parseURL()
                }).done(function (result) {
                    $("#years").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#years").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                })
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/admin/reportes/careers/select2/get`.proto().parseURL()
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#careers").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                })
            }
        },
        applicationTerms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodoadmision/get`.proto().parseURL()
                }).done(function (result) {
                    $("#applicationTerms").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#applicationTerms").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                })
            }
        },
        admissionTypes: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/modalidadingreso/get`.proto().parseURL()
                }).done(function (result) {
                    $("#admissionTypes").select2({
                        data: result.items
                    })
                })
            },
            events: function () {
                $("#admissionTypes").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                })
            }
        }

    };
    return {
        init: function () {
            select2.init();
            highchart.init();
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
})