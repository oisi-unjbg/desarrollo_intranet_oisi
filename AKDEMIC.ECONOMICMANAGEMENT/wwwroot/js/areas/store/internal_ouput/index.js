var index = function () {

    var datatable = {
        internalOuput: {
            object: null,
            options: {
                ajax: {
                    url: "/salida-almacen/get",
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "createdAt",
                        title: "Fec. Creación"
                    },
                    {
                        data: "dependency",
                        title: "Dependencia Destino"
                    },
                    {
                        data: "toUser",
                        title: "Usuario Destino"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/salida-almacen/detalles/${row.id}" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                            tpm += ` <button data-id="${row.id}" class="btn btn-delete btn-danger btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onDelete: function () {
                    $("#data-table").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            type: "warning",
                            title: "Eliminará el registro seleccionado.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        type: "POST",
                                        url: `/salida-almacen/eliminar/${id}`.proto().parseURL()
                                    })
                                        .done(function (data) {
                                            datatable.internalOuput.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado satisfactoriamente.",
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
                                        });
                                });
                            }
                        });
                    });
                },
                init: function () {
                    this.onDelete();
                }
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                datatable.internalOuput.object = $("#data-table").DataTable(datatable.internalOuput.options);
                datatable.internalOuput.events.init();
            }
        },
        init: function () {
            datatable.internalOuput.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.internalOuput.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});