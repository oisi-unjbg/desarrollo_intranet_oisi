var InitApp = function () {
    var InitCareerId = $("#CareerId").val();
    var InitFacultyId = $("#FacultyId").val();
    var reportSection = {
        load: function (id) {
            $.ajax({
                url: (`/reporte/seguimiento-graduados-evaluacion/encuesta/preguntas/${id}`).proto().parseURL(),
                type: "GET",
                dataType: 'html'
            }).done(function (data) {
                $("#questions").html(data);
                $("#questionsLoader").css("display", "none")
                $(".table-class-question").each(function () {
                    var questionId = $(this).attr("id");
                    var urlQuestion = `/reporte/seguimiento-graduados-evaluacion/encuesta/pregunta/${questionId}/respuestas`;
                    $(`#${questionId}`).DataTable({
                        serverSide: true,
                        filter: false,
                        lengthChange: false,
                        ajax: {
                            url: urlQuestion,
                            type: "GET",
                            dataType: "JSON"
                        },
                        pageLength: 20,
                        orderable: [],
                        columns: [
                            {
                                title: "Respuesta",
                                orderable: false,
                                data: "answer"
                            },
                        ],
                        dom: 'Bfrtip',
                        buttons: [
                            'excel', 'pdf'
                        ]
                    });
                });
            }).fail(function (error) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
            })
        },
    };
    var datatable = {
        studentreport: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/reporte/seguimiento-graduados-evaluacion/encuesta/alumnos`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.searchValue = $("#search").val();
                    data.surveyId = $("#surveys").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Alumno",
                        data: "student"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    }
                ]
            }),
            reload: function () {
                datatable.studentreport.object.ajax.reload();
            },
            init: function () {
                datatable.studentreport.object = $("#data-table").DataTable(datatable.studentreport.options);
            }
        }
    };
    var select2 = {
        init: function () {
            this.faculties.init();
            this.careers.init();
            this.surveys.init();
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-faculties").select2({
                        data: result.items
                    });
                    if (InitFacultyId != _app.constants.guid.empty) {
                        $("#faculties").val(InitFacultyId).trigger("change");
                        $("#faculties").prop("disabled", true);
                    }
                });
            },
            events: function () {
                $("#faculties").on("change", function () {
                    var facultyId = $(this).val();
                    select2.careers.load(facultyId);
                });
            }
        },
        careers: {
            init: function () {
                $("#careers").prop("disabled", true);
                this.events();
            },
            load: function (id) {
                $("#careers").prop("disabled", false);
                $.ajax({
                    url: (`/carreras/v2/get`).proto().parseURL(),
                    type: "GET",
                    data: {
                        facultyId: id
                    }
                }).done(function (result) {
                    $('#careers').html("<option value='0' disabled selected>Seleccione carrera</option>");
                    $(".select2-careers").select2({
                        data: result.items,
                    });
                    if (InitCareerId != _app.constants.guid.empty) {
                        $("#careers").val(InitCareerId).trigger("change");
                        $("#careers").prop("disabled", true);
                    }
                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    var careerId = $(this).val();
                    select2.surveys.load(careerId);
                });
            }
        },
        surveys: {
            init: function () {
                $("#surveys").prop("disabled", true);
            },
            load: function (id) {
                $("#surveys").prop("disabled", false);
                $.ajax({
                    url: `/encuestas/${_app.constants.type_survey.boss_report}/${id}/get`.proto().parseURL(),
                    data: {
                        year: $("#years").val()
                    },
                }).done(function (result) {
                    $('#surveys').html("<option value='0' disabled selected>Seleccione encuesta</option>");
                    $(".select2-surveys").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            }
        },
    };
    var events = {
        init: function () {




            $("#apply").click(function () {
                var careerId = $("#careers").val();
                var surveyId = $("#surveys").val();
                if (careerId == null || surveyId == null) {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                    return;
                } else {
                    datatable.studentreport.reload();
                    reportSection.load(surveyId);
                }
            })
        }
    };

    var datePickers = {
        init: function () {
            $("#years").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            }).on("changeDate", function (e) {
                var careerId = $("#careers").val();
                if (careerId != null) {
                    select2.surveys.load(careerId);
                }
            });
        }
    }
    return {
        init: function () {
            select2.init();
            events.init();
            datePickers.init();
            datatable.studentreport.init();
        }
    };
}();

$(function () {
    InitApp.init();
});