InitApp = function () {
    var deleteJobOffer = function () {
       
    };
    var offers = {
        init: function () {
            mApp.block("#joboffer-list");

            $.ajax({
                url: "/empresa/ofertas-laborales/get".proto().parseURL()
            }).done(function (data) {
                $("#joboffer-list").html(data);
                $(".btn-delete-joboffer-action").on('click', function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La oferta laboral será eliminada permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/empresa/ofertas-laborales/eliminar-oferta-laboral/${aid}`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: aid
                                },
                                success: function () {
                                    offers.init();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });
                $("#joboffer-list .checkbox-status").change(function () {
                    var id = $(this).data("id");

                    $.ajax({
                        url: `/empresa/ofertas-laborales/cambiar-estado/${id}`.proto().parseURL(),
                        type: "POST"
                    }).done(function (data) {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {

                    });
                });
                deleteJobOffer();
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#joboffer-list");
            });

        }
    };

    return {
        init: function () {
           
            offers.init();
        }
    };
}();

$(function () {
    InitApp.init();
});