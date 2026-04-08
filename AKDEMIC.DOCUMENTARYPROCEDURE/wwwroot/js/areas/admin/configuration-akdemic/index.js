var ConfigurationManagement = function () {

    var form = {
        configuration: {
            init: function () {
                $("#configForm").validate({
                    submitHandler: function (e) {
                        swal({
                            title: "Confirmacíon de cambios",
                            text: "Se actualizaran las variables del sistema. Esto afectará de manera inmediata a las funcionalidades relacionadas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                mApp.block("#configForm");
                                $.ajax({
                                    url: '/admin/configuracion-akdemic/actualizar',
                                    type: "POST",
                                    data: $(e).serialize()
                                }).done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    setTimeout(function () { location.reload() }, 1000);
                                }).fail(function (error) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }).always(function () {
                                    mApp.unblock("#configForm");
                                });
                            }
                        });
                    }
                });
            }
        }

    };

    return {
        load: function () {
            form.configuration.init();
        }
    };

}();

$(function () {
    ConfigurationManagement.load();
});

