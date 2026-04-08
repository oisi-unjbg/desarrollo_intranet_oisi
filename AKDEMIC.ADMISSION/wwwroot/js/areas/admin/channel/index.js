var InitApp = function () {

    var datatable = {
        channels: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/canales/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Escuelas Profesionales",
                        data: null,
                        orderable: false,        
                        render: function (data) {
                            return `<button data-object="${data.proto().encode()}" class="btn btn-success m-btn btn-sm m-btn--icon m-btn--icon-only btn-careers"><i class="la la-eye"></i></button>`;
                        }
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
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-careers', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.career.load(object);
                });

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
                this.object.ajax.reload();
            }
        },
        careers: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/canales/carreras/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.id = $("#caId").val();
                    },

                },
                pageLength: 5,
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        width: "100px",
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-remove" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#career-table").DataTable(this.options);

                $('#career-table').on('click', '.btn-remove', function (e) {
                    var id = $(this).data("id");

                    swal({
                        title: "¿Está seguro?",
                        text: "El canal será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/admin/canales/carrera/remover",
                                type: "POST",
                                data: {
                                    channelId: $("#caId").val(),
                                    careerId: id
                                },
                                success: function () {
                                    datatable.careers.reload();
                                    datatable.channels.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });
            },
            load: function () {
                if (this.object == null) {
                    this.init();
                }
                else {
                    console.log("genero");
                    this.reload();
                }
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

                        datatable.channels.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-form-alert-txt").html(error.responseText);
                        else $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#create-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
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
                    mApp.block("#edit-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.channels.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-form-alert-txt").html(error.responseText);
                        else $("#edit-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#edit-form-alert-txt").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#edit-modal").modal("toggle");
                $("#eId").val(object.id);
                $("#eName").val(object.name);
            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El canal será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/canales/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.channels.reload();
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
        career: {
            object: $("#career-form").validate({
                submitHandler: function (e) {
                    mApp.block("#career-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        form.career.clear();

                        datatable.careers.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#career-form-alert-txt").html(error.responseText);
                        else $("#career-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#career-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#career-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#career-modal").modal("toggle");
                $("#caId").val(object.id);
                $("#caName").val(object.name);
                datatable.careers.load();
            },
            clear: function () {
                //form.career.object.resetForm();
                $("#career-select").val(null).trigger("change");
            }
        },
    };

    var select = {
        careers: {
            init: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#career-select").select2({
                        placeholder: "Seleccione una Escuela",
                        data: result.items,
                        dropdownParent: $("#career-modal")
                    });
                });
            }
        },
        init: function () {
            this.careers.init();
        }
    };
    return {
        init: function () {
            datatable.channels.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});