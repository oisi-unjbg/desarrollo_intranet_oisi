var index = function () {

    var dataTable = {
        object: null,
        options: {
            ajax: {
                url: `/plan-contable/get`.proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.search = $("#name").val();
                },
            },
            orderable: [],
            columns: [
                {
                    data: "code",
                    title: "Código",
                },
                {
                    data: "name",
                    title: "Nombre",
                },
                {
                    data: null,
                    orderable: false,
                    title: "Opciones",
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button data-id='" + row.id + "' class='btn btn-primary btn-sm m-btn--icon btn-edit'><i class='la la-edit'></i></button>";
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                        return tmp;
                    }
                }
            ]
        },
        reloadTable: function () {
            dataTable.object.ajax.reload();
        },
        events: {
            onDelete: function () {
                $("#datatable").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará el registro seleccionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                    }).then(function (isConfirm) {
                        if (isConfirm.value) {
                            $.ajax({
                                type: "post",
                                url: "/plan-contable/eliminar?id=" + id
                            })
                                .done(function (data) {
                                    dataTable.reloadTable();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Cuenta contable eliminada satisfactoriamente.",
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
                        }
                    });
                });
            },
            onEdit: function () {
                $("#datatable").on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    modal.edit.events.getData(id);
                    modal.edit.events.show();
                });
            },
            init: function () {
                this.onEdit();
                this.onDelete();
            }
        },
        searchForm: {
            object: $("#form_search"),
            events: {
                name: {
                    onChange: function () {
                        dataTable.searchForm.object.find("#name").doneTyping(function () {
                            dataTable.reloadTable();
                        });
                    }
                },
                init: function () {
                    this.name.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            dataTable.events.init();
            dataTable.searchForm.init();
            dataTable.object = $("#datatable").DataTable(dataTable.options);
        }
    };

    var modal = {
        add: {
            object: $("#add_modal"),
            events: {
                validate: function () {
                    $("#add_form").validate({
                        rules: {
                            Name: {
                                required: true,
                                maxlength: 200
                            },
                            Code: {
                                required: true,
                                maxlength : 200
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.add.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: "/plan-contable/agregar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            $('#add_modal').modal('hide');
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Cuenta contable creada satisfactoriamente.",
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
                            dataTable.reloadTable();
                            modal.add.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });

                },
                onHide: function () {
                    $('#add_modal').on('hidden.bs.modal', function (e) {
                        $("#add_form").trigger("reset");
                    });
                },
                init: function () {
                    this.validate();
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        edit: {
            object: $("#edit_modal"),
            events: {
                validate: function () {
                    $("#edit_form").validate({
                        rules: {
                            Name: {
                                required: true,
                                maxlength: 200
                            },
                            Code: {
                                required: true,
                                maxlength : 200
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.edit.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.edit.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: "/plan-contable/editar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            $('#edit_modal').modal('hide');
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Cuenta contable editada satisfactoriamente.",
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
                            dataTable.reloadTable();
                            modal.edit.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                show: function () {
                    modal.edit.events.blockUI();
                    modal.edit.object.modal('show');
                },
                getData: function (id) {
                    modal.edit.object.find("[name='Id']").val(id);
                    $.ajax({
                        type: "get",
                        url: "/plan-contable/editar?id=" + id
                    })
                        .done(function (data) {
                            modal.edit.object.find("input[name='Name']").val(data.name);
                            modal.edit.object.find("input[name='Code']").val(data.code);
                            modal.edit.events.unBlockUI();
                        })
                },
                blockUI: function () {
                    modal.edit.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    modal.edit.object.find("input[name='Name']").attr("disabled", true);
                    modal.edit.object.find("input[name='Code']").attr("disabled", true);
                },
                unBlockUI: function () {
                    modal.edit.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    modal.edit.object.find("input[name='Name']").attr("disabled", false);
                    modal.edit.object.find("input[name='Code']").attr("disabled", false);
                },
                onHide: function () {
                    $('#edit_criterion_modal').on('hidden.bs.modal', function (e) {
                        modal.edit.object.find("input[name='Id']").val("");
                        modal.edit.object.find("input[name='Name']").val("");
                        modal.edit.object.find("input[name='Code']").val("");
                        $("#edit_criteron_form").trigger("reset");
                    });
                },
                init: function () {
                    this.onHide();
                    this.validate();
                }
            },
            init: function () {
                this.events.init();
            }
        },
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
                            url: "/plan-contable/subir-excel",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                dataTable.reloadTable();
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
            this.add.init();
            this.edit.init();
            this.importFile.init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            modal.init();
        }
    };
}();

$(function () {
    index.init();
});