var index = function () {

    var datatable = {
        messages: {
            object: null,
            options: {
                ajax: {
                    url: `/postulante/mensajes-contactenos/get-datatable`,
                },
                columns: [
                    {
                        data: "createdAt",
                        title : "Fecha"
                    },
                    {
                        data: "email",
                        title : "Correo Electrónico"
                    },
                    {
                        data: "phoneNumber",
                        title : "Celular"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tpm = ``;
                            tpm += `<button type='button' data-object="${data.proto().encode()}" class="btn-details btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Ver</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onView: function () {
                    $("#data_table").on("click", ".btn-details", function () {
                        var data = $(this).data('object').proto().decode();

                        $("#message_view_modal").find("[name='Date']").val(data.createdAt);
                        $("#message_view_modal").find("[name='Email']").val(data.email);
                        $("#message_view_modal").find("[name='PhoneNumber']").val(data.phoneNumber);
                        $("#message_view_modal").find("[name='Description']").val(data.description);

                        $("#message_view_modal").modal("show");
                    })
                },
                init: function () {
                    this.onView();
                }
            },
            reload: function () {
                datatable.messages.object.ajax.reload();
            },
            init: function () {
                datatable.messages.events.init();
                datatable.messages.object = $("#data_table").DataTable(datatable.messages.options);
            }
        },
        init: function () {
            datatable.messages.init();
        }
    }

    var modal = {
        message: {
            object: $("#message_modal"),
            form: {
                object: $("#form_message").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);
                        modal.message.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: "/postulante/mensajes-contactenos/agregar",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.messages.reload();
                                modal.message.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Mensaje enviado satisfactoriamente.",
                                    confirmButtonText: "Aceptar"
                                })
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
                                modal.message.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            })
                    }
                })
            },
            add: {
                show: function () {
                    $("#add_message").on("click", function () {
                        modal.message.object.modal("show");
                    })
                },
                init: function () {
                    this.show();
                }
            },
            events: {
                onHidden: function () {
                    modal.message.object.on('hidden.bs.modal', function (e) {
                        modal.message.form.object.resetForm();
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.message.events.init();
                modal.message.add.init();
            }
        },
        init: function () {
            modal.message.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
        }
    };
}();

$(() => {
    index.init();
});