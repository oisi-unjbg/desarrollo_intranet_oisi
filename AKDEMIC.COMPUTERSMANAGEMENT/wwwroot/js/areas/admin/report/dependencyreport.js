var dependecyreport = function () {

    var chart = {
        init: function () {
            mApp.block("#report_dependency_container", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: ("/admin/reportes/por-dependencia/chart").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    Highcharts.chart('report_dependency', {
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
                            text: 'Cantidad de Hardware y Software'
                        },
                        subtitle: {
                            text: 'Selccionar la dependencia para mas detalle.'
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
                                text: 'Total'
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
                                    format: '{point.y:.0f}'
                                }
                            }
                        },
                        tooltip: {
                            headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                            pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.0f}</b><br/>'
                        },
                        series: [{
                            colorByPoint: true,
                            name: "Hardware / Software",
                            data: result.parentResult
                        }],
                        drilldown: {
                            series: result.details
                        },
                        lang: {
                            drillUpText: "< Regresar a Dependencias"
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
                    mApp.unblock("#report_dependency_container");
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
    dependecyreport.init();
});