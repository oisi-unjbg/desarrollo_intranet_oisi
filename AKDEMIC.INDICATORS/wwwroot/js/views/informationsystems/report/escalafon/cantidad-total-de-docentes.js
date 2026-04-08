var InitApp = function () {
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
                        data.termId = $(".select2-terms").val();
                        data.academicDepartmentId = $(".select2-academicDepartments").val();
                        data.dedicationId = $(".select2-dedications").val();
                        data.conditionId = $(".select2-conditions").val();
                        data.categoryId = $(".select2-categories").val();
                    }
                },
                columns: [
                    {
                        title: "Departamento Académico",
                        data: "academicDepartment"
                    },
                    {
                        title: "Dedicación",
                        data: "dedication"
                    },
                    {
                        title: "Condición",
                        data: "condition"
                    },
                    {
                        title: "Categoría",
                        data: "category"
                    },
                    {
                        title: "Cantidad",
                        data: "total",
                        orderable: false
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                }
                else {
                    this.object.ajax.reload();
                }

            }
        },
        init: function () {
            this.report.reload();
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
                    termId: $(".select2-terms").val(),
                    academicDepartmentId: $(".select2-academicDepartments").val(),
                    dedicationId : $(".select2-dedications").val(),
                    conditionId : $(".select2-conditions").val(),
                    categoryId : $(".select2-categories").val(),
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
                        type: 'bar'
                    },
                    title: {
                        text: 'Número de Docentes por Departamento Académico'
                    },
                    subtitle: {
                        text: ""
                    },
                    credits: highchart.credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Departamento Académico'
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
                        showTable: false,
                        buttons: highchart.buttons
                    },
                })
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            })
        },
        init: function () {
            this.lang();            
        }
    };
    var select2 = {
        init: function () {
            this.terms.init();
            this.academicDepartments.init();
            this.dedications.init();
            this.categories.init();
            this.conditions.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/v2/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items
                    });

                    if (result.selected !== null) {
                        $(".select2-terms").val(result.selected).trigger("change");
                    }
                })
            },
            events: function () {
                $(".select2-terms").change(function () {
                    highchart.loadReport();
                    datatable.report.reload();
                });

            }
            
        },
        academicDepartments: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/departamentos-academicos/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-academicDepartments").select2({
                        data: result
                    });
                })
            },
            events: function () {
                $(".select2-academicDepartments").change(function () {
                    highchart.loadReport();
                    datatable.report.reload();
                });
            }
        },
        dedications: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/dedicaciones-profesor/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-dedications").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $(".select2-dedications").change(function () {
                    highchart.loadReport();
                    datatable.report.reload();
                });

            }
        },
        conditions: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/condiciones-laborales/get`,
                    type: `GET`
                }).done(function (result) {
                    $(".select2-conditions").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $(".select2-conditions").change(function () {
                    highchart.loadReport();
                    datatable.report.reload();
                });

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
                    $(".select2-categories").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $(".select2-categories").change(function () {
                    highchart.loadReport();
                    datatable.report.reload();
                });

            }
        },
    }
    return {
        init: function () {
            highchart.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});

