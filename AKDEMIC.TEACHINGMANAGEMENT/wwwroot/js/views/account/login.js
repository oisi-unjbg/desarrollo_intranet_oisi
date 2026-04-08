var login = function () {
    var alert = {
        object: $(".validation-summary-valid li"),
        show: function (message, cleanPassword) {
            alert.object.text(message);
            alert.object.css("display", "block");
            if (cleanPassword) {
                $("#Password").val("");
            }
        },
        hide: function () {
            alert.object.text("");
            alert.object.css("display", "none");
        }
    }

    var form = {
        object: $("#main_form_login"),
        validate: function () {
            form.object.validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var $btn = $("#m_login_signin_submit");
                    $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    var formData = new FormData(formElement);

                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: formData,
                        //timeout: 25000,
                        contentType: false,
                        processData: false
                    })
                        .done(function (response) {
                            alert.hide();
                            window.location.href = response;
                        })
                        .fail(function (e) {
                            var message = "";
                            var cleanPassword = true;
                            switch (e.status) {
                                case 0:
                                    if (e.statusText == "timeout") {
                                        window.location.reload();
                                    }
                                    break;
                                case 500:
                                    message = "Ocurrió un error en el servidor.";
                                    break;
                                case 400:
                                    message = e.responseJSON.message;
                                    if (e.responseJSON.type === 1) {
                                        Swal.fire({
                                            type: 'error',
                                            title: 'Su usuario ha sido Bloqueado',
                                            text: e.responseJSON.reason
                                        });
                                    }
                                    else if (e.responseJSON.type === 2) {
                                        cleanPassword = false;
                                        modal.confirmEmailCode.show();
                                        break;
                                    }

                                    break;

                                default:
                                    message = "Error al intentar ingresar.";
                                    break;
                            }
                            alert.show(message, cleanPassword);
                            $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                }
            })
        },
        init: function () {
            this.validate();
        }
    }

    var modal = {
        confirmEmailCode: {
            object: $("#modal_confirmemail"),
            step: 1,
            form: {
                object: $("#form_confirmemail").validate({
                    rules: {
                        ConfirmEmail: {
                            equalTo: "#Email_"
                        }
                    },
                    messages: {
                        Email: {
                            required: "Este campo es requerido",
                            email: "Ingresar un correo válido",
                        },
                        ConfirmEmail: {
                            required: "Este campo es requerido",
                            email: "Ingresar un correo válido",
                            equalTo: "Los correos no son iguales"
                        }
                    },
                    submitHandler: function (formElement, e) {
                        var username = $("#UserName").val();
                        var formData = new FormData(formElement);
                        formData.append("UserName", username);
                        $("#form_confirmemail").find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            type: "POST",
                            url: $("#form_confirmemail").attr("action"),
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function () {
                                if (modal.confirmEmailCode.step == 1) {
                                    $("#confirmemail_email_container").addClass("d-none");
                                    $("#form_confirmemail").find("button[type='submit']").text("Confirmar Código");
                                    $("#emailconfirmationcode_container").removeClass("d-none");
                                    $("#form_confirmemail").attr("action", "/confirmar-correo/validar-codigo");
                                    modal.confirmEmailCode.step++;
                                } else {
                                    modal.confirmEmailCode.object.modal("hide");
                                    swal({
                                        type: "success",
                                        title: "Hecho!",
                                        text : "Celular confimardo satisfactoriamente.",
                                        //text: "Correo verificado satisfactoriamente.",
                                        confirmButtonText: "Aceptar",
                                        allowOutsideClick: false
                                    }).then(function (isConfirm) {
                                        if (isConfirm) {
                                            $("#main_form_login").submit();
                                        };
                                    });
                                }

                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.responseText
                                });
                            })
                            .always(function (e) {
                                $("#form_confirmemail").find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            })
                    }
                })
            },
            show: function () {
                modal.confirmEmailCode.object.modal({
                    backdrop: 'static',
                    keyboard: false
                })

                modal.confirmEmailCode.object.modal("show");
            },
            init: function () {

            }
        },
        init: function () {
            modal.confirmEmailCode.init();
        }
    }

    return {
        init: function () {
            form.init();
            modal.init();
        }
    }
}();

$(() => {
    login.init();
});