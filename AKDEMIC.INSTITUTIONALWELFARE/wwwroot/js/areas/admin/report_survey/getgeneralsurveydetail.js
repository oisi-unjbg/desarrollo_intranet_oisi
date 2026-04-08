var InitApp = function () {
    var SurveyId = $("#SurveyId").val();
    var datatable = {
        users: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/reporte_encuesta/usuarios/listar`.proto().parseURL(),
                data: function (data) {
                    data.surveyId = SurveyId;
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre Completo",
                        data: "user"
                    },
                    {
                        title: "Estado de Respuesta",
                        data: "answered"
                    }
                ]
            }),
            reload: function () {
                datatable.users.object.ajax.reload();
            },
            init: function () {
                datatable.users.object = $("#data-table").DataTable(datatable.users.options);
            }
        },
        init: function () {
            this.users.init();
        }
    };
    var reportSection = {
        init: function () {
            this.load();
        },
        load: function () {
            $.ajax({
                url: (`/admin/reporte_encuesta/${SurveyId}/preguntas`).proto().parseURL(),
                type: "GET",
                dataType: 'html'
            }).done(function (data) {
                $("#questions").html(data);
            }).fail(function (error) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
            })
        },
    };
    return {
        init: function () {
            datatable.init();
            reportSection.init();
        }
    };
}();

$(function () {
    InitApp.init();
});

