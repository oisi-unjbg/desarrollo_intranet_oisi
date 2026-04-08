var InitApp = function () {
    var datatable = {
        surveys: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/alumno/informes/encuestas/lista`.proto().parseURL(),
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Título",
                        data: "title"
                    },
                    {
                        title: "Fecha de Publicación",
                        data: "publishDate"
                    },
                    {
                        title: "Fecha de Fin",
                        data: "finishDate"
                    },
                    {
                        title: "Fecha de Respuesta",
                        data: "answerDate"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                            if (!data.isExpired && !data.isAnswered) {
                                template += "<button data-id='" + data.id + "' data-name='" + data.title + "' class='btn btn-dark btn-sm m-btn--icon btn-reply' title='Responder'><i class='la la-send'></i></button> ";
                            }
                            else {
                                template += "<button data-id='" + data.id + "' class='btn btn-dark btn-sm m-btn--icon btn-view' title='Ver'><i class='la la-archive'></i></button> ";
                            }
                            return template;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.surveys.object = $("#data-table").DataTable(datatable.surveys.options);
                datatable.surveys.events();
            },
            reload: function () {
                datatable.surveys.object.ajax.reload();
            },
            events: function () {
                $("#data-table").on('click', '.btn-view', function (e) {
                    var id = $(this).data("id");
                    location.href = `/alumno/informes/encuestas/${$(this).data("id")}`.proto().parseURL();
                });
                $("#data-table").on('click', '.btn-reply', function (e) {
                    var id = $(this).data("id");
                    location.href = `/alumno/informes/encuestas/${$(this).data("id")}`.proto().parseURL();
                });
            }
        },
        init: function () {
            datatable.surveys.init();
        }
    };
    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
