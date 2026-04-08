var InitApp = function () {

    var datatable = {
        types: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/tipos-evaluaciones/get".proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button> ` +
                                `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.types.object = $("#data-table").DataTable(datatable.types.options);

                $('#data-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");

                    object = object.proto().decode();

                    form.edit.load(object);
                });

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                datatable.types.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#enrollment_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.types.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#enrollment_modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.edit.object.resetForm();
                $("#Special").prop("checked", false);
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#enrollment_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.types.reload();
                        form.edit.clear();
                    }).fail(function (e) {
                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#enrollment_modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#edit-modal").modal("toggle");

                $("#eId").val(object.id);

                $("#eName").val(object.name);
                if (object.enabled) {
                    $("#eEnabled").prop("checked", true);
                } else {
                    $("#eEnabled").prop("checked", false);
                }

            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El tipo de evaluación será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/tipos-evaluaciones/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.types.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function (e) {
                                toastr.error(e.responseText, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.types.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.types.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});