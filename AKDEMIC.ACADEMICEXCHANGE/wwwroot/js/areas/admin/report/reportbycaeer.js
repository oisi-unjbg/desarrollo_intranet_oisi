var reportcareer = function () {

    var chart = {
        init: function () {
            mApp.block("#report_career_container", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: ("/admin/reportes/get-reporte-por-carrera-chart").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    Highcharts.chart('report_carrer', {
                        chart: {
                            type: 'column',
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
                            text: 'Cantidad de Postulantes Externos por Escuela'
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        xAxis: {
                            type: 'category'
                        },
                        yAxis: {
                            title: {
                                text: 'Total de Postulantes'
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
                                    format: '{point.y:.0f} Postulante(s)'
                                }
                            }
                        },
                        tooltip: {
                            headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                            pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.0f}</b> Postulante(s)<br/>'
                        },
                        series: [{
                            colorByPoint: true,
                            name : "Escuela Profesional",
                            data: result.parentResult
                        }],
                        drilldown: {
                            series: result.details
                        },
                        lang: {
                            drillUpText : "< Regresar a Escuelas"
                        },
                        exporting: {
                            showTable: false,
                            buttons: {
                                contextButton: {
                                    menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                                }
                            }
                        }
                    });
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#report_career_container");
                }
            });

        }
    };

    return {
        init: function () {
            chart.init();
        }
    };
}();

$(function () {
    reportcareer.init();
});