var Inscription = function () {
    var select_form_init = function () {

        $("#DocumentType").select2({
            minimumResultsForSearch: -1
        });

        $.ajax({
            type: 'GET',
            url: '/inscripcion/obtener-periodos-admision'.proto().parseURL(),
        }).done(function (data) {
            $("#ApplicationTermId").select2({
                minimumResultsForSearch: -1,
                data: data
            });
            $("#ApplicationTermId").trigger('change');
        });


        $("#ApplicationTermId").on('change', function () {
            $("#AppTermAdmissionTypeId").empty();
            var applicationTermId = $(this).val();
            $.ajax({
                type: 'GET',
                url: `/inscripcion/obtener-modalidades-admision/${applicationTermId}`.proto().parseURL(),
            }).done(function (data) {
                $("#AppTermAdmissionTypeId").select2({
                    data: data,
                    minimumResultsForSearch: -1
                });
            });
        });
    };

    var form = function () {
        $("#form").validate({
            rules: {
                'Document': {
                    minlength: 8,
                    maxlength: 15,
                    required: true
                }
            },
            submitHandler: function (form) {
                var btn = $(form).find("button[type='submit']");
                btn.addLoader();

                form.submit();
                //var formData = new FormData();
                //formData.append("AppTermAdmissionTypeId", $("#AppTermAdmissionTypeId").val());
                //formData.append("Folder", $("#AdmissionFolder").val());
                //formData.append("Document", $("#Document").val());
                //formData.append("SecondaryEducationType", $('input[name="SecondaryEducationType"]:checked').val());

                //console.log(formData.getAll('SecondaryEducationType'));

                //var data = datatable.payments.object.rows().data().toArray();

                //for (var i = 0; i < data.length; i++) {
                //    formData.append(`Payments[${i}].Serie`, data[i].serie);
                //    formData.append(`Payments[${i}].Receipt`, data[i].receipt);
                //    formData.append(`Payments[${i}].Sequence`, data[i].sequence);
                //    formData.append(`Payments[${i}].Amount`, data[i].amount);
                //    formData.append(`Payments[${i}].PaymentDate`, data[i].date);
                //    formData.append(`Payments[${i}].PaymentType`, data[i].type);
                //}

                //console.log(formData.getAll('Payments[0]'));
                //console.log(formData.getAll('Payments[0].Sequence'));

                //$.ajax({
                //    data: formData,
                //    type: "POST",
                //    contentType: false,
                //    processData: false,
                //    url: $(form).attr("action")
                //})
                //    .done(function (data) {
                //        window.location.href = `/inscripcion/ficha-postulacion/${documentValue}/${appTermAdmissionTypeId}?folder=${folder}`.proto().parseURL();
                //    })
                //    .fail(function (e) {
                //        swal({
                //            title: "Error",
                //            text: e.responseText,
                //            type: "error",
                //            confirmButtonText: "Ok",
                //            confirmButtonClass: "btn btn-primary m-btn m-btcriptn--wide"
                //        }).then(function (isConfirm) {
                //            if (isConfirm.value) {
                //                btn.removeLoader();
                //            }
                //        });
                //    });
            }
        });
    };

    var select = {
        paymentplace: {
            init: function () {
                $(".select-place-payment").select2({
                    placeholder: "Lugar de pago",
                    minimumResultsForSearch: -1
                }).on("change", function () {
                    var type = $(this).val();
                    if (type == 1) {
                        $(".cash-section").hide();
                        $(".bank-section").show();
                        $("#add_payment_form #Serie").prop("required", false);
                        $("#add_payment_form #Receipt").prop("required", false);
                        $("#add_payment_form #Sequence").prop("required", true);
                    } else {
                        $(".cash-section").show();
                        $(".bank-section").hide();
                        $("#add_payment_form #Serie").prop("required", true);
                        $("#add_payment_form #Receipt").prop("required", true);
                        $("#add_payment_form #Sequence").prop("required", false);
                    }
                });
            }
        }
    };

    var modalform = {
        submit: function (form) {
            var formData = new FormData($(form).get(0));
            $("#add_payment_form input").attr("disabled", true);
            $("#add_payment_form select").attr("disabled", true);
            $(".btn-save-payment").addLoader();

            formData.append("SecondaryEducationType", $('input[name="SecondaryEducationType"]:checked').val());
            formData.append("AppTermAdmissionTypeId", $("#AppTermAdmissionTypeId").val());

            $.ajax({
                data: formData,
                type: "POST",
                contentType: false,
                processData: false,
                url: $(form).attr("action")
            })
                .always(function () {
                    $("#add_payment_form input").attr("disabled", false);
                    $("#add_payment_form select").attr("disabled", false);
                    $(".btn-save-payment").removeLoader();
                })
                .done(function (data) {
                    swal({
                        type: "success",
                        allowOutsideClick: false,
                        title: "Éxito",
                        text: "Pago guardado satisfactoriamente.",
                        confirmButtonText: "Aceptar"
                    }).then((result) => {
                        $("#PaidAmount").val("S/. " + data.amount);
                        $("#InvoiceId").val(data.id);
                        $("#PaymentType").val(data.paymentType)
                        $("#payment_modal").modal("hide");

                        $('.hidden-payment').remove();

                        var payments = datatable.payments.object.rows().data().toArray();

                        for (var i = 0; i < payments.length; i++) {
                            $("#form").append(`<input type='hidden' class='hidden-payment' name='Payments[${i}].Serie' value='${payments[i].serie}'>`);
                            $("#form").append(`<input type='hidden' class='hidden-payment' name='Payments[${i}].Receipt' value='${payments[i].receipt}'>`);
                            $("#form").append(`<input type='hidden' class='hidden-payment' name='Payments[${i}].Sequence' value='${payments[i].sequence}'>`);
                            $("#form").append(`<input type='hidden' class='hidden-payment' name='Payments[${i}].Amount' value='${payments[i].amount}'>`);
                            $("#form").append(`<input type='hidden' class='hidden-payment' name='Payments[${i}].PaymentDate' value='${payments[i].date}'>`);
                            $("#form").append(`<input type='hidden' class='hidden-payment' name='Payments[${i}].PaymentType' value='${payments[i].type}'>`);
                        }
                    });
                })
                .fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error al guardar pago.",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText,
                        confirmButtonText: "Aceptar"
                    });
                });
        },
        init: function () {
            $("#add_payment_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    modalform.submit(formElement);

                }
            });

            $("#btn-payment-modal").click(function () {
                $.ajax({
                    type: 'GET',
                    url: `/inscripcion/obtener-monto-pagar`.proto().parseURL(),
                    data: {
                        appTermAdmissionTypeId: $("#AppTermAdmissionTypeId").val(),
                        educationType: $('input[name="SecondaryEducationType"]:checked').val()
                    }
                }).done(function (data) {
                    $("#payment_modal_title").html(`Datos del pago - monto base: ${data}`);
                });
            });

            $('#payment_modal').on('hidden.bs.modal', function () {
                $("#payment_modal_title").html(`Datos del pago`);
            });
        }
    };

    var datepicker = {
        paymentdate: {
            init: function () {
                $(".datepicker-paymentdate").datepicker({
                    format: _app.constants.formats.datepicker,
                });
            }
        },
    };

    var datatable = {
        payments: {
            object: null,
            data: [],
            options: {
                serverSide: false,
                filter: false,
                paging: false,
                ordering: false,
                columns: [
                    {
                        title: "Tipo",
                        data: "type",
                        render: function (data, type, full, meta) {
                            var text = ""
                            switch (data) {
                                case '1': text = 'Banco'; break;
                                case '2': text = 'Caja'; break;
                                default: text = 'Banco'; break;
                            }

                            var html = `${text}` +
                                `<input name="Payments[${meta.row}].PaymentType" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Nro. Operación",
                        data: null,
                        render: function (data, type, full, meta) {
                            if (data.type == 1) {
                                var html = `${data.sequence}` +
                                    `<input name="Payments[${meta.row}].Sequence" hidden value="${data.sequence}"/>`;
                                return html;
                            }
                            else {
                                var html = `${data.serie}-${data.receipt}` +
                                    `<input name="Payments[${meta.row}].Serie" hidden value="${data.serie}"/>
                                    <input name="Payments[${meta.row}].Receipt" hidden value="${data.receipt}"/>`;
                                return html;
                            }
                        }
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        orderable: false,
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="Payments[${meta.row}].Amount" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Fecha",
                        data: 'date',
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="Payments[${meta.row}].PaymentDate" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, full, meta) {

                            var btn = `<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${meta.row}"><i class="la la-trash"></i></button>`;

                            return btn;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#payments-table").DataTable(this.options);

                $('#payments-table').on('click', '.btn-delete', function (e) {
                    datatable.payments.object.row($(this).parents('tr')).remove().draw();
                });
            },
            add: function (object) {
                var data = this.object.rows().data().toArray();
                var add = true;

                data.forEach(function (element) {
                    if (object.type == 1 && element.sequence === object.sequence && element.amount == object.amount) {
                        swal({
                            title: "Voucher ya existe",
                            text: "El voucher ingresado ya existe en la lista",
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        add = false;
                    }

                    if (object.type == 2 && element.serie === object.serie && element.receipt === object.receipt && element.amount == object.amount) {
                        swal({
                            title: "Voucher ya existe",
                            text: "El voucher ingresado ya existe en la lista",
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        add = false;
                    }
                });

                if (add) {
                    this.object.row.add(object).draw();
                }
            }
        },

    };

    var events = {
        init: function () {
            $("#btn-add-payment").click(function () {
                console.log("entro");
                var type = $(".select-place-payment").val();

                if (type == 1 && ($("#Sequence").val() == null || $("#Sequence").val() == "")) {
                    swal({
                        title: "Datos incompletos",
                        text: "Debe ingresar todos los datos del pago",
                        type: "error",
                        showCancelButton: false,
                        confirmButtonText: "Ok",
                        confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                    });
                    return false;
                }

                if (type == 2 && ($("#Serie").val() == null || $("#Serie").val() == ""
                    || $("#Receipt").val() == null || $("#Receipt").val() == "")) {
                    swal({
                        title: "Datos incompletos",
                        text: "Debe ingresar todos los datos del pago",
                        type: "error",
                        showCancelButton: false,
                        confirmButtonText: "Ok",
                        confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                    });
                    return false;
                }

                var serie = $("#Serie").val();
                serie = serie.trim();

                var receipt = $("#Receipt").val();
                receipt = receipt.trim();

                var sequence = $("#Sequence").val();
                sequence = sequence.trim();

                $.ajax({
                    type: 'GET',
                    url: `/inscripcion/validar-datos-pago`.proto().parseURL(),
                    data: {
                        PaymentType: $(".select-place-payment").val(),
                        Serie: serie,
                        Receipt: receipt,
                        Amount: $("#Amount").val(),
                        Sequence: sequence,
                        PaymentDate: $("#PaymentDate").val(),
                    }
                })
                    .done(function () {
                        var object = {
                            serie: serie,
                            receipt: receipt,
                            sequence: sequence,
                            amount: $("#Amount").val(),
                            date: $("#PaymentDate").val(),
                            type: $(".select-place-payment").val(),
                        };

                        datatable.payments.add(object);
                    })
                    .fail(function (error) {
                        swal({
                            title: "Error en el pago",
                            text: error.responseText,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        return false;
                    });
            });

            $('input[type=radio][name=SecondaryEducationType]').change(function () {
                $('#btn-payment-modal').prop('disabled', false);
            });
        }
    };

    return {
        init: function () {
            select_form_init();
            form();

            modalform.init();
            select.paymentplace.init();
            datepicker.paymentdate.init();

            datatable.payments.init();
            events.init();
        }
    };
}();

$(function () {
    Inscription.init();
});