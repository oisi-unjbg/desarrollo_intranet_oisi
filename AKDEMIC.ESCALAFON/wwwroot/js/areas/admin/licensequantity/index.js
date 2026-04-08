var licensequantity = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admin/cantidad-licencias/get",
                type: "GET"
            },
            columns: [
                {
                    data: "year",
                    title: "Año"
                },
                {
                    data: "quantity",
                    title : "Cantidad Máxima"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tpm = "";
                        tpm += "<button data-id='" + row.id + "' title='Editar' class='btn btn-primary btn-sm m-btn--icon btn-edit'><i class='la la-edit'></i></button>";
                        return tpm;
                    }
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        events: {
            onEdit: function () {
                $("#main_datatable").on("click", '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.getData(id);
                });
            },
            init: function () {
                this.onEdit();
            }
        },
        init: function () {
            datatable.object = $("#main_datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    }

    var modal = {
        add: {
            object: $("#new_entity"),
            form: $("#form_new_entity"),
            events: {
                onHidden: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        modal.add.form.find("[name='Year']").val("");
                        modal.add.form.find("[name='Quantity']").val("");
                    });
                },
                validate: function () {
                    modal.add.form.validate({
                        rules: {
                            Year: {
                                required: true,
                                number: true,
                                range: [1900, 3000]
                            },
                            Quantity: {
                                required: true,
                                number: true,
                                range: [0, 100]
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
                        url: "/admin/cantidad-licencias/nuevo",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            datatable.reload();
                            modal.add.object.modal("hide");
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Registro guardado satisfactoriamente.",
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
            object: $("#edit_entity"),
            form: $("#form_edit_entity"),
            events: {
                validate: function () {
                    modal.edit.form.validate({
                        rules: {
                            Quantity: {
                                required: true,
                                number: true,
                                range: [0, 100]
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.edit.events.submit(formElement);
                        }
                    });
                },
                onHidden: function () {
                    modal.edit.object.on('hidden.bs.modal', function (e) {
                        modal.edit.form.find("[name='Year']").attr("disabled", true);
                        modal.edit.form.find("button[type='submit']").attr("disabled", true);
                        modal.edit.form.find("[name='Quantity']").val("");
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    modal.edit.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/admin/cantidad-licencias/editar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function () {
                            datatable.reload();
                            modal.edit.object.modal("hide");
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Registro editado satisfactoriamente.",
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
                    this.onHidden();
                }
            },
            getData: function (id) {
                modal.edit.object.modal("show");
                $.ajax({
                    url: "/admin/cantidad-licencias/detalle?id=" + id,
                    type: "GET"
                })
                    .done(function (e) {
                        modal.edit.form.find("[name='Id']").val(e.id);
                        modal.edit.form.find("[name='Quantity']").val(e.quantity);
                        modal.edit.form.find("[name='Year']").val(e.year);
                        modal.edit.form.find("[name='Year']").attr("disabled", false);
                        modal.edit.form.find("[name='Quantity']").attr("disabled", false);
                        modal.edit.form.find("button[type='submit']").attr("disabled", false);
                    })
                    .fail(function (e) {
                        toastr.error("No se encontro el registro", "Error!");
                    });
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
    }
}();

$(() => {
    licensequantity.init();
});
