var InitApp = function () {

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
    var datatable = {
        students: {
            object: null,
            options: {
                data: {},
                serverSide: false,
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Estudiantes matriculados por rango de edad',
                        exportOptions: {
                            columns: [0, 1]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Estudiantes matriculados por rango de edad',
                        exportOptions: {
                            columns: [0, 1]
                        }
                    }


                ],
                columns: [
                    {
                        data: "range",
                        title: "Edad"
                    },
                    {
                        data: "count",
                        title: "Cantidad"
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#student-table").DataTable(datatable.students.options);
            },
            reload: function (data) {
                datatable.students.object.clear().rows.add(data).draw()
            }
        },
        init: function () {
            datatable.students.init();
        }
    };

    var chart = {
        main: {
            load: function (data) {
                Highcharts.chart('age-chart', {
                    title: {
                        text: 'Estudiantes matriculados por rango de edad'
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
                        pointFormat: 'Cantidad Estudiantes: <b>{point.y}</b>'
                    },
                    series: [data],
                    exporting: {
                        //showTable: true,
                        buttons: buttons
                    },
                });
            },
        }
    }

    var select = {
        init: function () {
            this.terms.init();
            this.careers.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {

                    $("#term-select").select2({
                        data: result.items
                    });

                    if (result.selected !== null) {
                        $("#term-select").val(result.selected).trigger('change', [true]);
                    }

                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: ("/carreras/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
    };

    var events = {
        init: function () {
            $("#btn-apply").on('click', function () {
                var termId = $("#term-select").val();
                if (termId == null) {
                    toastr.error("Debe seleccionar un periodo", _app.constants.toastr.title.error);
                    return;
                } else {

                    mApp.block(".m-portlet__body", {
                        message: "Cargando datos..."
                    });

                    $.ajax({
                        url: `/reporte/matricula-alumnos/por-edad/get`,
                        type: "GET",
                        data: {
                            termId: $("#term-select").val(),
                            careerId: $("#career-select").val()
                        }
                    })
                        .done(function (data) {
                            console.log(data);

                            chart.main.load(data.chart);
                            datatable.students.reload(data.table);

                            $("#data-container").removeClass("m--hide");
                        })
                        .always(function () {
                            mApp.unblock(".m-portlet__body");
                        })
                }
            });
        }
    };

    return {
        init: function () {
            lang();
            datatable.init();
            select.init();

            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});