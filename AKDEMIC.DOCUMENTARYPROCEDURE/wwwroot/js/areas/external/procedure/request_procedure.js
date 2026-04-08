var index = function () {

    var form = {
        request: {
            object: $("#request_form").validate({
                submitHandler: function (formElements, e) {
                    e.preventDefault();
                    var formData = new FormData($(formElements)[0]);

                    $("#request_form").find(`button[type="submit"]`).addLoader();

                    mApp.block("#request_form", {
                        message: "Enviando formulario..."
                    });

                    $.ajax({
                        url: `/externo/tramites/iniciar-tramite`,
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).always(function () {
                        mApp.unblock("#request_form");
                        $("#request_form").find(`button[type="submit"]`).removeLoader();
                    }).done(function () {
                        swal({
                            type: "success",
                            title: "Hecho!",
                            text: "Trámite registrado correctamente",
                            confirmButtonText: "Aceptar",
                            closeOnClickOutside: false
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                window.location.href = `/externo/historial-tramites`;
                            }
                        });
                    }).fail(function (e) {
                        toastr.error(e.responseText, "Error al registrar el trámite.");
                    });
                }
            })
        }
    }

    var modal = {
        userImage: {
            object: $("#modal_user_image_modal"),
            cropper: null,
            events: {
                onAdd: function () {
                    $("#input_user_image").on("change", function () {

                        var files = this.files;

                        if (files.length > 0) {
                            modal.userImage.object.modal("show");
                            setTimeout(() => {
                                var reader = new FileReader();
                                reader.readAsDataURL(this.files[0]);

                                reader.onload = function (event) {
                                    var image = $('#current-img-offi')[0];
                                    var container = $('.cropper-container cropper-bg').prevObject;
                                    $("#upload-offi div").remove();

                                    modal.userImage.cropper = new Cropper(image);

                                    modal.userImage.cropper.destroy();
                                    modal.userImage.cropper.reset();
                                    modal.userImage.cropper.clear();
                                    container.remove();

                                    $('.preview').css({
                                        width: '100%',
                                        overflow: 'hidden',
                                        height: 300,
                                        maxWidth: 300,
                                        maxHeight: 300
                                    });

                                    $("#current-img-offi").attr("src", event.target.result);
                                    $("#cropper-hide").attr("src", event.target.result);

                                    modal.userImage.cropper = new Cropper(image, {
                                        dragMode: 'move',
                                        preview: '.preview',
                                        aspectRatio: 300 / 300,
                                        background: false,
                                        viewMode: 1,
                                        responsive: true,
                                        autoCrop: true
                                    });

                                    modal.userImage.cropper.reset();
                                    modal.userImage.cropper.clear();

                                    $("#btn_edit_user_image_cropper").removeClass("d-none");
                                    mApp.unblock("#container_modal_user");
                                }
                            }, 800);
                        }
                    });
                },
                onSaveImgCropped: function () {
                    $("#btn_save_cropper").on("click", function () {
                        var $btn = $(this);
                        $btn.addLoader();

                        var croppedimage = modal.userImage.cropper.getCroppedCanvas({ width: 300, height : 300 }).toDataURL("image/png");

                        $("#user_cropped_image_preview").attr("src", croppedimage);
                        $("#UserCroppedImage").val(croppedimage);
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        modal.userImage.object.modal("hide");
                        $btn.removeLoader();
                    })
                },
                onEditImageCropped: function () {
                    $("#btn_edit_user_image_cropper").on("click", function () {
                        modal.userImage.object.modal("show");
                        setTimeout(() => {
                            mApp.unblock("#container_modal_user");
                        }, 800);
                    })
                },
                onShown: function () {
                    modal.userImage.object.on('shown.bs.modal', function (e) {
                        mApp.block("#container_modal_user", {
                            message: "Cargando imagen..."
                        });
                    })
                },
                init: function () {
                    this.onAdd();
                    this.onEditImageCropped();
                    this.onSaveImgCropped();
                    this.onShown();
                }
            },
            init: function () {
                modal.userImage.events.init();
            }
        },
        paymentReceipt: {
            object: $("#modal_payment_receipt_detail"),
            form: {
                object: $("#form_payment_receipt_detail").validate({
                    submitHandler: function (formElement, event) {
                        event.preventDefault();
                        var formData = new FormData(formElement);

                        $("#form_payment_receipt_detail").find(":input").attr("disabled", true);

                        mApp.block("#form_payment_receipt_detail", {
                            message: "Validando datos..."
                        });

                        $.ajax({
                            url: `/pagos/validar-pago`,
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Recibo validado con éxito.",
                                    confirmButtonText: "Aceptar",
                                    allowOutsideClick: false
                                })
                                events.setPayment(e);
                                modal.paymentReceipt.object.modal("hide");
                            })
                            .fail(function (e) {
                                events.setPayment();
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                $("#form_payment_receipt_detail").find(":input").attr("disabled", false);
                                mApp.unblock("#form_payment_receipt_detail");
                            })
                    }
                })
            },
            init: function () {

            }
        },
        cashier_payment: {
            object: $("#modal_cashier_payments"),
            events: {
                onShow: function () {
                    modal.cashier_payment.object.on('show.bs.modal', function (e) {
                        datatable.cashier_payments.reload();
                    })
                },
                init: function () {
                    modal.cashier_payment.events.onShow();
                }
            },
            init: function () {
                modal.cashier_payment.events.init();
            }
        },
        init: function () {
            modal.userImage.init();
            modal.paymentReceipt.init();
            modal.cashier_payment.init();
        }
    }

    var datepicker = {
        init: function () {
            $(".input-datepicker").datepicker();
        }
    }

    var datatable = {
        cashier_payments: {
            object: null,
            options: {
                ajax: {
                    url: `/pagos/get-pagos-no-usados/datatable`,
                    type: "GET",
                    data: function (data) {
                        data.minAmount = $("#ConceptAmount").val()
                    }
                },
                columns: [
                    {
                        data: "paymentDate",
                        title: "Fec. Pago",
                        orderable: false
                    },
                    {
                        data: "description",
                        title: "Descripción",
                        orderable: false
                    },
                    {
                        data: "total",
                        title: "Monto Total",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button type='button' data-object='${data.proto().encode()}' class="btn btn-select-cashier-payment btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-check"></i><span>Seleccionar</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onSelect: function () {
                    $("#table_cashier_payments").on("click", ".btn-select-cashier-payment", function () {
                        var data = $(this).data("object").proto().decode();
                        events.setPayment(data);
                        modal.cashier_payment.object.modal("hide");
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Pago seleccionado con éxito.",
                            confirmButtonText: "Aceptar",
                            allowOutsideClick: false
                        });
                    });
                },
                init: function () {
                    datatable.cashier_payments.events.onSelect();
                }
            },
            reload: function () {
                datatable.cashier_payments.object.ajax.reload();
            },
            init: function () {
                datatable.cashier_payments.object = $("#table_cashier_payments").DataTable(datatable.cashier_payments.options);
                datatable.cashier_payments.events.init();
            }
        },
        init: function () {
            datatable.cashier_payments.init();
        }
    }

    var events = {
        setPayment: function (data) {
            var $input = $("#Payment_OperationCode");

            if (data != null) {
                $input.css("border", "2px solid #34bfa3");
                $input.val(data.operationCodeB);
                $("#Payment_Id").val(data.id);
            } else {
                $input.css("border", "");
                $input.val("");
                $("#Payment_Id").val("");
            }
        }
    }


    return {
        init: function () {
            modal.init();
            datepicker.init();
            datatable.init();

        }
    }
}();

$(() => {
    index.init();
})