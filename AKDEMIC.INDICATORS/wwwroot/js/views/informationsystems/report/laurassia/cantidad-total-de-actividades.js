var ReportApp = function () {

    var datatable = {
        reports: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/sistemas-de-informacion/aula/cantidad-total-de-actividades/por-carrera-y-curso`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.careerId = $("#careers").val();
                        data.courseId = $("#courses").val();
                        data.termId = $("#terms").val();
                    },
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Escuela Profesional",
                        data: "careerName",
                        orderable: false
                    },
                    {
                        title: "Curso",
                        data: "courseName",
                        orderable: false
                    },
                    {
                        title: "Código de Sección",
                        data: "sectionCode",
                        orderable: false
                    },
                    {
                        title: "Periodo Académico",
                        data: "termName",
                        orderable: false
                    },
                    {
                        title: "Profesor(es)",
                        data: "teachersName",
                        orderable: false
                    },
                    {
                        title: "Foros",
                        data: "quantityOfForums",
                        orderable: false
                    },
                    {
                        title: "Examenes",
                        data: "quantityOfExams",
                        orderable: false
                    },
                    {
                        title: "Unidades",
                        data: "quantityOfUnits",
                        orderable: false
                    },
                    {
                        title: "Tareas",
                        data: "quantityOfHomeworks",
                        orderable: false
                    },
                    {
                        title: "Lecturas",
                        data: "quantityOfReadings",
                        orderable: false
                    }
                ]
            },
            init: function () {
                datatable.reports.object = $("#data-table").DataTable(datatable.reports.options);
            },
            reload: function () {
                if (datatable.reports.object == null) {
                    datatable.init();
                } else {
                    datatable.reports.object.ajax.reload();
                }
            }
        },
        init: function () {
            datatable.reports.init();
        }
    };

 
    var select2 = {
        init: function () {
            this.careers.init();
            this.terms.init();
            this.courses.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/admin/reportes/careers/select2/get`.proto().parseURL()
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#careers").on('change', function () {
                    var careerId = $(this).val();
                    select2.courses.load(careerId);
                    datatable.reports.reload();
                })
            }
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/v2/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });

                    if (result.selected !== null) {
                        $("#terms").val(result.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#terms").on('change', function () {
                    datatable.reports.reload();
                })
            }
        },
        courses: {
            init: function () {
                $("#courses").select2();
                $("#courses").prop("disabled", true);
                this.events();
            },
            reset: function () {
                $("#courses").empty();
                $("#courses").html(`<option value="0" selected disabled>Seleccione un Curso</option>`);
                $("#courses").prop("disabled", false);
            },
            load: function (careerId) {
                this.reset();
                $.ajax({
                    url: `/sistemas-de-informacion/carreras/${careerId}/cursos`.proto().parseURL()
                }).done(function (result) {
                    $("#courses").select2({
                        data: result,
                        allowClear: false
                    });
                });
            },
            events: function () {
                $("#courses").on('change', function () {
                    datatable.reports.reload();
                })
            }
        }
    };

    
    var reportManagement = {
        downloadReport: function () {
            window.location.href = `${location.href}/por-carrera-y-curso/download-pdf?careerId=${$("#careers").val()}&courseId=${$("#courses").val()}&termId=${$("#terms").val()}`;
        },
        run: function () {
            $(".btn-download-report").click(function () {
                reportManagement.downloadReport();
            });
        }
    };

    return {
        run: function () {
            select2.init();
            reportManagement.run();
        }
    };
}();

$(function () {
    ReportApp.run();
});