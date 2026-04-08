var Form = function () {
    var formValidate = null;
    var defaultSupportOffice = $("#DefaultSupportOfficeId").val();

    var select2 = {
        office: {
            init: function () {
                $.ajax({
                    url: ("/api/oficinas-de-apoyo/get").proto().parseURL()
                }).done(function (data) {
                    $(".select2-support-office").select2({
                        placeholder: "Oficinas de Soporte",
                        minimumInputLength: 0,
                        data: data.items
                    });
                    if (defaultSupportOffice) {
                        $(".select2-support-office").val(defaultSupportOffice).trigger("change");
                        defaultSupportOffice = null;
                    }
                });
            }
        }
    }

    var fileInputs = {
        init: function () {
            this.picture.init();
        },
        picture: {
            init: function () {
                $("#Picture").on("change",
                    function (e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;
                        // FileReader support
                        if (FileReader && files && files.length) {
                            var fr = new FileReader();
                            fr.onload = function () {
                                $("#current-picture").attr("src", fr.result);
                            }
                            fr.readAsDataURL(files[0]);
                        }
                            // Not supported
                        else {
                            console.log("File Reader not supported.");
                        }
                    });
            }
        }
    };

    var datepicker = {
        init: function () {
            this.birthDate.init();
        },
        birthDate: {
            init: function () {
                $("#BirthDate").datepicker("setEndDate", moment().format(_app.constants.formats.datepickerJsMoment));
            }
        }
    };
    var events = {
        init: function () {
            $("#Dni").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });

            $("#PhoneNumber").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });
        }
    };
    var form = {
        submit: function (form) {
            var formData = new FormData($(form).get(0));
            $("#edit-form input").attr("disabled", true);
            $("#edit-form select").attr("disabled", true);
            $("#btnSave").addLoader();
            $.ajax({
                data: formData,
                type: "POST",
                contentType: false,
                processData: false,
                url: $(form).attr("action")
            })
                .always(function () {
                    $("#edit-form input").attr("disabled", false);
                    $("#edit-form select").attr("disabled", false);
                    $("#btnSave").removeLoader();
                })
                .done(function (result) {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                })
                .fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#alert-text").html(e.responseText);
                    else $("#alert-text").html(_app.constants.toastr.message.error.task);
                    $("#m-form_alert").removeClass("m--hide").show();
                    mApp.scrollTop();
                });
        }
    };

    var validate = {
        init: function () {
            formValidate = $("#edit-form").validate({
                messages: {
                    PaternalSurname: {
                        pattern: "Por favor, el apellido solo debe contener letras."
                    },
                    MaternalSurname: {
                        pattern: "Por favor, el apellido solo debe contener letras."
                    }, PhoneNumber: {
                        pattern: "El campo no tiene el formato correcto (Ejemplo: 989419189 o 3255564 )"
                    },
                    Dni: {
                        pattern: "Por favor, el Dni solo debe contener números.",
                        maxlength: "Por favor, el Dni solo debe 8 contener dígitos.",
                        minlength: "Por favor, el Dni debe 8 contener dígitos.",
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            select2.office.init();
            validate.init();
            fileInputs.init();
            datepicker.init();
            events.init();
        }
    }
}();

$(function () {
    Form.init();
})