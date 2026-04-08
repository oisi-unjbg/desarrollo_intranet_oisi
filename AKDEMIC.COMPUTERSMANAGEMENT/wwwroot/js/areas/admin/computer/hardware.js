var InitApp = function () {
    var computerId = $("#Id").val();
    var datatable = {
        hardwares: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/computadoras/${computerId}/hardware/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Tipo",
                        data: "hardwareType"
                    },
                    {
                        title: "Marca",
                        data: "brand"
                    },
                    {
                        title: "Modelo",
                        data: "model"
                    },
                    {
                        title: "Estado",
                        data: "state"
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
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.show(id);
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    modal.delete(id);
                });
            }
        },
        init: function () {
            this.hardwares.init();
        }
    };
    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.hardwares.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                modal.create.object.resetForm();
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (form, e) {
                    $("#btnEdit").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.hardwares.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/computadoras/hardware/${id}/get`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=HardwareId]").val(result.hardwareId);
                    $("#edit-form input[name=Model]").val(result.model);
                    $("#edit-form input[name=Brand]").val(result.brand);
                    $("#edit-form textarea[name=Description]").val(result.description);
                    $("#edit-form select[name=HardwareTypeId]").val(result.hardwareTypeId).trigger("change");
                    $("#edit-form select[name=StateId]").val(result.stateId).trigger("change");
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                $("#btnEdit").removeLoader();
                modal.edit.load(id);
                $("#editModal").modal("toggle");
            },
            clear: function () {
                modal.edit.object.resetForm();
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El hardware del equipo será eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/computadoras/hardware/delete").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El hardware ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.hardwares.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El hardware presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        init: function () {
            this.create.events();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.hardwares.reload();
            });
        }
    };
    var select2 = {
        init: function () {
            this.states.init();
            this.hardwareTypes.init();
        },
        states: {
            init: function () {          
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/estados-computadoras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addState").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editState").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        },
        hardwareTypes: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/hardwares/tipos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addHardwareType").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editHardwareType").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        }
    };
    var events = {
        init: function () {
            $("#addHardware").on('click', function () {
                modal.create.show();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            events.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})