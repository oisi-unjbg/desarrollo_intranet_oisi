var reportCompliance = function () {
    var datatable = null;


    var loadCareersSelect = $.ajax({
        url: "/admin/reportes/careers/select2/get".proto().parseURL()
    }).done(function (data) {
        $("#select_careers").select2({
            data: data.items
        }).val(data.selected)
            .trigger("change")
            .on("change",
                function () {
                    loadReport();
                });
    });


    var loadReport = function () {
        $(".highcharts-data-table").html("");

        var caid = $("#select_careers").val();

        var chartUrl = `/admin/reportes/chart4?`;

        if (caid != null) {
            chartUrl = `${chartUrl}caid=${caid}`;
        }

        chart(chartUrl.proto().parseURL())
    }

    var initializer = function () {
        $.when(loadCareersSelect).done(function () {
            loadReport();
        });
    };


    const lang = function () {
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
        });
    };

    const credits = {
        text: 'Fuente: AKDEMIC',
        href: ''
    };

    const buttons = {
        contextButton: {
            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
        }
    };

    var chart = function (url) {
        $.ajax({
            url: url,
            type: "GET",
            success: function (result) {
                Highcharts.chart('report-1', {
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
                        text: 'Alumnos egresados/titulados'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Tipo'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de alumnos'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Número de alumnos',
                        colorByPoint: true,
                        data: result.data,
                        showInLegend: true
                    }],
                    exporting: {
                        showTable: true,
                        buttons: buttons
                    },
                });
            },
            error: function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            }
        });
    };


    return {
        load: function () {
            lang();
            initializer();
        }
    }
}();

$(function () {
    reportCompliance.load();
})