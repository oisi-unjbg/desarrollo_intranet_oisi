var InitApp = function () {
    var surveyId = $("#SurveyId").val();
    var datatable = {
        surveyUsers: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/encuestas/getsurveyusers/${surveyId}`.proto().parseURL(),
                data: function (data) {
                    data.searchValue = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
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
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                            var detailUrl = `/admin/encuestas/respuestas/detalle/${data.id}`.proto().parseURL();
                            //Detail
                            template += `<a href="${detailUrl}"  `;
                            template += "class='btn btn-brand ";
                            template += "m-btn btn-sm m-btn--icon btn-detail' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-eye'></i><span>Detalle</span></span></a> ";
                            return template;
                        }
                    }

                ]
            }),
            init: function () {
                datatable.surveyUsers.object = $("#data-table").DataTable(datatable.surveyUsers.options);
            },
            reload: function () {
                datatable.surveyUsers.object.ajax.reload();
            }
        },
        init: function () {
            datatable.surveyUsers.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.surveyUsers.object.ajax.reload();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
});