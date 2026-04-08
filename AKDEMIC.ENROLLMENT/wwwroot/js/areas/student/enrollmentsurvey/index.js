var enrollmentsurvey = function () {
    var form = {
        object: $("#main_form"),
        validate: function () {
            form.object.validate({
                rules: {
                    HasComputerOrLaptop: {
                        required: true
                    },
                    HasSmartphone: {
                        required: true
                    },
                    HasInternet: {
                        required : true
                    },
                    InternetConnectionType: {
                        required :true
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var formData = new FormData(formElement);
                    form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/encuesta/enviar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            swal({
                                type: "success",
                                title: "Hecho!",
                                text: "Encuesta enviada con éxito.",
                                confirmButtonText: "Aceptar"
                            }).then(function (isConfirm) {
                                if (isConfirm) {
                                    window.location.href = "/";
                                };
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
                            form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light");
                        });
                }
            })
        },
        init: function () {
            form.validate();
        }
    };

    return {
        init: function () {
            $("#m_aside_left_offcanvas_toggle").addClass("invisible");
            form.init();
        }
    }
}();

$(() => {
    enrollmentsurvey.init();
});