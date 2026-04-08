
var InitApp = function () {
    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/beneficios/usuarios/datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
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
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        data: null,
                        orderable: false,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="${_app.sharedLocalizer.general.detail}"><i class="la la-eye"></i></button>
                            </div>`;
                        }
                    }
                ]
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    location.href = `/reportes/beneficios/usuario/${id}/detalle`.proto().parseURL();
                });
            }
        },
        init: function () {
            this.users.init();
        }
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.load();
            });
        }
    };
  
    return {
        init: function () {
            inputs.init();
            datatable.init();
        }
    };

}();

$(function () {
    InitApp.init();
});
