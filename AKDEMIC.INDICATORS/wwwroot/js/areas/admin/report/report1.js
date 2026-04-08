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

    var loadTermsSelect = $.ajax({
        url: "/periodos/get".proto().parseURL()
    }).done(function (data) {
        $("#select_terms").select2({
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

        var tid = $("#select_terms").val();
        var caid = $("#select_careers").val();

        var chartUrl = `/admin/reportes/chart1?`;

        if (tid != null) {
            chartUrl = `${chartUrl}tid=${tid}&`;
        }

        if (caid != null) {
            chartUrl = `${chartUrl}caid=${caid}`;
        }

        chart(chartUrl.proto().parseURL())
    }

    var initializer = function () {
        $.when(loadTermsSelect, loadCareersSelect).done(function () {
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
                        type: 'bar',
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
                        text: 'Número de alumnos aprobados'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Escuela Profesional'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de alumnos'
                        }
                    },
                    plotOptions: {
                        series: {
                            stacking: 'normal'
                        }
                    },
                    series: result.data,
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