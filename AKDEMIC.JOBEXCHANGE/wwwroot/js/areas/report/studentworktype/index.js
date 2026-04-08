var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/alumnos-laborando-por-tiempo-completo-parcial/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.facultyId = $("#facultyId").val();
                        data.careers = JSON.stringify($("#careers").val());
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Tipo de trabajo",
                        data: "name"
                    },
                    {
                        title: "Cantidad de alumnos laborando",
                        data: "count"
                    },
                ],
            },
            init: function () {
                datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
            },
            reload: function () {
                datatable.reports.object.ajax.reload();
            }
        },
        init: function () {
            datatable.reports.init();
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
            $.ajax({
                url: `/reporte/alumnos-laborando-por-tiempo-completo-parcial/chart`,
                type: "GET",
                data: {
                    facultyId: $("#facultyId").val(),
                    careers: JSON.stringify($("#careers").val())
                }
            }).done(function (result) {
                Highcharts.chart('chart-report', {
                    chart: {
                        type: 'column',
                        events: {
                            render: function () {
                                this.reflow();
                            },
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
                        text: 'Número de alumnos laborando por tiempo completo y parcial'
                    },
                    subtitle: {
                        text: ""
                    },
                    xAxis: {
                        title: {
                            text: 'Tipo de trabajo'
                        },
                        categories: result.categoriesData
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de alumnos laborando'
                        }
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b> {point.y}</b>'
                    },

                    credits: highchart.credits,
                    series: [{
                        type: 'column',
                        name: 'Número de alumnos laborando',
                        colorByPoint: true,
                        data: result.seriesData,
                        showInLegend: true
                    }],
                    exporting: {
                        showTable: false,
                        buttons: highchart.buttons
                    }
                });
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            });
        },
        init: function () {
            highchart.lang();
            highchart.loadReport();
        }
    };
    var select = {
        init: function () {
            this.careers.init();
            this.faculties.init();
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $("#facultyId").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#facultyId").on("change", function () {
                    var id = $(this).val();
                    select.careers.load(id);
                    datatable.reports.reload();
                    highchart.loadReport();
                });
            }
        },
        careers: {
            init: function () {
                $("#careers").select2();
                this.events();
            },
            reset: function () {
                $("#careers").empty();
                $("#careers").html(`<option value="${_app.constants.guid.empty}" selected>TODAS</option>`);
            },
            load: function (id) {
                this.reset();
                $.ajax({
                    url: (`/carreras/v2/get`).proto().parseURL(),
                    type: "GET",
                    data: {
                        facultyId: id
                    }
                }).done(function (data) {
                    $("#careers").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                });
            }

        }
    }
    return {
        init: function () {
            highchart.init();
            datatable.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})