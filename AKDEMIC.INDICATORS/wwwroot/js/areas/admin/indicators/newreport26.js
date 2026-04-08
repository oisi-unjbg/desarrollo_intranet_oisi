var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/indicadores/datatable-r26`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.careerId = $("#careers").val();
                        data.termId = $("#graduationTerms").val();
                        data.sex = $("#sex").val();
                        data.originSchool = $("#originSchools").val();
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
                        data: "career",
                        orderable: false
                    },
                    {
                        title: "Sexo",
                        data: "sex",
                        orderable: false
                    },
                    {
                        title: "Colegio",
                        data: "originSchool",
                        orderable: false
                    },
                    {
                        title: "Periodo de Academico",
                        data: "term",
                        orderable: false
                    },
                    {
                        title: "Cantidad Matriculados",
                        data: "accepted",
                        orderable: false
                    }
                ]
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
                url: `/admin/indicadores/chart-r26`,
                type: "GET",
                data: {
                    careerId: $("#careers").val(),
                    termId: $("#graduationTerms").val(),
                    sex: $("#sex").val(),
                    originSchool : $("#originSchools").val()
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
                        text: 'Número de matriculados por Escuela Profesional'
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
                            text: 'Número de matriculados'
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
        }
    };

    var select2 = {
        init: function () {
            this.careers.init();
            this.graduationTerms.init();
            this.sex.init();
            this.originSchools.init();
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
        graduationTerms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/v2/get`.proto().parseURL()
                }).done(function (result) {
                    $("#graduationTerms").select2({
                        data: result.items
                    });

                    if (result.selected !== null) {
                        $("#graduationTerms").val(result.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#graduationTerms").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                })
            }
        },
        sex: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/sexousuarios/get`.proto().parseURL()
                }).done(function (result) {
                    $("#sex").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#sex").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                })
            }
        },
        originSchools: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/estudiantes-colegios/get`.proto().parseURL()
                }).done(function (result) {
                    $("#originSchools").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#originSchools").on('change', function () {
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
        }
    }
}();

$(function () {
    InitApp.init();
})