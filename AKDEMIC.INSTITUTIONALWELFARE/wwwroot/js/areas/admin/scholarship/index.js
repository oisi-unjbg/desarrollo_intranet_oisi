var index = function () {
    var datatable = {
        scholarship: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/becas/get",
                    type: "GET",
                    data: function (data) {
                        data.scholarshipTypeId = $("#scholarshipType").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "scholarshipType",
                        title: "Tipo de beca"
                    },
                    {
                        data: "applicationStart",
                        title: "Fec. Inicio solicitud"
                    },
                    {
                        data: "applicationEnd",
                        title: "Fec. Fin solicitud"
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            let template = "";
                            template += `<a href='/admin/becas/editar-beca/${row.id}' class='btn btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-edit'></i>Editar</span></a> `;
                            template += `<a href='/admin/becas/solicitudes/${row.id}' class='btn btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-eye'></i>Solicitudes</span></a> `;
                            template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button> ";
                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.scholarship.object.ajax.reload();
            },
            events: {
                onDelete: function () {
                    datatable.scholarship.object.on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La beca será eliminada permanentemente",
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
                                        url: `/admin/becas/eliminar-beca?scholarshipId=${id}`,
                                        type: "POST",
                                    })
                                        .done(function (e) {
                                            datatable.scholarship.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La beca ha sido eliminada con éxito",
                                                confirmButtonText: "Excelente"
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
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            init: function () {
                datatable.scholarship.object = $("#datatable").DataTable(datatable.scholarship.options);
                datatable.scholarship.events.init();
            }
        },
        init: function () {
            datatable.scholarship.init();
        }
    };

    var select = {
        scholarshipTypes: {
            load: function () {
                $.ajax({
                    url: "/get-tipos-beca",
                    type: "GEt"
                })
                    .done(function (e) {
                        $("#scholarshipType").select2({
                            data: e
                        });
                    })
            },
            events: {
                onChange: function () {
                    $("#scholarshipType").on("change", function () {
                        datatable.scholarship.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            select.scholarshipTypes.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.scholarship.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});