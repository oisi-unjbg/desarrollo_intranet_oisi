var index = function () {

    var datatable = {
        externalUser: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/usuarios-externos/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.startDate = $("#start_createdat").val();
                        data.startDate = $("#end_createdat").val();
                    }
                },
                columns: [
                    {
                        data: "fullname",
                        title: "Nombre Completo"
                    },
                    {
                        data: "email",
                        title: "Correo Electrónico"
                    },
                    {
                        data: "document",
                        title: "Documento"
                    },
                    {
                        data: "phone",
                        title: "Teléfono"
                    },
                    {
                        data: "createdAt",
                        title: "Fecha de Registro"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/admin/usuarios-externos/editar/${row.id}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></a> `;
                            tpm += `<button data-id="${row.id}" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
            },
            events: {
                onDelete: function () {
                    $("#datatable_external_user").on("click",".btn-delete",function () {
                        var id = $(this).data("id");
                        swal({
                            type: "warning",
                            title: "Eliminará el registro seleccionado.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                $.ajax({
                                    type: "POST",
                                    url: "/admin/usuarios-externos/eliminar?id=" + id
                                })
                                    .done(function (data) {
                                        datatable.externalUser.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Criterio eliminado satisfactoriamente.",
                                            confirmButtonText: "Aceptar"
                                        });
                                    })
                                    .fail(function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    })
                            }
                        });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.externalUser.object.ajax.reload();
            },
            init: function () {
                datatable.externalUser.object = $("#datatable_external_user").DataTable(datatable.externalUser.options);
                datatable.externalUser.events.init();
            }
        },
        init: function () {
            datatable.externalUser.init();
        }
    }

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.externalUser.reload();
            })
        }
    }

    var datepicker = {
        init: function () {
            $("#start_createdat").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            }).
                on("change", function () {
                    datatable.externalUser.reload();
                })

            $("#end_createdat").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            })
                .on("change", function () {
                    datatable.externalUser.reload();
                })

        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            datepicker.init();
        }
    }
}();

$(() => {
    index.init();
})


