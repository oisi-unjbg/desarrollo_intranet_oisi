var InitApp = function () {
    var datatable = {
        paymentsToValidate: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/validar-pagos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "user",
                        title: "Usuario",
                        width: "80px"
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Monto",
                        data: "amount"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            
                            var template = "-";

                            if (data.hasPayments) {
                                template = `<button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-payments"><span><i class="la la-list"></i><span>Ver deudas</span></span></button>`;
                            }

                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                datatable.paymentsToValidate.object.on("click", ".btn-payments", function () {
                    var id = $(this).data("id");
                    $("#toValidateId").val(id);

                    datatable.userPayments.load();

                    $("#payments-modal").modal("toggle");
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        userPayments: {
            object: null,
            options: {
                //serverSide: false,
                paging: false,
                ordering: false,
              
                ajax: {
                    url: `/admin/validar-pagos/usuario-pagos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.toValidateId = $("#toValidateId").val();
                    },
                    complete: function (data) {
                        var result = data.responseJSON;
                        var totalAmount = 0;
                        $.each(result.data, function (i, v) {
                            totalAmount += v.amount;
                        })

                        $("#total_amount_user").text(`Monto Total : S/${totalAmount.toFixed(2)}`);
                    },
                },
                orderable: [],
                columns: [
                    {
                        title: "#",
                        //data: "id",
                        data: null,
                        render: function (data, type, row) {
                            if (type === 'display') {
                                return `<input type="checkbox" class="payment-check" name="payments[]" value="${data.id}" data-amount="${data.amount}">`;
                            }
                            return data.id;
                        },
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Monto",
                        data: "amount"
                    }
                ]
            },
            load: function (document) {

                $("#total_amount_user").text("");
                $("#select_all_user_payments_datatable").prop("checked", false);

                if (this.object != null) {
                    this.object.destroy();
                    $("#payments-total-amount").html("S/. 0.00");
                }
                this.object = $("#payments-table").DataTable(this.options);

                $('#payments-table').on('change', '.payment-check', function (e) {
                    var total = 0;

                    $(".payment-check").each(function () {
                        if (this.checked)
                            total += parseFloat($(this).data("amount"));
                    });

                    var parsedTotal = parseFloat(total);
                    var text = `S/. ${parsedTotal.toFixed(2)}`;
                    $("#payments-total-amount").html(text);
                });
            }
        },
    };

    var form = {
        payments: {
            init: function () {
                $("#payments-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#payments-form");

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.paymentsToValidate.reload();

                            $("#payments-modal").modal("toggle");
                        }).fail(function (error) {
                            console.log(error);
                            if (error.responseText !== null && error.responseText !== "") $("#payment-alert-txt").html(error.responseText);
                            else $("#payment-alert-txt").html(_app.constants.ajax.message.error);

                            $("#payment-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#payments-form");
                        });
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.paymentsToValidate.reload();
            });

            $("#select_all_user_payments_datatable").on("change", function () {
                if ($(this).is(":checked")) {
                    $("#payments-table").find(".payment-check").prop("checked", true).trigger("change");
                } else {
                    $("#payments-table").find(".payment-check").prop("checked", false).trigger("change");
                }
            })

            $("#btn-process-all").click(function () {
                swal({
                    title: "Procesar todos los pagos",
                    text: "Se realizará una validación de todos los pagos. En caso el monto total de las deudas coincida con el monto del pago estas serán pagadas automáticamente. Caso contrario, deberá procesarlo manualmente.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, procesar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/admin/validar-pagos/procesar-todos".proto().parseURL(),
                                type: "POST"
                            })
                                .done(function () {
                                    datatable.paymentsToValidate.reload();

                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Se procesaron los pagos satiisfactoriamente",
                                        confirmButtonText: "Excelente"
                                    });
                                })
                                .fail(function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Oucrrió un problema al procesar los pagos"
                                    });
                                });
                        });
                    }
                });
            });
        }
    }
    return {
        init: function () {
            datatable.paymentsToValidate.init();
            events.init();
            form.payments.init();
        }
    };
}();

$(function () {
    InitApp.init();
});