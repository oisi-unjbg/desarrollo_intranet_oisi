var Report = function () {
    var chartPostulants = {
        init: function () {
            $(".highcharts-data-table").remove();
            mApp.block("#term-report-container", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: ("/admin/reportes/get-term-chart?termId="+$("#term_select").val()).proto().parseURL(),
                type: "GET",
                success: function (result) {
                    Highcharts.chart('term-report', {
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
                            text: 'Reporte de Becas por Periodo'
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        xAxis: {
                            categories: result.categories,
                            crosshair: true,
                        },
                        yAxis: {
                            min: 0,
                            title: {
                                text: 'Cant. de postulantes'
                            }
                        },
                        tooltip: {
                            headerFormat: '<span style="font-size:10px">{point.key}</span><table>',
                            pointFormat: '<tr><td style="color:{series.color};padding:0">{series.name}: </td>' +
                                '<td style="padding:0"><b>{point.y:.0f} estudiantes</b></td></tr>',
                            footerFormat: '</table>',
                            shared: true,
                            useHTML: true
                        },
                        plotOptions: {
                            column: {
                                pointPadding: 0.2,
                                borderWidth: 0
                            }
                        },
                        series: [{
                            name: result.seriePostulants.item1,
                            data: result.seriePostulants.item2
                        
                        }, {
                            name: result.serieAdmitteds.item1,
                            data: result.serieAdmitteds.item2
                        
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
                    mApp.unblock("#term-report-container", { type: "loader", message: "Cargando..." });
                }
            });
        }
    };

    var selectterm= {
        init: function () {
                $.ajax({
                    url: ("/admin/reportes/periodos/get").proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items,
                        minimumResultsForSearch: -1
                    });
                    selectterm.events();
                    $("#term_select").trigger("change");
                });
        },        
        events: function () {
            $("#term_select").on("change", function () {
                chartPostulants.init();
            });
        }
    };
    return {
        init: function () {
            selectterm.init();
            //chartPostulants.init();
        }
    };
}();

$(function () {
    Report.init();
})