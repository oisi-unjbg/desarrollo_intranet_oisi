var newreport61 = function () {
    var datatable = {
        object: null,
        options: {
            serverSide: true,
            filter: false,
            lengthChange: false,
            ajax: {
                url: `/admin/indicadores/datatable-r61`.proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.termId = $("#terms").val();
                    data.categoryId = $("#categories").val();
                },
            },
            dom: 'Bfrtip',
            buttons: [
                'csv', 'excel', 'pdf'
            ],
            pageLength: 20,
            orderable: [],
            columns: [
                {
                    title: "Categoría Laboral",
                    data: null,
                    orderable: false,
                    render: function (data) {
                        var result = "Sin Asignar*";
                        if (data.category != "" && data.category != null) {
                            result = `${data.category} - Reg ${data.regime}`;
                        }
                        return result;
                    }
                },
                {
                    title: "Periodo",
                    data: "term",
                    orderable: false
                },
                {
                    title: "Cantidad de Docentes",
                    data: "count",
                    orderable: false
                },
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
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
                url: `/admin/indicadores/chart-r61`,
                type: "GET",
                data: {
                    termId: $("#terms").val(),
                    categoryId : $("#categories").val()
                }
            }).done(function (result) {
                var categoriesCount = result.categories.length;
                var heightChart = 350;
                if (categoriesCount > 15) {
                    heightChart = categoriesCount * 20;
                }
                Highcharts.chart('chart-report', {
                    chart: {
                        height: heightChart,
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
                        text: 'Número de Docentes por Categoría'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Categoría Laboral'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de docentes'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Cantidad',
                        data: result.data,
                        colorByPoint: true,
                        showInLegend: false
                    }],
                    exporting: {
                        showTable: true,
                        buttons: highchart.buttons
                    }
                })
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
        },
        init: function () {
            highchart.lang();
        }
    };


    var select2 = {
        init: function () {
            this.terms.init();
            this.categories.init();
        },
        terms: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });
                    datatable.init();
                    highchart.loadReport();
                });
            },
            events: {
                onChange: function () {
                    $("#terms").on("change", function () {
                        datatable.reload();
                        highchart.loadReport();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        categories: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/categorias-laborales/get`,
                    type: `GET`
                }).done(function (result) {
                    $("#categories").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $("#categories").change(function () {
                    highchart.loadReport();
                    datatable.reload();
                });

            }
        },
    };

    return {
        init: function () {
            highchart.init();
            select2.init();
        }
    };
}();

$(function () {
    newreport61.init();
})