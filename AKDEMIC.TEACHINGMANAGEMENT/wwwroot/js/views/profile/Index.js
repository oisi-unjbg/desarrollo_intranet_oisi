var personalInformation = (function () {

    var events = {
        init: function () {
            $("#CurrentPasswordEye").on('click', function () {                
                if ($("#CurrentPassword").attr('type') === 'password') {
                    console.log("ISÄSS");
                    $("#CurrentPassword").attr('type', "text");
                } else {
                     
                        $("#CurrentPassword").attr('type', "password"); 
                }
            });
        }       
    };

    var result = {
        ajax: {
            list: {},
            load: {
                update: function (element, events) {
                    var formElements = element.elements;
                    var $btn = $("#btn_personal_information");
                    personalInformation.ajax.list["personal-information-ajax-update"] = $.ajax({
                        data: {
                            PhoneNumber: formElements["PhoneNumber"].value,
                            Email: formElements["Email"].value
                        },
                        type: element.method,
                        url: element.action,
                        beforeSend: function (jqXHR, settings) {
                            $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            $(element).addLoader();
                        },
                        complete: function (jqXHR, textStatus) {
                            $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            $(element).removeLoader();
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        },
                        success: function (data, textStatus, jqXHR) {
                            toastr.success("Se actualizaron los datos correctamente", _app.constants.toastr.title.success);

                        }
                    });
                }

            }
        },
        validate: {
            list: {},
            load: {
                create: function () {
                    personalInformation.validate.list["persona-information-update"] = $("#formPersonal-information-update").validate({
                        submitHandler: function (form, event) {
                            personalInformation.ajax.load.update(form, event);
                        }
                    });
                    events.init();
                }
            },
            extra: {
                numbers_validations: function () {
                    $("#formPersonal-information-update input[name='PhoneNumber']").keypress(function (event) {
                        if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                            event.preventDefault();
                        }
                    }).on('paste', function (event) {
                        event.preventDefault();
                    });
                    $("#formPersonal-information-update input[name='PhoneNumber']").attr("maxlength", "9");
                }
            }
        }
    }
    return result;
}());

var changePassword = (function () {
    var result = {
        ajax: {
            list: {},
            load: {
                create: function (element, events) {
                    var formElements = element.elements;
                    if (formElements["NewPassword"].value !== formElements["RepeatPassword"].value) {
                        toastr.error("Las contraseñas deben ser iguales", "Error");
                        return;
                    }  

                    var $btn = $("#btn_change_password");

                    changePassword.ajax.list["form-password-ajax-change"] = $.ajax({
                        data: {
                            CurrentPassword: formElements["CurrentPassword"].value,
                            NewPassword: formElements["NewPassword"].value
                        },
                        type: element.method,
                        url: element.action,
                        beforeSend: function (jqXHR, settings) {
                            $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            $(element).addLoader();
                        },
                        complete: function (jqXHR, textStatus) {
                            $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            $(element).removeLoader();
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            toastr.error("No se pudo actualizar la contraseña", "Error");
                        },
                        success: function (data, textStatus, jqXHR) { 
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);

                        }
                    });
                }

            }
        },
        validate: {
            list: {},
            load: {
                create: function () {
                    changePassword.validate.list["form-password-change"] = $("#form-password-change").validate({                        
                        submitHandler: function (form, event) {
                            changePassword.ajax.load.create(form, event);
                        }


                    });
                }
            }
        }
    }
    return result;
}());

$(function () { 
    
    personalInformation.validate.load.create();
    personalInformation.validate.extra.numbers_validations();
    changePassword.validate.load.create();
});

