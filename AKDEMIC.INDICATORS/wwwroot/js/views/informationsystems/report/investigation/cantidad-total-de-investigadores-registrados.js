var ReportApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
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
            $.ajax({
                url: `${location.href}/chart-data`,
                type: "GET",
                data: {
                    startSearchDate: $("#startSearchDate").val(),
                    endSearchDate: $("#endSearchDate").val()
                }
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
                    text: 'Cantidad Total de Investigadores Registrados al Momento'
                },
                xAxis: {
                    type: 'category',
                    labels: {
                        rotation: -45,
                        style: {
                            fontSize: '13px',
                            fontFamily: 'Verdana, sans-serif'
                        }
                    },
                    title: {
                        text: 'Facultades'
                    }
                },
                yAxis: {
                    title: {
                        text: 'Cantidad de Investigadores'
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
                            format: '{point.y:.1f}%'
                        }
                    }
                },

                tooltip: {
                    headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                    pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.2f}%</b> del total<br/>'
                },

                series: [
                    {
                        name: "Facultades",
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
            this.refresh();
        }
    };

    var datepicker = {
        init: function () {
            $("#startSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#endSearchDate").datepicker("setStartDate", moment(e.date).toDate());
                beforeStartDate = $("#startSearchDate").val();
                highChart.refresh();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
                highChart.refresh();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }


                if (actualDate != beforeStartDate) {
                    highChart.refresh();
                    beforeStartDate = actualDate;
                }

            });

            $("#endSearchDate").datepicker().on("hide", function (e) {
                var actualDate = $("#endSearchDate").val();
                var testEnd = $("#endSearchDate").datepicker('getDate');

                if (testEnd == null) {
                    $("#startSearchDate").datepicker("setEndDate", Infinity);
                }

                if (actualDate != beforeEndDate) {
                    highChart.refresh();
                    beforeEndDate = actualDate;
                }
            });
        }
    };


    return {
        run: function () {
            datepicker.init();
            highChart.run();
        }
    };
}();

$(function () {
    ReportApp.run();
});