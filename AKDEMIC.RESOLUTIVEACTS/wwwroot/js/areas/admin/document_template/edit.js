var InitApp = function () {

    var summernote = {
        init: function () {
            $(".summernote").summernote({
                height: 1122.52,
            });
            $('.summernote').summernote('fontName', 'Arial');

            $('.note-frame').addClass('note-document');
            $('.note-editing-area').addClass('a4');
        }
    }

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {

                    mApp.block("#create-form", {
                        message: "Guardando información..."
                    });

                    $.ajax({
                        url: `/admin/plantillas-documentos/editar`,
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Plantilla editada satisfactoriamente.",
                            confirmButtonText: "Aceptar",
                            allowOutsideClick: false
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                location.href = `/admin/plantillas-documentos`;
                            }
                        });
                    }).fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    }).always(function () {
                        mApp.unblock("#create-form");
                    });
                }
            })
        }
    };

    return {
        init: function () {
            summernote.init();
        }
    }
}();

$(function () {
    InitApp.init();
});