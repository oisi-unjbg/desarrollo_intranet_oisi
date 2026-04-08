var Report = function () {
    var chartPostulants = {
        init: function () {
            mApp.block("#projects-status-container", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: ("/admin/reportes/get-postulantes-prog-chart").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    // var status = private.AgreementType;
                    // return status[row.type].title
                    var categories = [];
                    result.categories.forEach(function (element) {
                        categories.push(Constants.ScholarshipProgram[element].title);
                    });

                    /****/
                    Highcharts.chart('postulants-report', {
                        chart: {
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
                            text: 'Cantidad de postulantes por programa'
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        xAxis: {
                            categories: categories,
                            title: {
                                text: 'Nombre'
                            }
                        },
                        yAxis: {
                            min: 0,
                            title: {
                                text: 'Cant. de postulantes'
                            }
                        },
                        series: [{
                            type: 'column',
                            name: 'Cant. de postulantes',
                            colorByPoint: true,
                            data: result.data,
                            showInLegend: false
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
                    mApp.unblock("#postulants-report-container", { type: "loader", message: "Cargando..." });
                }
            });
        }
    };
    var chartAdmitted = {
        init: function () {
            mApp.block("#projects-status-container", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: ("/admin/reportes/get-admitidos-prog-chart").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    var categories = [];
                    result.categories.forEach(function (element) {
                        categories.push(Constants.ScholarshipProgram[element].title);
                    });

                    Highcharts.chart('admitted-report', {
                        chart: {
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
                            text: 'Cantidad de admitidos por programa'
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        xAxis: {
                            categories: categories,
                            title: {
                                text: 'Nombre'
                            }
                        },
                        yAxis: {
                            min: 0,
                            title: {
                                text: 'Cant. de admitidos'
                            }
                        },
                        series: [{
                            type: 'column',
                            name: 'Cant. de admitidos',
                            colorByPoint: true,
                            data: result.data,
                            showInLegend: false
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
                    mApp.unblock("#admitted-report-container", { type: "loader", message: "Cargando..." });
                }
            });
        }
    };
    return {
        init: function () {
            chartAdmitted.init();
            chartPostulants.init();
        }
    };
}();

$(function () {
    Report.init();
})