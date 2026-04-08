var InitApp = function () {
    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/nutricion/alumnos/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: 'username',
                        title: 'Usuario'
                    },
                    {
                        data: 'fullname',
                        title: 'Nombres Completos',
                    },
                    {
                        data: 'email',
                        title: 'Correo electrónico'
                    },
                    {
                        data: 'career',
                        title: 'Escuela Profesional'
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            var template = "";
                            if (row.hasAttendedUserMedicalAppointment === false) {

                                template += ` <span style="width: 163px;" class="m-badge  m-badge--info m-badge--wide"> Sin fichas nutricionales</span>`;
                            }
                            else {
                                template += `<button data-id='${row.userId}' class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail" > <span><i class="la la-eye"></i><span> Ver Ficha Nutricional</span></span></button>`;
                                template += `  <button data-id="${row.userId}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete"<span><i class="la la-trash"> </i> </span> Eliminar </span></span></button>`;
                            }
                            return template;

                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-detail', function () {
                    var userId = $(this).data("id");
                    mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
                    location.href = `/nutricion/alumnos/ficha/${userId}`.proto().parseURL();
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var userId = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "Todos los datos relacionados de la ficha nutricional del estudiante serán eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminarlo",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/nutricion/alumnos/ficha-nutricional/eliminar/${userId}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                    datatable.users.reload();
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                                    datatable.users.reload();
                                }
                            });
                        }
                    });
                });
            }
        },
        init: function () {
            this.users.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.reload();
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
})

