var InitApp = function () {
    var datatable = {
        sectionCodes: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/codigos-de-seccion/get`.proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "description"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                            //Edit
                            template += "<button ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                            //Delete
                            template += "<button ";
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ]
            }),
            events: function(){
                $('#data-table').on('click', '.btn-edit', function (e) {
                    var id = $(this).data('id');
                    formSectionCode.edit.show(id);
                });
                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data('id');
                    formSectionCode.delete(id);
                });
            },
            reload: function () {
                datatable.sectionCodes.object.ajax.reload();
            },
            init: function () {
                datatable.sectionCodes.object = $("#data-table").DataTable(datatable.sectionCodes.options);
                datatable.sectionCodes.events();
            }
        },
        init: function () {
            datatable.sectionCodes.init();
        }
    };
    var formSectionCode = {
        create: {
            object: $("#sectioncode-add-form").validate({
                submitHandler: function (e) {
                    $("#btn_add").addLoader();
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: {
                            description: $("#add_description").val(),
                            order: $("#add_order").val(),
                        }
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.sectionCodes.reload();
                        formSectionCode.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#sectioncode_add_msg_txt").html(error.responseText);
                        else $("#sectioncode_add_msg_txt").html(_app.constants.ajax.message.error);
                        $("#sectioncode_add_msg").removeClass("m--hide").show();
                    });
                }
            }),
            clear: function () {
                formSectionCode.create.object.resetForm();
                $("#btn_add").removeLoader();
            },
            show: function () {
                $("#sectioncode-add-modal").modal("toggle");
                $("#sectioncode-add-modal").one("hidden.bs.modal",
                    function (e) {
                        formSectionCode.create.clear();
                    });
            }
        },
        edit: {
            object: $("#sectioncode-edit-form").validate({
                submitHandler: function (e) {
                    $("#btn_edit").addLoader();
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: {
                            id: $("#edit_id").val(),
                            description: $("#edit_description").val(),
                            order: $("#edit_order").val(),
                        }
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.sectionCodes.reload();
                        formSectionCode.edit.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#sectioncode_edit_msg_txt").html(error.responseText);
                        else $("#sectioncode_edit_msg_txt").html(_app.constants.ajax.message.error);
                        $("#sectioncode_edit_msg").removeClass("m--hide").show();
                        $("#btn_edit").removeLoader();
                    });
                }
            }),
            clear: function () {
                formSectionCode.edit.object.resetForm();
                $("#btn_edit").removeLoader();
            },
            show: function (id) {
                formSectionCode.load(id);
                $("#sectioncode-edit-modal").modal("toggle");
                $("#sectioncode-edit-modal").one("hidden.bs.modal",
                    function (e) {
                        formSectionCode.edit.clear();
                    });
            }
        },
        load: function (id) {
            mApp.block("#sectioncode-edit-modal .modal-content", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: `/admin/codigos-de-seccion/${id}/get`.proto().parseURL()
            }).done(function (result) {
                $("#edit_id").val(result.id);
                $("#edit_description").val(result.description);
                $("#edit_order").val(result.order);

            }).always(function() {
                mApp.unblock("#sectioncode-edit-modal .modal-content");
            });
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El código de la sección será elimnado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/codigos-de-seccion/delete").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El código de sección ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.sectionCodes.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El código de sección tiene data relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        events: function(){
            $(".btn-add").on('click', function () {
                formSectionCode.create.show();
            });
        },
        init: function () {
            formSectionCode.events();
        }
    };
    return {
        init: function () {
            datatable.init();
            formSectionCode.init();
        }
    }
}();

$(function () {
    InitApp.init();
});