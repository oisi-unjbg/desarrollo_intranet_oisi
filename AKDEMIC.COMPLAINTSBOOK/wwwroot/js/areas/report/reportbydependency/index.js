var index = function () {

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

    const buttons = {
        contextButton: {
            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
        }
    };

    var chart = {
        month: {
            load: function () {

                var start = $("#start_date").val();
                var end = $("#end_date").val();
                var dependencies = JSON.stringify($("#dependency-select").val());

                $.ajax({
                    url: `/reportes/por-dependencia/grafico-por-mes?startDate=${start}&endDate=${end}&dependenciesJson=${dependencies}`,
                    type: "GET"
                })
                    .done(function (e) {
                        Highcharts.chart('month-chart', {
                            title: {
                                text: 'Cantidad de reclamos por mes'
                            },
                            chart: {
                                type: 'column'
                            },
                            xAxis: {
                                type: 'category'
                            },
                            yAxis: {
                                min: 0,
                                title: {
                                    text: 'Cantidad'
                                }
                            },
                            legend: {
                                enabled: false
                            },
                            credits: {
                                text: '',
                                href: ''
                            },
                            tooltip: {
                                pointFormat: 'Cantidad de reclamos: <b>{point.y}</b>'
                            },
                            series: [e],
                            exporting: {
                                //showTable: true,
                                buttons: buttons
                            },
                        });
                    })
            },
        },
        dependency: {
            load: function () {
                var start = $("#start_date").val();
                var end = $("#end_date").val();
                var dependencies = JSON.stringify($("#dependency-select").val());

                $.ajax({
                    url: `/reportes/por-dependencia/grafico-dependencia?startDate=${start}&endDate=${end}&dependenciesJson=${dependencies}`,
                    type: "GET"
                })
                    .done(function (e) {
                        Highcharts.chart('dependency-chart', {
                            title: {
                                text: 'Cantidad de reclamos por Dependencia'
                            },
                            chart: {
                                type: 'column'
                            },
                            xAxis: {
                                type: 'category'
                            },
                            yAxis: {
                                min: 0,
                                title: {
                                    text: 'Cantidad'
                                }
                            },
                            legend: {
                                enabled: false
                            },
                            credits: {
                                text: '',
                                href: ''
                            },
                            tooltip: {
                                pointFormat: 'Cantidad de reclamos: <b>{point.y}</b>'
                            },
                            series: [e],
                            exporting: {
                                //showTable: true,
                                buttons: buttons
                            },
                        });
                    })
            }
        }
    }

    var select = {
        dependency: function () {
            $.ajax({
                url: "/get-dependencias/select",
                type: "GET"
            })
                .done(function (e) {
                    $("#dependency-select").select2({
                        data: e,
                        placeholder: "Seleccionar dependencia"
                    });
                })
        },
        init: function () {
            select.dependency();
        }
    }

    var datepicker = {
        init: function () {
            $("#start_date").datepicker();
            $("#end_date").datepicker();
        }
    }

    var events = {
        init: function () {
            $("#btn-apply").on("click", function () {
                chart.dependency.load();
                chart.month.load();
            })
        }
    }

    return {
        init: function () {
            select.init();
            datepicker.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})

