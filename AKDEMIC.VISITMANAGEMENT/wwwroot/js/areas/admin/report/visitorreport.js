var report = function () {
    var chart = {
        load: function () {
            mApp.block("#visitor_container", { type: "loader", message: "Cargando Reporte..." });
            $.ajax({
                url: ("/admin/reportes/reporte-visitante-chart").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    Highcharts.chart('visitor_report', {
                        chart: {
                            type: 'bar'
                        },
                        title: {
                            text: 'Reporte de Visitas Por Visitante'
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        xAxis: {
                            type: 'category',
                            title: {
                                text: "Usuario Visitante"
                            }
                        },
                        yAxis: {
                            title: {
                                text: 'Cant. Visitas'
                            }
                        },
                        legend: {
                            enabled: false
                        },
                        tooltip: {
                            headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                            pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.0f}</b> Visita(s)<br/>'
                        },
                        series: [{
                            name: "Cantidad de Visitas",
                            colorByPoint: true,
                            data: result
                        }],
                        exporting: {
                            showTable: true,
                            buttons: {
                                contextButton: {
                                    menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                                }
                            }
                        },
                    });
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#visitor_container");
                }
            });
        },
        init: function () {
            this.load();
        }
    };

    return {
        init: function () {
            chart.init();
        }
    };
}();

$(function () {
    report.init();
});