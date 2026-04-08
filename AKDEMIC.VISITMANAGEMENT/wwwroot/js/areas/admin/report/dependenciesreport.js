var report = function () {
    var chart = {
        load: function () {
            mApp.block("#dependencies_container", { type: "loader", message: "Cargando Reporte..." });
            $.ajax({
                url: ("/admin/reportes/reporte-dependencia-chart").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    Highcharts.chart('dependencies_report', {
                        chart: {
                            type: 'column'
                        },
                        title: {
                            text: 'Reporte de Visitas Por Dependencia'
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
                                text : "Dependencia"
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
                    mApp.unblock("#dependencies_container");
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