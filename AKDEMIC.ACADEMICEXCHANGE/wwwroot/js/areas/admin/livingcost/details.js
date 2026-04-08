var index = function () {
    var form = {
        object: $("#form_edit_livingcost"),
        events: {
            getData: function () {
                mApp.block('#main_portlet2', {
                    state: 'primary',
                    message: 'Cargando Datos...'
                });

                $.ajax({
                    url: "/admin/costo-de-vida/detalles/get/" + $("#Id").val(),
                    type: "GET"
                })
                    .done(function (data) {
                        if (data !== "") {
                            form.object.find("[name='Description']").val(data.description);
                            $("#embed_pdf").attr("data", data.urlFile);
                        }
                    })
                    .fail(function (e) {

                    })
                    .always(function () {
                        mApp.unblock("#main_portlet2");
                    });
            },
            onSubmit: function () {
                $("#btn_submit_edit").click(function () {
                    form.object.submit();
                });
            },
            validate: function () {
                form.object.validate({
                    rules: {
                        Description: {
                            required: true,
                            maxlength: 350
                        }
                    },
                    submitHandler: function (formElement, e) {
                        form.events.submit(formElement);
                    }
                });
            },
            submit: function (formElement) {
                var formData = new FormData(formElement);
                $("#btn_submit_edit").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                $.ajax({
                    url: "/admin/costo-de-vida/editar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        toastr.success("Descripción editada satisfactoriamente", "Hecho!");
                    })
                    .fail(function () {
                        toastr.error("Error al editar la descripción", "Error!");
                    })
                    .always(function () {
                        $("#btn_submit_edit").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            },
            init: function () {
                this.getData();
                this.validate();
                this.onSubmit();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var modal = {
        edit: {
            object: $("#modal_edit_file"),
            form: $("#form_edit_file"),
            events: {
                onHidden: function () {
                    modal.edit.object.on('hidden.bs.modal', function (e) {
                        modal.edit.form.find("[name='DocumentFile']").val("");
                        modal.edit.form.find(".document-file-label").text("Seleccione un archivo");
                    });
                },
                validate: function () {
                    modal.edit.form.validate({
                        rules: {
                            DocumentFile: {
                                required: true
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
                        url: "/admin/costo-de-vida/editar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modal.edit.object.modal("hide");
                            $("#embed_pdf").attr("data", data);
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Documento editado satisfactoriamente.",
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
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.edit.init();
        }
    };

    return {
        init: function () {
            modal.init();
            form.init();
        }
    };
}();

$(function () {
    index.init();
});