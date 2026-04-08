var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                pageLength: 50,
                orderable: [],
                ajax: {
                    url: `${location.href}/datatable`,
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $(".select2-careers").val(),
                        data.studentState = $(".select2-studentStates").val(),
                        data.startSearchDate = $("#startSearchDate").val(),
                        data.endSearchDate = $("#endSearchDate").val()
                    }
                },
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Estado",
                        data: "status"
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
        },
        init: function () {
            this.report.init();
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
                    careerId: $(".select2-careers").val(),
                    studentState: $(".select2-studentStates").val(),
                    startSearchDate: $("#startSearchDate").val(),
                    endSearchDate: $("#endSearchDate").val()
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
                        type: 'column'
                    },
                    title: {
                        text: 'Número de Estudiantes por Estado'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Estado del Estudiante'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de estudiantes'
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
                        showTable: false,
                        buttons: highchart.buttons
                    }
                })
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
        },
        init: function () {
            this.lang();
            this.loadReport();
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
                datatable.report.reload();
                highchart.loadReport();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
                datatable.report.reload();
                highchart.loadReport();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }


                if (actualDate != beforeStartDate) {
                    datatable.report.reload();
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
                    datatable.report.reload();
                    highchart.loadReport();
                    beforeEndDate = actualDate;
                }
            });
        }
    };
    var select2 = {
        init: function () {
            this.states.init();
            this.careers.init();
        },
        states: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/estados-estudiantes-seleccionados/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-studentStates").select2({
                        data: result
                    });
                })
            },
            events: function () {
                $(".select2-studentStates").on('change', function () {
                    datatable.report.reload();
                    highchart.loadReport();
                });
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/carreras/v2/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result
                    });
                })
            },
            events: function () {
                $(".select2-careers").on('change', function () {
                    datatable.report.reload();
                    highchart.loadReport();
                });
            }
        }
    };
    return {
        init: function () {
            select2.init();
            datepicker.init();
            highchart.init();
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
})