var index = function() {

    var datatable = {
        types: {
            object: null,
            options: {
                ajax: {
                    url: '/admin/tipos-beca/get',
                    type: "GET",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: 'name',
                        title: 'Nombre'
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            let template = "";
                            template += "<button data-id='" + row.id + "' class='btn btn-primary btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i>Editar</span></button> ";
                            template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.types.object.ajax.reload();
            },
            events: {
                onEdit: function () {
                    datatable.types.object.on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        modal.type.edit.show(id);
                    });
                },
                onDelete: function () {
                    datatable.types.object.on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            type: "warning",
                            title: "Eliminará el registro selecionado.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        type: "POST",
                                        url: `/admin/tipos-beca/eliminar?id=${id}`.proto().parseURL()
                                    })
                                        .done(function (data) {
                                            datatable.types.reload();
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
                    this.onEdit();
                    this.onDelete();
                }
            },
            init: function () {
                datatable.types.object = $("#datatable").DataTable(datatable.types.options);
                datatable.types.events.init();
            }
        },
        init: function () {
            datatable.types.init();
        }
    }


    var modal = {
        type: {
            object: $("#scholarship_type_modal"),
            form: {
                object: $("#scholarship_type_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.type.object.find(":input").attr("disabled", true);
                        modal.type.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: $("#scholarship_type_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                modal.type.object.modal('hide');
                                swal({
                                    type: "success",
                                    title: "Hecho!",
                                    text: "Tarea completada.",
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
                            .always(function () {
                                datatable.types.reload();
                                modal.type.object.find(":input").attr("disabled", false);
                                modal.type.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    modal.type.object.modal("show");
                    $("#scholarship_type_form").attr("action", '/admin/tipos-beca/agregar');
                }
            },
            edit: {
                show: function (id) {
                    modal.type.object.modal("show");
                    modal.type.events.get(id);
                    $("#scholarship_type_form").attr("action", '/admin/tipos-beca/editar');
                }
            },
            events: {
                onHidden: function () {
                    modal.type.object.on('hidden.bs.modal', function (e) {
                        modal.type.form.object.resetForm();
                    })
                },
                get: function (id) {
                    modal.type.object.find(":input").attr("disabled", true);
                    $.ajax({
                        url: `/admin/tipos-beca/get/${id}`,
                        type : "GET"
                    })
                        .done(function (e) {
                            modal.type.object.find("[name='Id']").val(e.id);
                            modal.type.object.find("[name='Name']").val(e.name);
                            modal.type.object.find(":input").attr("disabled", false);
                        })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            modal.type.init();
        }
    }

    var events = {
        onAddType: function () {
            $(".btn_add_type").on("click", function () {
                modal.type.add.show();
            })
        },
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.types.reload();
            });
        },
        init: function () {
            this.onAddType();
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            modal.init();
        }
    }
}();

$(() => {
    index.init();
});