var index = function () {
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/reportes/get-reporte-alumnos-becarios`.proto().parseURL(),
            data: function (data) {
                data.careerId = $("#careers").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: "user",
                    title: "Alumno"
                },
                {
                    data: "career",
                    title: "Carrera"
                },
                {
                    data: "email",
                    title: "Correo"
                },
                {
                    data: "academicAgreement",
                    title: "Nombre Beca"
                },
                {
                    data: "applicationDate",
                    title: "Fecha de Postulación"
                },
                {
                    data: "answerDate",
                    title: "Fecha de Aceptación"
                },
            ]
        }),
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#report_datatable").DataTable(datatable.options);
        }
    };

    var select2 = {
        careers: {
            events: {
                onChange: function () {
                    $("#careers").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $.ajax({
                    url: (`/general/getCarrers/false`).proto().parseURL()
                }).done(function (data) {
                    $("#careers").select2({
                        data: data.items,
                        placeholder: "Seleccionar Carrera",
                        allowClear: true
                    });
                });

                this.events.init();
            }
        },
        init: function () {
            this.careers.init();
        }
    };

    var chart = {
        init: function () {
            $.ajax({
                url: ("/admin/reportes/get-report-alumnos-becarios-chart").proto().parseURL(),
                type: "GET",
                success: function (data) {
                    Highcharts.chart('student-report', {
                        chart: {
                            type: 'pie',
                            options3d: {
                                enabled: true,
                                alpha: 45,
                                beta: 0
                            },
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
                            text: 'Alumnos Becarios Por Carrera'
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        tooltip: {
                            pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                        },
                        plotOptions: {
                            pie: {
                                allowPointSelect: true,
                                cursor: 'pointer',
                                depth: 35,
                                dataLabels: {
                                    enabled: true,
                                    format: '{point.name}'
                                }
                            }
                        },
                        series: [{
                            type: 'pie',
                            name: 'Alumnos',
                            data: data
                        }],
                        exporting: {
                            showTable: true,
                            buttons: {
                                contextButton: {
                                    menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                                }
                            }
                        }
                    });
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                }
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            chart.init();
            select2.init();
        }
    };
}();

$(function () {
    index.init();
})