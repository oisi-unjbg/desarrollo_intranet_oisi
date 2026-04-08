var ConfigurationManagement = function () {   

    var form = {
        configuration: {
            init: function () {
                $("#configForm").validate({
                    submitHandler: function (e) {
                        var formData = new FormData(e);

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
                                    url: '/admin/configuracion/actualizar',
                                    type: "POST",
                                    data: formData,
                                    contentType: false,
                                    processData: false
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

    var events = {
        onChangeProcedurePaymentType: function () {
            $('input[type=radio][name=ProcedurePaymentType]').change(function () {
                var value = this.value;
                if (value == 1) {
                    $("#ProcedurePreviousPaymentType").attr("disabled", false);
                    $("#div_previous_payment_type").removeClass("d-none");
                } else {
                    $("#ProcedurePreviousPaymentType").attr("disabled", true);
                    $("#div_previous_payment_type").addClass("d-none");
                }
            });
        },
        init: function () {
            this.onChangeProcedurePaymentType();
        }
    }

    var select = {
        init: function () {
            $("#ProcedurePreviousPaymentType").select2({
                placeholder: "Seleccionar una opción...",
                minimumResultsForSearch: -1,
                allowClear: true
            });

            $("#ProcedurePreviousPaymentType").val($("#ProcedurePreviousPaymentType_Value").val()).trigger("change");
        }
    }

    var timepicker = {
        init: function () {
            $(".time-picker").timepicker({ minuteStep: 5 });
                //.timepicker("setTime", "7:00 AM");
        }
    };

    return {
        load: function () {
            form.configuration.init();
            timepicker.init();
            select.init();
            events.init();
        }
    };

}();

$(function () {
    ConfigurationManagement.load();
});

