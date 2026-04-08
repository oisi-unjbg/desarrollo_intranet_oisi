var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var datatable = {
        budget: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                pageLength: 50,
                orderable: [],
                ajax: {
                    url: `${location.href}/get`,
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.startSearchDate = $("#startSearchDate").val();
                        data.endSearchDate = $("#endSearchDate").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Centro de costo",
                        data: "dependency"
                    },
                    {
                        title: "Saldo",
                        data: "balance",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Saldo disponible",
                        data: "available",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };
    var highchart = {
        lang: function () {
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
            })
        },
        credits: {
            text: 'Fuente: AKDEMIC',
            href: ''
        },
        buttons: {
            contextButton: {
                menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
            }
        },
        loadReport: function () {
            $("#chart-report-container").html("");
            $("#chart-report-container").append(`<div id="chart-report" class="chart"></div>`);
            $.ajax({
                url: `${location.href}/chart`,
                type: "GET",
                data: {
                    startSearchDate : $("#startSearchDate").val(),
                    endSearchDate : $("#endSearchDate").val()
                }
            }).done(function (result) {
                var categoriesCount = result.categories.length;
                var heightChart = 350;
                if (categoriesCount > 15) {
                    heightChart = categoriesCount * 20;
                }                
                var charSeries = [];
                for (var i = 0; i < result.series.length; i++) {
                    var charSerie = {
                        name: "",
                        data: []
                    };
                    charSerie.name = result.series[i].name;
                    charSerie.data = result.series[i].values;
                    charSeries.push(charSerie);
                }
                Highcharts.chart('chart-report', {
                    chart: {
                        height: heightChart,
                        type: 'bar'
                    },
                    title: {
                        text: 'Saldo presupuestal por centros de costo'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Centros de Costo'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Distribución de saldos'
                        }
                    },
                    plotOptions: {
                        series: {
                            stacking: 'normal'
                        }
                    },
                    series: charSeries
                })
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
        },
        init: function () {
            highchart.lang();
            highchart.loadReport();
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
                datatable.budget.reload();
                highchart.loadReport();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
                datatable.budget.reload();
                highchart.loadReport();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }


                if (actualDate != beforeStartDate) {
                    datatable.budget.reload();
                    highchart.loadReport();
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
                    datatable.budget.reload();
                    highchart.loadReport();
                    beforeEndDate = actualDate;
                }
            });

            $("#startSearchDate").datepicker("setEndDate", moment().toDate());
            $("#endSearchDate").datepicker("setStartDate", moment().toDate());

        }
    };

    return {
        init: function () {
            datepicker.init();
            highchart.init();
            datatable.budget.init();
        }
    };
}();

$(function () {
    InitApp.init();
});