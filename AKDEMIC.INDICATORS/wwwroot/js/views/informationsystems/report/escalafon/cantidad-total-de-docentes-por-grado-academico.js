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
                url: `${location.href}/chart-data`,
                type: "GET",
                data: {
                    academicDepartmentId: $(".select2-academicDepartments").val(),
                    termId: $(".select2-terms").val()
                }
            }).done(function (result) {
                var categoriesCount = result.categories.length;
                var heightChart = 450;
                if (categoriesCount > 15) {
                    heightChart = categoriesCount * 20;
                }
                Highcharts.chart('chart-report', {
                    chart: {
                        height: heightChart,
                        type: 'column'
                    },
                    title: {
                        text: 'Número de Docentes por Grado Académico'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Grados Académicos'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de docentes'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Cantidad',
                        data: result.data,
                        colorByPoint: true,
                        showInLegend: false
                    }]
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
            this.academicDepartments.init();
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
        academicDepartments: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/departamentos-academicos/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-academicDepartments").select2({
                        data: result
                    });
                })
            },
            events: function () {
                $(".select2-academicDepartments").change(function () {
                    highchart.loadReport();
                });
            }
        }
    }
    return {
        init: function () {
            select2.init();
            highchart.init();
        }
    }
}();

$(function () {
    InitApp.init();
});

