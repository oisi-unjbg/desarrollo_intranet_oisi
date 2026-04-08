var InitRoleManual = function () {
    var datatable = {
        manuals: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/configuracion/manuales/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = "";
                    }
                },
                columns: [
                    {
                        title: "Rol",
                        data: "role",
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "150px",
                        render: function (data) {
                            var url = `/descargar/${data.fileUrl}`.proto().parseURL();
                            var html = `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon" target="_blank"><span><i class="la la-file"></i><span> Descargar </span></span></a>`;
                            html += ` <button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>`;
                            html += ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            return html;
                                
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#manual-table").DataTable(this.options);

                $('#manual-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    form.edit.load(object);
                });

                $('#manual-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-manual-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-manual-modal .modal-content");
                    var formData = new FormData($(e)[0]);

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.manuals.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-manual-alert-text").html(error.responseText);
                        else $("#create-manual-alert-text").html(_app.constants.ajax.message.error);
                        $("#create-manual-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-manual-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        },
        edit: {
            object: $("#edit-manual-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-manual-modal .modal-content");
                    var formData = new FormData($(e)[0]);

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.manuals.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-manual-alert-text").html(error.responseText);
                        else $("#edit-manual-alert-text").html(_app.constants.ajax.message.error);
                        $("#edit-manual-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-manual-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                $("#EditManual_FileLink").attr("href", "#");
                form.edit.object.resetForm();
            },
            load: function (object) {
                $("#EditManual_Id").val(object.id);
                $("#EditManual_RoleId").val(object.roleId).trigger("change");
                var url = `/descargar/${object.fileUrl}`.proto().parseURL();
                $("#EditManual_FileLink").attr("href", url);

                $("#edit-manual-modal").modal("show");
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el manual seleccionado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/configuracion/manuales/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.manuals.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
    };

    var select = {
        roles: {
            init: function () {
                $.ajax({
                    url: `/roles/get`.proto().parseURL()
                }).done(function (data) {
                    $("#CreateManual_RoleId").select2({
                        data: data.items,
                        dropdownParent: $("#create-manual-modal")
                    });

                    $("#EditManual_RoleId").select2({
                        data: data.items,
                        dropdownParent: $("#edit-manual-modal")
                    });
                });
            }
        }
    };

    var events = {
        init: function () {
            $('#create-manual-modal').on('hidden.bs.modal', function () {
                form.create.clear();
                $(".m-alert").addClass("m--hide");
            });

            $('#edit-manual-modal').on('hidden.bs.modal', function () {
                form.edit.clear();
                $(".m-alert").addClass("m--hide");
            });
        }
    };

    return {
        init: function () {
            datatable.manuals.init();
            select.roles.init();
            events.init();
        }
    };
}();

$(function () {
    InitRoleManual.init();
});