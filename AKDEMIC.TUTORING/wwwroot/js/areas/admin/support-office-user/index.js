var SupportOfficeUser = function () {

    var usersDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [[1, 'asc']],
        ajax: {
            url: "/admin/usuarios-de-oficina-de-apoyo/get".proto().parseURL(),
            data: function (d) {
                d.supportOfficeId = $("#support-office-filter").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.user.picture)
                        tmp += `<img src="${"/imagenes/" + row.user.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "user.fullName" },
            { title: "DNI", data: "user.dni" },
            { title: "Oficina de Soporte", data: "supportOffice.name" },
            { title: "Usuario", data: "user.userName" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.userId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                    tmp += `<button data-id="${row.userId}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };

    var datatable = {
        init: function () {
            if (usersDatatable === null) {
                usersDatatable = $(".support-office-users-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                usersDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            usersDatatable.on("click", ".btn-edit", function () {
                var id = $(this).data("id");
                location.href = `/admin/usuarios-de-oficina-de-apoyo/${id}/editar`.proto().parseURL();
            });

            usersDatatable.on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El usuario de oficina de soporte será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/usuarios-de-oficina-de-apoyo/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    usersDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El usuario de oficina de soporte ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar al usuario de oficina de soporte"
                                    });
                                }
                            });
                        });
                    }
                });
            });

        }
    };

    var select2 = {
        init: function () {
            this.offices.init();
        },
        offices: {
            init: function () {
                $.ajax({
                    url: "/api/oficinas-de-apoyo/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-support-office").select2({
                        data: result.items
                    });
                    $("#support-office-filter").on("change", function () {
                        datatable.init();
                    }).trigger("change");
                });
            }
        }
    }

    return {
        init: function () {
            search.init();
            datatable.init();
            select2.init();
        }
    }
}();

$(function () {
    SupportOfficeUser.init();
});