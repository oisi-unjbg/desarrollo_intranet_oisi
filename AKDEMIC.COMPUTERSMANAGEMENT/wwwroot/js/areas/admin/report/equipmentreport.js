var InitApp = function () {
    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reportes/equipos/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.dependencyId = $("#dependencies").val();
                        data.state = $("#states").val();
                        data.equipmentTypeId = $("#equipmentTypes").val();
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ],
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Dependencia",
                        data: "dependency"
                    },
                    {
                        title: "Estado",
                        data: "equipmentState"
                    },
                    {
                        title: "Tipo",
                        data: "equipmentType"
                    },
                    {
                        title: "Cantidad",
                        data: "count"
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.reports.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reports.reload();
            });
        }
    };
    var select2 = {
        init: function () {
            this.dependencies.init();
            this.equipmentType.init();
            this.states.init();
        },
        dependencies: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/dependencias/get`.proto().parseURL()
                }).done(function (result) {
                    $("#dependencies").select2({
                        data: result,
                    });
                })
            },
            events: function () {
                $("#dependencies").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                });
            }
        },
        states: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/equipos/estados/get`.proto().parseURL()
                }).done(function (result) {
                    $("#states").select2({
                        data: result,
                    });
                })
            },
            events: function () {
                $("#states").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                });
            }
        },
        equipmentType: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/equipos/tipos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#equipmentTypes").select2({
                        data: result,
                    });
                })
            },
            events: function () {
                $("#equipmentTypes").on('change', function () {
                    datatable.reports.reload();
                    highchart.loadReport();
                });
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
                url: `/admin/reportes/equipos/chart`,
                type: "GET",
                data: {
                    equipmentTypeId: $("#equipmentTypes").val(),
                    dependencyId: $("#dependencies").val(),
                    state: $("#states").val()
                }
            }).done(function (result) {
                var categoriesCount = result.categories.length;
                var heightChart = 350;
                if (categoriesCount > 15) {
                    heightChart = categoriesCount * 20;
                }
                Highcharts.chart('chart-report', {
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
                        text: 'Cantidad de Otros equipos por dependencia'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Dependencias'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Cantidad de Otros equipos'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'dependencias',
                        data: result.data,
                        colorByPoint: true,
                        showInLegend: false
                    }]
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
    return {
        init: function () {
            datatable.init();
            search.init();
            select2.init();
            highchart.init();
        }
    }
}();

$(function () {
    InitApp.init();
})