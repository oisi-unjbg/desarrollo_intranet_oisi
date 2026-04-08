var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                ajax: {
                    url: "/tesoreria/descuento-pagos/deudas/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.code = $("#code_user").val();
                    },
                    dataSrc: ""
                },
                //responsive: false,
                serverSide: false,
                columns: [
                    {
                        data: "type",
                        title: "Tipo",
                        //width: "100px",
                        render: function (data) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${data}</span>`;
                        }
                    },
                    {
                        data: "concept",
                        title: "Concepto"
                    },
                    {
                        data: "issueDate",
                        title: "Fecha emisión"
                    },
                    {
                        data: "totalamount",
                        title: "Monto Total",
                        //className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            if (data.discount > 0) {
                                return "Desc. aplicado";
                            }
                            return `<button class='btn btn-primary m-btn btn-sm m-btn--icon btn-discount' data-object="${data.proto().encode()}"><span><i class='la la-edit'></i><span>Aplicar desc.</span></span></button> `;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            load: function () {
                $("#empty-message").hide();
                $("#btn-new").show();
                $(".btn-enrollment").show();

                if (this.object != null) {
                    this.object.clear().draw();
                    this.object.ajax.reload();
                }
                else {
                    this.object = $("#data-table").DataTable(this.options);

                    $("#data-table").on("click", ".btn-discount", function () {
                        var object = $(this).data("object");
                        object = object.proto().decode();
                        form.discount.load(object);
                    });
                }

                //datatable.payments.options.data.source.read.url = `/tesoreria/exoneracion-pagos/usuario/${code}/get`.proto().parseURL();
                //datatable.payments.object = $("#data-table").mDatatable(datatable.payments.options);

                //$(".m-checkbox--all input").prop("disabled", true);

                //datatable.payments.object.on("m-datatable--on-check m-datatable--on-uncheck m-datatable--on-layout-updated", function (e) {
                //    $(".m-checkbox--all input").prop("disabled", true);
                //});

                //this.object.columns.adjust().draw();
            },
            reload: function () {
                this.object.ajax.reload();
            },
            destroy: function () {
                //if (datatable.payments.object !== undefined && $.trim($(".m-datatable").html()).length) datatable.payments.object.destroy();

                if (this.object != null) this.object.clear().draw();

                $("#empty-message").show();
                $("#btn-new").hide();
                $(".btn-enrollment").hide();
            }
        }
    };

    var searchInput = {
        validate: function () {
            var code = $("#code_user").val();

            if (code === "") {
                datatable.payments.destroy();
                $("#info-portlet").addClass("m--hide");
                swal("Debe ingresar un usuario", "Debe ingresar un código de usuario primero.", "warning");
                return;
            }

            mApp.blockPage();

            $.ajax({
                type: "GET",
                url: `/tesoreria/exoneracion-pagos/usuario/${code}/valida`.proto().parseURL()
            }).done(function (data) {
                $("#userId").val(data.id);
                datatable.payments.load(code);

                $("#info-portlet").removeClass("m--hide");
                $("#code").val(data.code);
                $("#fullname").val(data.name);
                $("#dni").val(data.dni);
            }).fail(function () {
                datatable.payments.destroy();
                $("#info-portlet").addClass("m--hide");
                swal("Usuario incorrecto", "El código de usuario ingresado no existe.", "error");
            }).always(function () {
                mApp.unblockPage();
            });
        },
        init: function () {
            $("#code_search").on("click", function () {
                searchInput.validate();
            });
            $("#code_user").on("keypress", function (e) {
                if (e.keyCode === 13) searchInput.validate();
            });
        }
    };

    var events = {
        init: function () {
            $("#discount-amount").on("input", function () {
                if ($(this).val() > $(this).attr('max') * 1) {
                    $(this).val($(this).attr('max'));
                }

                if ($(this).val() < 0) {
                    $(this).val(0);
                }

                var type = $("input[name='DiscountType']:checked").val();
                if (type == 1) {
                    var prevAmount = $("#prev-amount").val();
                    var discount = $("#discount-amount").val();
                    var newAmount = prevAmount - discount;
                    
                    $("#new-amount-text").text(newAmount.toFixed(2));
                }
                else {
                    var prevAmount = $("#prev-amount").val();
                    var discount = $("#discount-amount").val();

                    var newAmount = prevAmount - (prevAmount * discount / 100.0);

                    $("#new-amount-text").text(newAmount.toFixed(2));
                }
            });

            $('input[type=radio][name=DiscountType]').change(function () {

                $("#discount-amount").prop("disabled", false);
                $("#discount-amount").val(0);

                var prevAmount = $("#prev-amount").val();
                $("#new-amount-text").text(prevAmount);

                if (this.value == 1) {
                    $("#discount-amount").prop('max', prevAmount);
                }
                else if (this.value == 2) {
                    $("#discount-amount").prop('max', 100);
                }
            });

            $('#discount-modal').on('hidden.bs.modal', function () {
                form.discount.reset();
                $("#discount-alert").addClass("m--hide");
            })
        }
    };

    var select = {
        search: {
            init: function () {
                $("#user-select").select2({
                    dropdownParent: $("#users_modal"),
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        url: "/tesoreria/exoneracion-pagos/buscar".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true,
                        delay: 250
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                $("#btn-user").on("click", function () {
                    select.search.load();
                });
            },
            load: function () {
                var code = $("#user-select").val();

                if (code === "") {
                    swal("Seleccione un usuario", "Debe buscar y seleccionar un usuario primero", "warning");
                    return false;
                }
                $("#users_modal").modal("hide");

                $("#code_user").val(code);
                searchInput.validate();
            }
        }
    };

    var form = {
        discount: {
            object: $("#discount-form").validate({
                submitHandler: function (e) {
                    var formData = new FormData($(e)[0]);
                    mApp.block(".m-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#discount-alert").addClass("m--hide");
                            $("#discount-modal").modal("toggle");

                            datatable.payments.reload();
                            form.discount.reset();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null) $("#discount-alert-txt").html(error.responseText);
                            else $("#discount-alert-txt").html(_app.constants.toastr.message.error.task);
                            $("#discount-alert").removeClass("m--hide");
                        })
                        .always(function () {
                            mApp.unblock(".m-content");
                        });
                }
            }),
            reset: function () {
                form.discount.object.resetForm();
                $("#DiscountType1").prop('checked', false);
                $("#DiscountType2").prop('checked', false);

                $("#discount-amount").prop("disabled", true);
                $("#discount-amount").val(null);

            },
            load: function (object) {
                $("#paymentId").val(object.id);
                $("#concept-description").val(object.concept);
                $("#prev-amount").val(object.totalamount);

                $("#prev-amount-text").text(object.totalamount);
                $("#new-amount-text").text(object.totalamount);


                $("#discount-modal").modal("toggle");
            }
        }
    };

    return {
        init: function () {
            //datatable.payments.init();

            searchInput.init();
            events.init();

            select.search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});