var InitApp = function () {
    var form = {

        init: function () {
            $("#invoice-form").validate({
                submitHandler: function (form) {
                    if ($("input[name=PaymentType]:checked").val() === 2) {
                        var count = VoucherTable.getCount();
                        if (count === 0) {
                            swal("No existen vouchers de pago", "Debe ingresar por lo menos un voucher de pago para generar el recibo", "error");
                            return;
                        }
                    }
                    form.submit();
                    $(":input").prop("disabled", true);
                    return;
                }
            });
        }
    };

    var excel = {
        init: function () {
            $("#btnExportExcel").click(function () {
                $.fileDownload(`/pagos/detalle/${$("#inputId").val()}/excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {

                            console.log("entro");
                        })
                            .fail(function () { alert('File download failed!'); })
                            .always(function () {
                                console.log("always");
                            });
            });
        }
    }
    var events = {

        init: function () {
            $("input[type=radio][name=PaymentType]").change(function () {
                if (this.value == 2) {
                    $("#m_datatable_vouchers").collapse("show");
                }
                else {
                    $("#m_datatable_vouchers").collapse("hide");
                }
            });
        }

    }

    return {
        init: function () {
            form.init();
            events.init();
            excel.init();
        }
    }
}();

$(function () {
    InitApp.init();
});

