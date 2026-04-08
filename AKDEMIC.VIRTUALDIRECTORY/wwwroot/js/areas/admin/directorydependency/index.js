var InitApp = function(){
    var datatable = {
        areas: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/directorio-area/get".proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Area",
                        data: "name"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Anexo",
                        data: "annex"
                    },
                    {
                        title: "Responsable de Área",
                        data: "areaManager"
                    },
                    {
                        title: "Secretaria del Área",
                        data: "secretary"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var editUrl = `/admin/directorio-area/editar/${data.id}`.proto().parseURL();
                            var detailUrl = `/admin/directorio-area/detalle/${data.id}`.proto().parseURL();

                            var template = "";
                                //Edit
                                template += `<a href="${editUrl}" `;
                                template += "class='btn btn-info ";
                                template += "m-btn btn-sm m-btn--icon btn-edit' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Editar</span></span></a> ";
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
                datatable.areas.object = $("#data-table").DataTable(datatable.areas.options);              
            }
        }        
    };
    var search = {
        init: function () {
            $("#search").donetyping(function () {
                datatable.areas.object.ajax.reload();
            });
        }
    };
    return {
        init: function () {
            datatable.areas.init();
            search.init();
        }
    };
}();


$(function () {
    InitApp.init();
});