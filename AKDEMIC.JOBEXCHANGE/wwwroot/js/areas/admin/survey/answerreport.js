var InitApp = function () {
    var SurveyId = $("#SurveyId").val();
    var filtersValues = {
        Graduated: false,
        getFacultyId: function () {
            return $("#faculties").val();
        },
        getCareerId: function () {
            return $("#careers").val();
        }
    };
    var reportSection = {
        load: function () {
            mApp.block("#questions", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: (`/admin/encuestas/general/reporte/${SurveyId}/preguntas/${filtersValues.getCareerId()}/${filtersValues.getFacultyId()}`).proto().parseURL(),
                type: "GET",
                dataType: 'html'
            }).done(function (data) {
                mApp.unblock("#questions", { type: "loader", message: "Cargando..." });
                $("#questions").html(data);
            }).fail(function (error) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {

            })
        },
        init: function () {
            reportSection.load();
        }
    };

    var reportSection = {
        init: function () {
            this.load();
        },
        load: function () {
            $.ajax({
                url: (`/admin/encuestas/general/reporte/${SurveyId}/preguntas`).proto().parseURL(),
                type: "GET",
                dataType: 'html'
            }).done(function (data) {
                $("#questions").html(data);
                $("#questionsLoader").css("display", "none")
                $(".table-class-question").each(function () {
                    var questionId = $(this).attr("id");
                    var urlQuestion = `/admin/encuestas/pregunta/${questionId}/respuestas`;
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
                url: `/admin/encuestas/general/reporte/${SurveyId}/encuestados`.proto().parseURL(),
                data: function (data) {
                    data.careerId = filtersValues.getCareerId;
                    data.facultyId = filtersValues.getFacultyId();
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "user"
                    },
                    {
                        title: "Correo",
                        data: "email"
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
        },
        faculties: {
            init: function () {
                this.load();
            },
            reset: function(){
                $(".select2-faculties").empty();
                $(".select2-faculties").html(`<option value="0" disabled selected>Seleccione Facultad</option>`);
            },
            load: function () {
                this.reset();
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-faculties").select2({
                        data: result.items
                    });
                });
            }
        },
        careers: {
            init: function () {
                $("#careers").prop("disabled", true);
            },
            reset: function(){
                $(".select2-careers").empty();
                $(".select2-careers").html(`<option value="0" disabled selected>Seleccione carrera</option>`);
            },
            load: function () {
                this.reset();
                $("#careers").prop("disabled", false);
                $.ajax({
                    url: `/carreras/${filtersValues.getFacultyId()}/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items,
                    });
                });
            }
        }
    };
    var events = {
        init: function () {
            $("#faculties").on("change", function () {
                select2.careers.load();
                reportSection.load();
                datatable.studentreport.reload();
            });
            $("#careers").on("change", function () {
                reportSection.load();
                datatable.studentreport.reload();
            });
        }
    };
    return {
        init: function () {
            select2.init();
            events.init();
            datatable.studentreport.init();
            reportSection.init();
        }
    };
}();

$(function () {
    InitApp.init();
});