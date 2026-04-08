var dina = function () {

    var form = {
        object: $("#dina_form"),
        validate: function () {
            form.object.validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var formData = new FormData(formElement);
                    form.object.find(":input").attr("disabled", true);
                    form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/educacion/usuarios/dina/actualizar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {

                            swal({
                                type: "success",
                                title: "Hecho!",
                                text: "La información ha sido actualizada con éxito.",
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
                            form.object.find(":input").attr("disabled", false);
                            form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                }
            })
        },
        init: function () {
            this.validate();
        }
    }

    var select = {
        init: function () {
            $("#ExperienceAsThesisSupportMember").select2({
                placeholder : "Seleccionar tipos"
            });
        }
    };

    return {
        init: function () {
            select.init();
            form.init();
        }
    }
}();

$(() => {
    dina.init();
})