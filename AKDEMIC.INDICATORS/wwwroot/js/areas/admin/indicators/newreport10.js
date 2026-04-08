var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/indicadores/datatable-r10`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#terms").val();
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
                        title: "Proceso de Admisión",
                        data: "applicationTerm",
                        orderable: false
                    },
                    {
                        title: "Puntaje",
                        data: "finalScore",
                        orderable: false
                    },
                    {
                        title: "Ingresantes",
                        data: "accepted",
                        orderable: false
                    }
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(datatable.reports.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        },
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
                url: `/admin/indicadores/chart-r10`,
                type: "GET",
                data: {
                    termId: $("#terms").val(),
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
            this.careers.init();
            this.applicationTerms.init();
            this.admissionTypes.init();
            this.terms.init();
        },
        careers: {
            init: function () {
                select2.careers.load();
                select2.careers.events();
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
                    } else if (result.selected == null && result.items.length > 0) {
                        let firstValue = $("#terms option:first").val();
                        $("#terms").val(firstValue).trigger("change");
                    } else {
                        highchart.init();
                        datatable.init();
                    }
                });
            },
            events: function () {
                $("#terms").on('change', function () {
                    let id = $(this).val();
                    datatable.reports.reload();
                    highchart.loadReport();
                    select2.applicationTerms.load(id);
                })
            }
        },
        applicationTerms: {
            init: function () {
                $("#applicationTerms").select2();
                this.events();
            },
            clear: function () {
                $("#applicationTerms").empty();
                $("#applicationTerms").html(`<option value="0" selected>Todos</option>`);
            },
            load: function (id) {
                this.clear();
                $.ajax({
                    url: `/periodoadmision/v2/get`.proto().parseURL(),
                    data: {
                        termId: id,
                    }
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
                select2.admissionTypes.load();
                select2.admissionTypes.events();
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
        }
    }
}();

$(function () {
    InitApp.init();
})