var InitApp = function () {
    var switchInput = {
        init: function () {
            this.allowOnlinePayment.init();
        },
        allowOnlinePayment: {
            init: function () {
                $("#AllowOnlinePayment").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
    };

    var form = {
        init: function () {
            this.configuration.init();
        },
        configuration: {
            init: function () {
                $("#configForm").validate({
                    submitHandler: function (e) {
                        swal({
                            title: "Confirmacíon de cambios",
                            text: "Se actualizaran las variables del sistema. Esto afecttará de manera inmediata a las funcionalidades relacionadas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                mApp.block("#configForm");
                                $.ajax({
                                    url: $(e).attr("action"),
                                    type: "POST",
                                    data: $(e).serialize()
                                }).done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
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
        init: function () {
            switchInput.init();
            form.init();

        }
    };
}();

$(function () {
    InitApp.init();
});