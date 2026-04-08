var InitApp = function () {
    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                pageLength: 50,
                orderable: [],
                ajax: {
                    url: `${location.href}/datatable`,
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $(".select2-careers").val();
                    }
                },
                columns: [
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        init: function () {
            this.report.init();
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
                url: `${location.href}/chart`,
                type: "GET",
                data: {
                    termId: $(".select2-terms").val(),
                    careerId: $(".select2-careers").val(),
                    tutoringSessionType: $(".select2-tutoringSessionTypes").val()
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
                        type: 'bar'
                    },
                    title: {
                        text: 'Número de Tutorias Efectuadas por Escuela Profesional'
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
                            text: 'Número de tutorias efectuadas'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Cantidad',
                        data: result.data,
                        colorByPoint: true,
                        showInLegend: false
                    }],
                    exporting: {
                        showTable: false,
                        buttons: highchart.buttons
                    }
                })
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
        },
        init: function () {
            this.lang();
        }
    };
    var select2 = {
        init: function () {
            this.terms.init();
            this.careers.init();
            this.tutors.init();
            this.tutoringSessionTypes.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/v2/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items
                    });

                    if (result.selected !== null) {
                        $(".select2-terms").val(result.selected).trigger("change");
                    }
                })
            },
            events: function () {
                $(".select2-terms").change(function () {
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
                    url: `/carreras/v2/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result
                    });
                })
            },
            events: function () {
                $(".select2-careers").change(function () {
                    datatable.report.reload();
                    highchart.loadReport();
                });
            }
        },
        tutors: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/tutores/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-tutors").select2({
                        data: result
                    });
                })
            },
            events: function () {
                $(".select2-tutors").on("change", function () {
                    if ($(".select2-tutors").val() != 0) {
                        $.ajax({
                            url: `/cantidad-tutorias/tutor`,
                            type: `GET`,
                            data: {
                                teacherId: $(".select2-tutors").val()
                            }
                        }).done(function (result) {
                            $("#tutoringQuantity").html(result);
                        })
                    }
                });
            }
        },
        tutoringSessionTypes: {
            init: function () {
                $(".select2-tutoringSessionTypes").select2();
                this.events();
            },
            events: function () {
                $(".select2-tutoringSessionTypes").on("change", function () {
                    highchart.loadReport();
                });
            }
        }
    }
    return {
        init: function () {
            select2.init();
            datatable.init();
            highchart.init();
        }
    }
}();

$(function () {
    InitApp.init();
});

