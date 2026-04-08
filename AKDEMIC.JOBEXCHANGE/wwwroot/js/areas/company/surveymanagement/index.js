var InitApp = function(){
    var datatable = {
        employees: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/empresa/encuestas-alumnos/pendientes/get`.proto().parseURL(),
                data: function (data) {
                    data.searchValue = $("#search").val();
                    data.surveyType = $("#surveyType").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Empleado/Sistema",
                        data: "name"
                    },
                    {
                        title: "Encuesta",
                        data: "survey"
                    },
                    {
                        title: "Tipo de encuesta",
                        data: "type"
                    },
                    {
                        title: "Fecha Emisión",
                        data: "surveyDate"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var detailUrl = `/empresa/encuestas-alumnos/encuestas/${data.id}/detalle`.proto().parseURL();
                            var template = "";
                            //Detail
                            template += `<a href="${detailUrl}"  `;
                            template += "class='btn btn-brand ";
                            template += "m-btn btn-sm m-btn--icon btn-detail' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-eye'></i><span>Respuesta</span></span></a> ";
                            return template;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.employees.object = $("#data-table").DataTable(datatable.employees.options);
            },
            reload: function () {
                datatable.employees.object.ajax.reload();
            }
        },
        init: function () {
            datatable.employees.init();
        }
    };
    var select2 = {
        init: function () {
            this.surveyType.init();
        },
        surveyType: {
            init: function () {
                $("#surveyType").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/tipo-encuestas-bolsa/get`.proto().parseURL()
                }).done(function (result) {
                    $("#surveyType").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#surveyType").on("change", function () {
                    datatable.employees.reload();
                });
            }
        }
    }
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.employees.reload();
            });
        }
    };
    return {
        init: function () {
            select2.init();
            datatable.init();
            search.init();
        }
    };
}();
$(function () {
    InitApp.init();
});

