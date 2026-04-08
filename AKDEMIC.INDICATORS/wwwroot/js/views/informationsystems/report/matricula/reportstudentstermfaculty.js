var surveyReport = function () {
    var select2 = {
        term: {
            getValue: function () {
                return $("#TermId").val();
            },
            events: {
                getData: function () {
                    $("#TermId").select2({
                        placeholder: "Seleccione un periodo académico",
                    }).val('').trigger("change");
                },
                onSelect: function () {
                    $('#TermId').on('select2:select', function (e) {
                    });
                },
                onUnSelect: function () {
                    $('#TermId').on('select2:unselect', function (e) {
                    });
                },
                init: function () {
                    this.getData();
                    this.onSelect();
                    this.onUnSelect();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.term.init();
        }
    };

    var events = {
        init: function () {
            $("#apply").on("click", function () {
                var TermId = select2.term.getValue();

                if (TermId === null || TermId === undefined || TermId === "") {
                    toastr.error("Seleccionar periodo académico.", _app.constants.toastr.title.error);
                    return;
                }
                highChart.refresh();
            });
        }
    };
    var highChart = {
        chartObject: null,
        defaults: function () {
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
                },
                credits: {
                    text: 'Fuente: AKDEMIC',
                    href: ''
                }
            });
        },
        destroy: function () {
            if (highChart.chartObject !== null) {
                highChart.chartObject.destroy();
            }
        },
        refresh: function () {
            var termId = $('#TermId').val();            
            $.ajax({
                url: `${location.href}/get/${termId}`
            })
                .done(function (data) {
                    highChart.destroy();
                    highChart.init(data);
                });
        },
        init: function (data) {
            // Create the chart
            highChart.chartObject = Highcharts.chart('highchard-container', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: 'Cantidad Total de Alumnos Matriculados por Escuela Profesional'//cantidad-total-de-alumnos-matriculados-por-facultades-por-periodo-academico
                },
                xAxis: {
                    type: 'category',
                    labels: {
                        rotation: -45,
                        style: {
                            fontSize: '11px',
                            fontFamily: 'Verdana, sans-serif'
                        }
                    },
                    title: {
                        text: 'Escuelas Profesionales'
                    }
                },
                yAxis: {
                    title: {
                        text: 'Cantidad de Alumnos'
                    }
                },
                legend: {
                    enabled: false
                },
                plotOptions: {
                    series: {
                        borderWidth: 0,
                        dataLabels: {
                            enabled: true,
                        }
                    }
                },

                tooltip: {
                    headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                    pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y}</b> del total<br/>'
                },

                series: [
                    {
                        name: "Escuelas Profesionales",
                        data: data,
                        showInLegend: true
                    }
                ],
                exporting: {
                    buttons: {
                        contextButton: {
                            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                        }
                    }
                }
            });
        },
        run: function () {
            this.defaults();
        }
    };

    return {
        init: function () {
            select2.init();
            events.init();
            highChart.run();
        }
    };
}();

$(function () {
    surveyReport.init();
});