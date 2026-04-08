var InitApp = function () {

    var datatable = {
        centers: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/centros-costo/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },          
                columns: [
                    {
                        title: "Siglas",
                        data: "acronym"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Estado",
                        data: null,
                        render: function (data) {
                            if (data.isActive == "true" || data.isActive == "True" || data.isActive == true) {
                                return `<span class="m-badge m-badge--success m-badge--wide">Activo</span>`;
                            } else {
                                return `<span class="m-badge m-badge--warning m-badge--wide">Inactivo</span>`;
                            }
                           
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button> ` +
                                `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });

                $("#search").doneTyping(function () {
                    datatable.centers.reload();
                })
            },
            reload: function () {
               this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.centers.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-msg-txt").html(error.responseText);
                        else $("#create-msg-txt").html(_app.constants.ajax.message.error);

                        $("#create-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.centers.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-msg-text").html(error.responseText);
                        else $("#edit-msg-text").html(_app.constants.ajax.message.error);

                        $("#edit-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal  .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#edit-modal").modal("toggle");

                $("#eId").val(object.id);

                $("#eName").val(object.name);

                if (object.isActive) {
                    $("#eIsActive").prop("checked", true);
                } else {
                    $("#eIsActive").prop("checked", false);
                }
               

                $("#eAcronym").val(object.acronym);
            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El centro de costo será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/centros-costo/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.centers.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    };

    var modal = {
        importFile: {
            object: $("#modal_import_excel"),
            form: {
                object: $("#form_import_Excel"),
                validate: function () {
                    modal.importFile.form.object.validate({
                        rules: {
                            file: {
                                required: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.importFile.form.events.submit(formElement);
                        }
                    })
                },
                events: {
                    submit: function (formElement) {
                        var formData = new FormData($(formElement)[0]);
                        modal.importFile.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        $.ajax({
                            url: "/admin/centros-costo/subir-excel",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                datatable.centers.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Data importada exitosamente.",
                                    confirmButtonText: "Aceptar"
                                });
                                $("#modal_import_excel").modal("hide");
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
                                modal.importFile.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                },
                init: function () {
                    modal.importFile.form.validate();
                }
            },
            events: {
                show: function () {
                    $("#btn_import_excel").on("click", function () {
                        $("#modal_import_excel").modal("show");
                    })
                },
                onHidden: function () {
                    modal.importFile.object.on("hidden.bs.modal", function () {
                        modal.importFile.form.object[0].reset();
                        modal.importFile.form.object.find(".custom-file-label").text("");
                    })
                },
                init: function () {
                    this.onHidden();
                    this.show();
                }
            },
            init: function () {
                modal.importFile.form.init();
                modal.importFile.events.init();
            }
        },
        init: function () {
            modal.importFile.init();
        }
    }


    return {
        init: function () {
            datatable.centers.init();
            modal.init();
        }
    };
}();

$(function () {
    InitApp.init();
});