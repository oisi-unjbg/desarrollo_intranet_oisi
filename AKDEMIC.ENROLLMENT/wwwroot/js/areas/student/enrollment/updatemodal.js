var InitApp2 = function () {
    var events = {
        init: function () {
            $("#formPersonal-information-update input[name='PhoneNumber']").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });
            $("#formPersonal-information-update input[name='PhoneNumber']").attr("maxlength", "9");
            $("#CurrentPasswordEye").on('click', function () {
                if ($("#CurrentPassword").attr('type') === 'password') {
                    //console.log("ISÄSS");
                    $("#CurrentPassword").attr('type', "text");
                } else {
                    $("#CurrentPassword").attr('type', "password");
                }
            });
        }
    };
    var modal = {
        validateform: function () {
            $("#formPersonal-information-update").validate({
                submitHandler: function (element, events) {
                    var formElements = element.elements;

                    if (formElements["NewPassword"].value !== formElements["RepeatPassword"].value) {
                        toastr.error("Las contraseñas deben ser iguales", "Error");
                        return;
                    }

                    $.ajax({
                        data: {
                            PhoneNumber: formElements["PhoneNumber"].value,
                            Email: formElements["Email"].value,
                            //CurrentPassword: formElements["CurrentPassword"].value,
                            //NewPassword: formElements["NewPassword"].value
                        },
                        type: element.method,
                        url: element.action,
                        beforeSend: function (jqXHR, settings) {
                            $(element).addLoader();
                        },
                        complete: function (jqXHR, textStatus) {
                            $(element).removeLoader();
                            window.location.href = "/";
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        },
                        success: function (data, textStatus, jqXHR) {
                            toastr.success("Se actualizaron los datos correctamente", _app.constants.toastr.title.success);
                        }
                    });
                }
            });
        },
        init: function () {
            $("#Update_modal").modal({
                backdrop: 'static',
                keyboard: false
            });
            $("#Update_modal").modal("show");
            modal.validateform();
        }
    }

    return {
        init: function () {
            modal.init();
            events.init();
        }
    }
}();

$(function () {
    if ($("#FirstTime").val() == "true" || $("#FirstTime").val() == "True") {
        InitApp2.init();
    }
});