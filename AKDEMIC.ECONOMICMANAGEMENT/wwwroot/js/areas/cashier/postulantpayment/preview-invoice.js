var InitApp = function () {
    var modal = {
        reciptFile: {
            load: function (id) {
                $("#fileData").attr('src', `/pagos/recibo/generar-pdf?id=${id}`);
                $("#file-modal").modal('show');
            },
            events: function () {
                $('#fileData').on('load', function (e) {
                    $("#fileContainerLoading").css('display', 'none');
                    $("#fileData").css('display', 'block');
                });

                $("#file-modal").on('hidden.bs.modal', function () {
                    window.location.href = "/pago-postulante";
                });
            },
            init: function () {
                this.events();
            }
        },
        init: function () {
            this.reciptFile.init();
        }
    };
    var initValues = {
        subtotal: $("#initSubTotal").val(),
        igv: $("#initIgv").val(),
        total: $("#initTotal").val()
    };
    var form = {
        init: function () {
            $("#invoice-form").validate({
                submitHandler: function (form, e) {
                    e.preventDefault();
                    $(".btn-submit").addLoader();
                    mApp.block($("#invoice-form"), {});

                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function (data) {
                        modal.reciptFile.load(data);
                    }).fail(function (error) {
                        if (error.responseJSON != null && error.responseJSON.isLink != null && error.responseJSON.isLink == true) {
                            window.location.href = error.responseJSON.url;
                        } else if (error.responseText != null && error.responseText != "") {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    }).always(function () {
                        mApp.unblock($("#invoice-form"));
                        $(".btn-submit").removeLoader();
                    });
                }
            });
        }
    };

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

            $('#IsPartialPayment').change(function () {
                if ($(this).is(':checked')) {
                    $("#totalAmount").prop("disabled", false);
                } else {
                    //restart values
                    $("#subTotalAmount").val(initValues.subtotal);
                    $("#igvTotalAmount").val(initValues.igv);
                    $("#totalAmount").val(initValues.total);

                    $("#totalAmount").prop("disabled", true);
                }
            });

            $("#totalAmount").on('input', function () {
                var total = $("#totalAmount").val();
                if (total == "" || total == "undefined") {
                    total = 0;
                }
                var parsedTotal = parseFloat(total);
                var subtotal = (parsedTotal / 1.18);
                subtotal = Math.round((subtotal + Number.EPSILON) * 100) / 100;
                var igv = parsedTotal - subtotal;
                igv = Math.round((igv + Number.EPSILON) * 100) / 100;
                $("#subTotalAmount").val(subtotal.toFixed(2));
                $("#igvTotalAmount").val(igv.toFixed(2));
            })

            $(".edit-payment-value").change(function () {
                var total = 0;
                var totalTaxed = 0;
                var totalNotTaxed = 0;

                $(".edit-payment-value").each(function () {
                    total += +$(this).val();

                    var isTaxed = $(this).data("taxed") == "true" || $(this).data("taxed") == "True";
                    if (isTaxed) totalTaxed += +$(this).val();
                    else totalNotTaxed += +$(this).val();
                });

                var parsedTotal = parseFloat(total);
                var parsedTotalTaxed = parseFloat(totalTaxed);
                var parsedTotalNotTaxed = parseFloat(totalNotTaxed);

                var subtotal = (parsedTotalTaxed / 1.18) + parsedTotalNotTaxed;
                subtotal = Math.round((subtotal + Number.EPSILON) * 100) / 100;
                var igv = parsedTotal - subtotal;
                igv = Math.round((igv + Number.EPSILON) * 100) / 100;

                subtotal = subtotal + parseFloat($("#discountAmount").val());
                console.log(total);

                $("#totalAmount").val(total.toFixed(2));
                $("#subTotalAmount").val(subtotal.toFixed(2));
                $("#igvTotalAmount").val(igv.toFixed(2));
            });
        }
    }

    var datepicker = {
        init: function () {
            //$("#voucher-date").datepicker({
            //    endDate: "0d"
            //}).on("changeDate", function (e) {
            //        $(this).valid();
            //    });;
        }
    };

    return {
        init: function () {
            modal.init();
            form.init();
            events.init();
            datepicker.init();
        }
    }
}();

$(function () {
    InitApp.init();
    document.getElementById("comment").focus();
});
