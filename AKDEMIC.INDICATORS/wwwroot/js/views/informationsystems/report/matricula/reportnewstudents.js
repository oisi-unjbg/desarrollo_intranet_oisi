var InitApp = function () {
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
                    admissionTypeId: $(".select2-admissionTypes").val(),
                    academicProgramId : $(".select2-academicPrograms").val()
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
                        text: 'Número de Ingresantes por Escuela Profesional'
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
                            text: 'Número de ingresantes'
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
            this.admissionTypes.init();
            this.academicPrograms.init();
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
                $(".select2-terms").on('change', function () {
                    highchart.loadReport();
                });
            }
        },
        academicPrograms: {
            init : function(){
                $(".select2-academicPrograms").select2();
                $(".select2-academicPrograms").prop("disabled", true);
                this.events();
            },
            load: function () {
                $(".select2-academicPrograms").prop("disabled", false);
                $(".select2-academicPrograms").empty();
                $(".select2-academicPrograms").html(`<option value="0" disabled selected>Seleccione un Programa Académico</option>`);
                $.ajax({
                    url: `/programas-academico/get`,
                    type: `GET`,
                    data: {
                        careerId: $(".select2-careers").val()
                    }
                }).done(function (result) {
                    $(".select2-academicPrograms").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $(".select2-academicPrograms").on('change', function () {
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
                $(".select2-careers").on('change', function () {
                    //Todos
                    if ($(".select2-careers").val() == 0) {
                        $(".select2-academicPrograms").empty();
                        $(".select2-academicPrograms").html(`<option value="0" disabled selected>Seleccione un Programa Académico</option>`);
                        $(".select2-academicPrograms").prop("disabled", true);
                    } else {
                        select2.academicPrograms.load();
                    }
                    highchart.loadReport();
                });
            }
        },
        admissionTypes: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/modalidadingreso/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-admissionTypes").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $(".select2-admissionTypes").on('change', function () {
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
    }
}();

$(function () {
    InitApp.init();
})