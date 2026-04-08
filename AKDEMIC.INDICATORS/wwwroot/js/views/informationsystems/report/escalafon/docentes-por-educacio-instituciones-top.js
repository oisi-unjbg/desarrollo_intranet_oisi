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
                    academicDepartmentId: $(".select2-academicDepartments").val()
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
                        type: 'column'
                    },
                    title: {
                        text: 'Porcentaje de Docentes con Educación en Instituciones Top'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Departamento Académico'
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
                        showInLegend: false
                    }]
                })
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
        },
        init: function () {
            this.lang();
            this.loadReport();
        }
    };
    var select2 = {
        init: function () {
            this.academicDepartments.init();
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
                $(".select2-academicDepartments").on('change', function () {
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
});

