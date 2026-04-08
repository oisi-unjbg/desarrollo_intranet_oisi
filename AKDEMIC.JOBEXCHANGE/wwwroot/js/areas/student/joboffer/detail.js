var InitApp = function () {
    var actionButton = function () {
        $("#btn-download").on('click', function (e) {
            var $btn = $(this);
            var id = $btn.data('id');
            window.open(`/ofertas-laborales/descargar/${id}`.proto().parseURL(), '_blank');
        });
    };
    var events = {
        init: function () {
            $("#btnPostulation").click(function () {

                //Agregar Swal
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "Se postulará a la oferta laboral",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, Postular",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: ("/alumno/ofertas-laborales/aplicar").proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    swal({
                                        type: "success",
                                        title: "Postulación satisfactoria",
                                        text: "Se registró su postulación, en breve la empresa responderá.",
                                        confirmButtonText: "Excelente"
                                    }).then(window.location.href = window.location.href);
                                },
                                error: function (errormessage) {
                                    var msgError = "Ha sucedido un error al intentar postularte.";

                                    if (!(errormessage.responseText == 'undefined' || errormessage.responseText == '')) {
                                        msgError = errormessage.responseText;
                                    }
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: msgError
                                    });
                                }
                            });
                        });
                    },
                    allowOutsideClick: () => !swal.isLoading()
                });

            });

            $("#cancelApplication").click(function () {

                $("#cancelApplication").addLoader();

                var id = $(this).data("id");

                $.ajax({
                    url: "/alumno/ofertas-laborales/cancelar-postulacion".proto().parseURL(),
                    type: "POST",
                    data: {
                        id: id
                    },
                    success: function () {
                        swal("Postulación cancelada", "Se ha eliminado su postulación", "success");
                        window.location.href = window.location.href;
                    },
                    error: function (error) {
                        toastr.warning(error.responseText, _app.constants.toastr.title.warning);
                    },
                    complete: function () {
                        $("#cancelApplication").removeLoader();
                    }

                });
            });
        }
    };

    return {
        init: function () {
            events.init();
            actionButton();
        }
    };
}();

$(function () {
    InitApp.init();
});