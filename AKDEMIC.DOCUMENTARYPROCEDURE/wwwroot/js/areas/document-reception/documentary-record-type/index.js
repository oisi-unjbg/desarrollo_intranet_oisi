
var documentaryRecordType = function () {

    var private = {
        objects: {}
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: ("/mesa-partes/tipos-expedientes/listar").proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { data: "code" },
            { data: "name" },
            {
                data: null,
                render: function (result) {

                    if (result.hasRelatedUserProcedures) {
                        return `<div class="table-options-section">
                                <button data-id="${result.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="Editar"><i class="la la-edit"></i></button>
                            </div>`;
                    }
                    return `<div class="table-options-section">
                                <button data-id="${result.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="Editar"><i class="la la-edit"></i></button> 
                                <button data-id="${result.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>
                            </div>`;
                }
            }
        ]
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };

    var form = {
        submit: {
            create: function (formElement) {
                $("#create-form input, select, .btn-submit").attr("disabled", true);
                mApp.block(".modal-content", { type: "loader", message: "Cargando" });

                var formElements = formElement.elements;

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Code: formElements["Code"].value,
                        Name: formElements["Name"].value
                    }
                })
                    .always(function () {
                        $("#create-form input, select, .btn-submit").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        private.objects["tbl-data"].draw();
                    })
                    .done(function () {
                        $("#create-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        var responseText = jqXHR.responseText;

                        if (responseText != "" && jqXHR.status == 400) {
                            toastr.error(responseText, _app.constants.toastr.title.error);
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
            },
            edit: function (formElement) {
                $("#edit-form input, select, .btn-submit").attr("disabled", true);
                mApp.block(".modal-content", { type: "loader", message: "Cargando" });

                var formElements = formElement.elements;

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Id: formElements["Id"].value,
                        Code: formElements["Code"].value,
                        Name: formElements["Name"].value
                    }
                })
                    .always(function () {
                        $("#edit-form input, select, .btn-submit").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        private.objects["tbl-data"].draw();
                    })
                    .done(function () {
                        $("#edit-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        var responseText = jqXHR.responseText;

                        if (responseText != "" && jqXHR.status == 400) {
                            toastr.error(responseText, _app.constants.toastr.title.error);
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
            }
        },
        load: {
            create: function () {
                $("#create-modal").modal("show");
                $("#create-modal").one("hidden.bs.modal", function () {
                    private.objects["create-form"].resetForm();
                });
            },
            edit: function (id) {
                mApp.block(".m-content", { type: "loader", message: "Cargando" });

                $.ajax({
                    type: "GET",
                    url: (`/mesa-partes/tipos-expedientes/${id}/detalle`).proto().parseURL()
                })
                    .always(function () {
                        mApp.unblock(".m-content");
                    })
                    .done(function (result) {
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Id"].value = result.id;
                        formElements["Code"].value = result.code;
                        formElements["Name"].value = result.name;

                        $("#edit-modal").modal("show");
                        $("#edit-modal").one("hidden.bs.modal", function () {
                            private.objects["edit-form"].resetForm();
                        });
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        }
    };

    var validate = {
        init: function () {
            this.create.init();
            this.edit.init();
        },
        create: {
            init: function () {
                private.objects["create-form"] = $("#create-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.create(formElement);
                    }
                });
            }
        },
        edit: {
            init: function () {
                private.objects["edit-form"] = $("#edit-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.edit(formElement);
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {
                    form.load.create();
                });

            private.objects["tbl-data"].on("click", ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    form.load.edit(id);
                });

            private.objects["tbl-data"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    type: "warning",
                    title: _app.constants.swal.title.delete,
                    showCancelButton: true,
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                    type: "POST",
                                url: (`/mesa-partes/tipos-expedientes/${id}/eliminar`).proto().parseURL()
                                })
                                .always(function () {
                                    swal.close();
                                    private.objects["tbl-data"].draw();
                                })
                                .done(function (result) {
                                    toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                })
                                .fail(function (jqXHR, textStatus, errorThrown) {
                                    var responseText = jqXHR.responseText;

                                    if (responseText != "" && jqXHR.status == 400) {
                                        toastr.error(responseText, _app.constants.toastr.title.error);
                                    } else {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    }
                                });
                        });
                    }
                });
            });
        }
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.init();
        }
    };

}();

$(function () {
    documentaryRecordType.init();
});
