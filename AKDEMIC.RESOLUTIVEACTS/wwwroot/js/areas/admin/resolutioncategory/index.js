var index = function () {

    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: "/admin/categoria-resolucion/get".proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: "createdFormattedDate",
                    title: "Fec. Creación"
                },
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button  data-toggle='modal' data-target='#modal-edit' data-id='" + row.id + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-edit'><i class='la la-edit'></i></button>";
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        reloadTable: function () {
            datatable.object.ajax.reload();
        },
        events: {
            onEdit: function () {
                $("#category-datatable").on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    modal.edit.events.getData(id);
                });
            },
            onDelete: function () {
                $("#category-datatable").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    console.log(id);
                    swal({
                        title: "¿Está seguro de eliminar el registro?",
                        text: "El calsificador será eliminado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-primary m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    url: ("/admin/categoria-resolucion/eliminar?id=" + id).proto().parseURL(),
                                    type: "POST",
                                    success: function (e) {
                                        datatable.reloadTable();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El registro ha sido eliminado satisfactoriamente.",
                                            confirmButtonText: "Hecho!"
                                        });
                                    },
                                    error: function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            },
            init: function () {
                this.onDelete();
                this.onEdit();
            }
        },
        searchForm: {
            object: $("#form_search"),
            events: {
                search: {
                    onChange: function () {
                        datatable.searchForm.object.find("[name='search']").doneTyping(function () {
                            datatable.reloadTable();
                        });
                    }
                },
                init: function () {
                    this.search.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            datatable.object = $("#category-datatable").DataTable(datatable.options);
            this.searchForm.init();
            this.events.init();
        }
    };

    var modal = {
        add: {
            object: $("#modal-add"),
            form: $("#form_add"),
            events: {
                validate: function () {
                    modal.add.form.validate({
                        rules: {
                            Name: {
                                required: true,
                                maxlength: 100
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    modal.add.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/admin/categoria-resolucion/nuevo",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            datatable.reloadTable();
                            modal.add.object.modal("hide");
                            swal({
                                type: "success",
                                title: "Completado",
                                confirmButtonClass: "btn btn-primary m-btn m-btn--custom",
                                text: "Clasificador creado satisfactoriamente.",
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
                            modal.add.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                onHidden: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        modal.add.form.trigger("reset");
                    });
                },
                init: function () {
                    this.validate();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        edit: {
            object: $("#modal-edit"),
            form: $("#form_edit"),
            events: {
                getData: function (sorterId) {
                    modal.edit.form.find("button[type='submit']").attr("disabled", true);
                    modal.edit.form.find("[name='Name']").val("").attr('disabled', true);
                    modal.edit.form.find("[name='Id']").val("").attr('disabled', true);

                    $.ajax({
                        url: "/admin/categoria-resolucion/get/" + sorterId,
                        type: "get"
                    })
                        .done(function (data) {
                            modal.edit.form.find("[name='Name']").val(data.name);
                            modal.edit.form.find("[name='Id']").val(data.id);

                            modal.edit.form.find("button[type='submit']").attr("disabled", false);
                            modal.edit.form.find("[name='Name']").attr('disabled', false);
                            modal.edit.form.find("[name='Id']").attr('disabled', false);
                        })
                        .fail(function (e) {
                            toastr.error("Error al obtener los datos del registro.", "Error!");
                        });
                },
                validate: function () {
                    modal.edit.form.validate({
                        rules: {
                            Name: {
                                required: true,
                                maxlength: 100
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modal.edit.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    modal.edit.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/admin/categoria-resolucion/editar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            datatable.reloadTable();
                            modal.edit.object.modal("hide");
                            swal({
                                type: "success",
                                title: "Completado",
                                confirmButtonClass: "btn btn-primary m-btn m-btn--custom",
                                text: "Clasificador editado satisfactoriamente.",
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
                            modal.edit.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                init: function () {
                    this.validate();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
            this.edit.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            modal.init();
        }
    };
}();

$(function () {
    index.init();
})