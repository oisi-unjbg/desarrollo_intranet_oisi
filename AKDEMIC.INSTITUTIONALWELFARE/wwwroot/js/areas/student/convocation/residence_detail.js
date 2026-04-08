var InitApp = function () {

    var form = {
        object: $("#postulate_form").validate({
            submitHandler: function (formElement, e) {
                e.preventDefault();

                var formData = new FormData(formElement);

                $("#postulate_form").find(":input").attr("disabled", true);

                mApp.block("#postulate_form", {
                    message: "Guardando datos..."
                });

                $.ajax({
                    url: `/estudiante/convocatorias/postular`,
                    type: "post",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Datos guardados satisfactoriamente.",
                            confirmButtonText: "Aceptar",
                            allowOutsideClick: false
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                location.href = `/estudiante/convocatorias/residencia-estudiantil`;
                            }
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
                        $("#postulate_form").find(":input").attr("disabled", false);
                        mApp.unblock("#postulate_form");
                    });
            }
        })
    }

    return {
        init: function () {

        }
    }
}();

$(() => {
    InitApp.init();
})