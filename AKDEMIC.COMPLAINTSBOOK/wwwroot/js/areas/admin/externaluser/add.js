var add = function () {

    var form = {
        object: $("#form_new_user").validate({
            submitHandler: function (formElement, e) {
                e.preventDefault();
                mApp.block("#new__portlet", {
                    message : "Guardando datos..."
                    });

                var formData = new FormData($(formElement)[0]);

                $.ajax({
                    url: "/admin/usuarios-externos/agregar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Usuario Creado Satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                location.href = '/admin/usuarios-externos';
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
                        mApp.unblock("#new__portlet");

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
    add.init();
})