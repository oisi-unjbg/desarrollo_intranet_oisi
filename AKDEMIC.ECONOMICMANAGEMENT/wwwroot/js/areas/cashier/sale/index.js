var InitApp = function () {

    var count = 0;

    var datatable = {
        concept: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/venta-rapida/conceptos/get".proto().parseURL(),
                data: function (data) {
                    data.search = $("#input-search-concept").val();
                },
                ordering: false,
                columns: [
                    {
                        data: "accounting"
                    },
                    { data: "description" },
                    {
                        data: null,
                        render: function (data) {
                            //"S/. " + 
                            return data.amount.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon add" title=""><i class="la la-plus"></i></button> 
                            </div>`;
                        }
                    }
                ]
            }),
            confirmation: function (id) {
                swal({
                    confirmButtonText: "Si",
                    cancelButtonText: "No",
                    showCancelButton: true,
                    title: "¿Desea agregar el concepto?",
                    text: "Se agregará el concepto seleccionado.",
                    type: "warning",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {

                            const row = $(this).closest("tr");
                            const rowId = id;

                            let fieldQuantity = $(row).find("> :nth-child(2) > input");
                            //let fieldPresentations = $(row).find("> :nth-child(3) > select");
                            let fieldUPrice = $(row).find("> :nth-child(3) > input");
                            //let fieldDiscount = $(row).find("> :nth-child(5) > input");
                            let fieldIndicator = $(row).find("> :nth-child(4)");

                            let quantity = $(fieldQuantity).val();
                            let unitaryPrice = $(fieldUPrice).val();
                            let indicator = $(fieldIndicator).text();

                            if (quantity.toString() === "" || !/^[0-9]+(\.\d+)?$/.test(quantity) || parseFloat(quantity) === 0.0) {
                                toastr.info("Ingresar cantidad.", "ADVERTENCIA");
                                $(fieldQuantity).select();
                                return;
                            }

                            let fieldName = $("#ctsf-table-invoicedetail select[data-select='product']");
                            let product = fieldName.select2('data');

                            $("#ctsf-table-invoicedetail select[data-select='product']").select2("destroy");

                            constants.arrays.details[rowId] = {
                                id: rowId,
                                productId: product[0].id,
                                name: product[0].text,
                                quantity: quantity,
                                unitaryPrice: unitaryPrice,
                                indicator: indicator
                            };

                            constants.functions.refreshDetails();
                        });
                    },
                    allowOutsideClick: () => !swal.isLoading()
                });
            },
            init: function () {
                datatable.concept.object = $("#concepts_table").DataTable(datatable.concept.options);

                //$("#input-search-concept").keydown(function () {
                //    datatable.concept.object.destroy();
                //    datatable.concept.object = $("#concepts_table").DataTable(datatable.concept.options);
                //});

                $("#input-search-concept").doneTyping(function () {
                    datatable.concept.object.ajax.reload();
                });

                $("#concepts_table")
                    .on("click", ".add", function () {
                        swal({
                            confirmButtonText: "Si",
                            cancelButtonText: "No",
                            showCancelButton: true,
                            title: "¿Desea agregar el concepto?",
                            text: "Se agregará el concepto seleccionado.",
                            type: "warning",
                            showLoaderOnConfirm: false,
                            preConfirm: () => {
                                return new Promise((resolve) => {

                                    const row = $(this).closest("tr");
                                    const id = $(this).data("id");
                                    const rowId = "-";

                                    //let fieldQuantity = $(row).find("> :nth-child(2) > input");
                                    //let fieldPresentations = $(row).find("> :nth-child(3) > select");
                                    let fieldUPrice = $(row).find("> :nth-child(3)");
                                    //let fieldDiscount = $(row).find("> :nth-child(5) > input");
                                    //let fieldIndicator = $(row).find("> :nth-child(4)");

                                    let quantity = $("#quantity").val();
                                    let unitaryPrice = $(fieldUPrice).html();
                                    let indicator = "GRAVADO";

                                    let fieldName = $(row).find("> :nth-child(2)").html();
                                    //let product = fieldName.select2('data');

                                    //$("#ctsf-table-invoicedetail select[data-select='product']").select2("destroy");

                                    constants.arrays.details[rowId] = {
                                        id: rowId,
                                        productId: id,
                                        name: fieldName,
                                        quantity: quantity,
                                        unitaryPrice: unitaryPrice,
                                        indicator: indicator
                                    };

                                    constants.functions.refreshDetails();

                                    swal.close();
                                    $("#concept-modal").modal("hide");
                                });
                            },
                            allowOutsideClick: () => !swal.isLoading()
                        });
                    });
            }
        },
        init: function () {
            datatable.concept.init();
            //$(".modal").on("shown.bs.modal",
            //    function () {
            //        datatable.concept.object.columns.adjust();
            //    });
        }
    };

    var select = {
        init: function () {
            select.create.concept();
            //select.edit.users();
            select.client();
        },
        ajax: {
            concept: {
                url: "/venta-rapida/conceptos".proto().parseURL(),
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
                cache: true
            },
            client: {
                url: "/venta-rapida/clientes".proto().parseURL(),
                dataType: "json",
                data: function (params) {
                    return {
                        term: params.term,
                        page: params.page,
                        typeOfMovement: $("#typeOfSale").val()
                    };
                },
                processResults: function (data, params) {
                    return {
                        results: data.items
                    };
                },
                cache: true
            }
        },
        create: {
            concept: function () {
                $("select[data-select='product']").select2({
                    width: "100%",
                    allowClear: false,
                    placeholder: "Buscar un producto...",
                    ajax: select.ajax.concept,
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                $("select[data-select='product']").on('select2:select', function (e) {
                    console.log("entro");
                    console.log($(this).val());

                    let row = $("#ctsf-table-invoicedetail select[data-select='product']").closest("tr");

                    // --------
                    // Fields of each product detail
                    // --------
                    let fieldQuantity = $(row).find("> :nth-child(2) > input");
                    //let fieldPresentations = $(row).find("> :nth-child(3) > select");
                    let fieldUPrice = $(row).find("> :nth-child(3) > input");
                    //let fieldDiscount = $(row).find("> :nth-child(5) > input");
                    let fieldIndicator = $(row).find("> :nth-child(4)");
                    let fieldIcons = $(row).find("> :nth-child(5)");

                    $.ajax({
                        type: "get",
                        url: `/venta-rapida/conceptos/detalle/${$(this).val()}`
                    }).done(function (data) {
                        console.log(data);

                        $(fieldQuantity).removeAttr("disabled");
                        $(fieldQuantity).val(1);

                        $(fieldUPrice).removeAttr("disabled");
                        $(fieldUPrice).val(parseFloat(data.amount).toFixed(2));

                        $(fieldIndicator).html('<span class="m-badge m-badge--brand m-badge--wide">GRAVADO</span>');

                        $(fieldIcons).find("a").removeClass("disabled");

                    }).fail(function (jqXhr) {
                        // --------
                        // Remove data, add disabled attribute to each input and show alert.
                        // --------
                        if (jqXhr.status === 400) {
                            toastr.info(jqXhr.responseText, "ADVERTENCIA");
                        }
                        else {
                            toastr.error(jqXhr.responseText, "ERROR");
                        }
                        $(fieldQuantity).attr("disabled", "disabled");
                        $(fieldQuantity).val(0);
                        //$(fieldPresentations).attr("disabled", "disabled");
                        //$(fieldPresentations).html("<option> -- </option>");

                        $(fieldUPrice).attr("disabled", "disabled");
                        $(fieldUPrice).val("");
                        //$(fieldDiscount).attr("disabled", "disabled");

                        $(fieldIndicator).html("--");
                        $(fieldIcons).find("a").addClass("disabled");
                    });
                });
            }
        },
        edit: {
            users: function () {
                $("#eUser").select2({
                    width: "100%",
                    dropdownParent: $("#editConcept"),
                    placeholder: "Buscar un usuario",
                    ajax: select.ajax.concept,
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3,
                    allowClear: true
                });
            }
        },
        client: function () {
            $("#rucBusinessName").select2({
                width: "100%",
                allowClear: false,
                placeholder: "Ingresar ruc o razón social",
                ajax: select.ajax.client,
                escapeMarkup: function (markup) {
                    return markup;
                },
                minimumInputLength: 3
            });
        }
    };

    var form = {
        create: {
            object: $("#createForm").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.create.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#cUser").html("");
            }
        },
        edit: {
            object: $("#editForm").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.edit.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);

                        $("#editAlert").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/conceptos/editar/${id}`.proto().parseURL(),
                    type: "GET",
                    dataType: "json"
                }).done(function (result) {
                    $("#eId").val(result.id);
                    $("#eDescription").val(result.description);
                    $("#eAccountingAccount").val(result.accounting);
                    $("#eAmount").val(result.amount);
                    $("#eUser").append(`<option value="${result.userId}" selected="selected">${result.userId}</option>`);

                    $("#editConcept").modal("toggle");
                }).fail(function (result) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            clear: function () {
                form.edit.object.resetForm();
                $("#eUser").html("");
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el concepto seleccionado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/conceptos/eliminar".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
        client: {
            object: $("#createClientForm").validate({
                rules: {
                    Name: { letterswithspace: true },
                    PatSurname: { letterswithspace: true },
                    MatSurname: { letterswithspace: true },
                    ContactPhone: { number: true },
                    ContactEmail: { email: true }
                },
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.client.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#client-alert-text").html(error.responseText);
                        else $("#client-alert-text").html(_app.constants.ajax.message.error);

                        $("#client-alert").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            clear: function () {
                form.client.object.resetForm();
            }
        },
        sale: {
            object: $("#invoice-form").validate({
                submitHandler: function (e) {

                    let details = $.map(constants.arrays.details, function (value) {
                        return [value];
                    });

                    if (details.length == 0) {
                        toastr.error("Debe ingresar por lo menos un concepto", _app.constants.toastr.title.error)
                        return false;
                    }

                    //if ($("input[name=PaymentType]:checked").val() == 2) {

                    //    if ($("#voucher").val() == null || $("#voucher").val() == ""
                    //        || $("#voucher-date").val() == null || $("#voucher-date").val() == ""
                    //        || $("#voucher-amount").val() == null || $("#voucher-amount").val() == "") {
                    //        swal("Debe completar datos del voucher", "Debe ingresar todos los datos del voucher de pago para generar el recibo", "error");
                    //        return;
                    //    }

                    //    if (parseFloat($("#totalAmount").val()) != parseFloat($("#voucher-amount").val())) {
                    //        swal("Monto de voucher incorrecto", "El monto del voucher no puede ser menor al monto a pagar", "error");
                    //        return;
                    //    }
                    //}

                    let paymentData = {
                        ClientId: $("#rucBusinessName").val(),
                        Details: JSON.stringify(details),
                        //PaymentType: $('input[name=PaymentType]:checked').val(),
                        //Voucher: $("#voucher").val(),
                        //VoucherDate: $("#voucher-date").val(),
                        //VoucherAmount: $("#voucher-amount").val(),
                        Comment: $("#comment").val(),
                        DocumentType: $("#typeOfSale").val()
                    };

                    $(".btn-submit").addLoader();
                    mApp.block($("#invoice-form"), {});

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: paymentData
                    }).done(function (data) {
                        swal({
                            title: '&Eacute;XITO',
                            text: "Documento facturado satisfactoriamente.",
                            type: 'success',
                            confirmButtonClass: 'btn btn-secondary',
                            cancelButtonClass: 'btn btn-success',
                            showCancelButton: true,
                            cancelButtonText: "Cerrar",
                            confirmButtonText: "Visualizar PDF",
                            allowOutsideClick: false,
                            allowEscapeKey: false,
                            preConfirm: function () {
                                return new Promise(function () {
                                    window.open("/venta-rapida/recibo/imprimir?id=" + data, "_blank");
                                    $(".swal2-actions button").removeAttr("disabled");
                                });
                            }
                        })
                            .then((result) => {
                                if (result.value) {
                                    window.location.href = "/venta-rapida";
                                } else {
                                    window.location.href = "/venta-rapida";
                                }
                            });

                    }).fail(function (error) {
                        toastr.error("Ocurrió un problema en el servidor", _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock($("#invoice-form"));
                        $(".btn-submit").removeLoader();
                    });
                }
            })
        }
    };

    var events = {
        concepts: {
            init: function () {
                events.concepts.add();
                events.concepts.delete();
            },
            add: function () {
                $("body").on("click", "a[data-documentdetail-action='create']", function () {
                    const row = $(this).closest("tr");
                    const rowId = $(row).attr("id");

                    let fieldQuantity = $(row).find("> :nth-child(2) > input");
                    //let fieldPresentations = $(row).find("> :nth-child(3) > select");
                    let fieldUPrice = $(row).find("> :nth-child(3) > input");
                    //let fieldDiscount = $(row).find("> :nth-child(5) > input");
                    let fieldIndicator = $(row).find("> :nth-child(4)");

                    let quantity = $(fieldQuantity).val();
                    let unitaryPrice = $(fieldUPrice).val();
                    let indicator = $(fieldIndicator).text();

                    if (quantity.toString() === "" || !/^[0-9]+(\.\d+)?$/.test(quantity) || parseFloat(quantity) === 0.0) {
                        toastr.info("Ingresar cantidad.", "ADVERTENCIA");
                        $(fieldQuantity).select();
                        return;
                    }

                    let fieldName = $("#ctsf-table-invoicedetail select[data-select='product']");
                    let product = fieldName.select2('data');

                    $("#ctsf-table-invoicedetail select[data-select='product']").select2("destroy");

                    constants.arrays.details[rowId] = {
                        id: rowId,
                        productId: product[0].id,
                        name: product[0].text,
                        quantity: quantity,
                        unitaryPrice: unitaryPrice,
                        indicator: indicator
                    };

                    constants.functions.refreshDetails();
                });
            },
            delete: function () {
                $("body").on("click", "a[data-documentdetail-action='delete']", function () {
                    const rowId = $(this).closest("tr").data("id");

                    swal({
                        title: "¿Está seguro?",
                        text: "Se eliminará el detalle seleccionado",
                        confirmButtonText: "Eliminarlo",
                        //confirmButtonClass: "Cancelar",
                        type: "warning",
                        showCancelButton: true,
                        cancelButtonText: "Cancelar",
                        //cancelButtonClass: "btn btn-secondary m-btn m-btn--pill m-btn--icon"
                    }).then((result) => {
                        if (result.value) {
                            delete constants.arrays.details[rowId];
                            constants.functions.refreshDetails();
                        }
                    });
                });
            }
        },
        typeofsale: {
            getuserserie: function () {
                var selectVal = $("#typeOfSale").val();
                if (selectVal !== "") {
                    $.ajax({
                        type: "get",
                        url: "/venta-rapida/serie/get",
                        data: {
                            type: selectVal
                        }
                    }).done((data) => {
                        $("#ctsf-serialnumbertext").text(data);
                        $("#newmember-modaltrigger").removeClass("disabled");
                    }).fail((error) => {
                        if (error.responseText !== null && error.responseText !== "")
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        else
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);

                        $("#typeOfSale").val("");
                        $("#newmember-modaltrigger").addClass("disabled");
                    });
                } else {
                    $("#ctsf-serialnumbertext").text(" --- ");
                    $("#newmember-modaltrigger").addClass("disabled");
                }
            },
            default: function () {
                $("#typeOfSale").val("3");
                events.typeofsale.getuserserie();
            },
            init: function () {
                events.typeofsale.default();
                $("#typeOfSale").change(function () {
                    events.typeofsale.getuserserie();
                    $("#rucBusinessName").val("").trigger("change");
                });
            }
        },
        init: function () {
            events.typeofsale.init();

            $("#rucBusinessName").on("select2:close", function (e) {
                $(this).valid();
            });

            $("input[type=radio][name=PaymentType]").change(function () {
                if (this.value == 2) {
                    $("#m_datatable_vouchers").collapse("show");
                }
                else {
                    $("#m_datatable_vouchers").collapse("hide");
                }
            });

            $("#ctsf-button-query").click(function () {
                const ruc = $("input#IdentificationDocumentNumber").val();
                if (!/^[0-9]{11}$/.test(ruc.trim())) {
                    toastr.error("Ingresar ruc válido.", "Error");
                    return;
                }

                $(this).addClass("m-loader m-loader--light m-loader--right disabled");

                $("#ctsf-modal-newmember select#IdentificationDocumentType").attr("disabled", "disabled");
                $("#ctsf-modal-newmember input#IdentificationDocumentNumber").attr("disabled", "disabled");

                $.ajax({
                    url: "/venta-rapida/consulta-por-ruc?ruc=" + ruc,
                    type: "get"
                }).done((data) => {
                    $("#ctsf-modal-newmember input#BusinessName").val(data.razSoc);
                    $("#ctsf-modal-newmember input#Address").val(data.domicilio);

                    //if (data.ubigeoId) {
                    //    $("#ctsf-modal-newmember select#UbigeoId").val(data.ubigeoId).trigger('change');;
                    //}
                }).fail((jqXhr) => {
                    _app.util.ajax.error(jqXhr);
                }).always(() => {
                    $(this).removeClass("m-loader m-loader--light m-loader--right disabled");
                    $("#ctsf-modal-newmember select#IdentificationDocumentType").removeAttr("disabled");
                    $("#ctsf-modal-newmember input#IdentificationDocumentNumber").removeAttr("disabled");
                });

            });

            events.concepts.init();

        }
    };

    var constants = {
        arrays: {
            details: {},
            paymentMethods: {}
        },
        functions: {
            refreshDetails: function () {
                let nextHtml = "";
                let counter = 0;

                let newArray = {};

                var rowPrice = 0.0;
                var totalNeto = 0.0;
                var totalDiscounts = 0.0;
                var totalIgv = 0.0;

                var quantity = 0;
                var unitaryPrice = 0.0;
                var discountPercent = 0.0;

                var totDiscountsAmount = 0.0;

                for (let detail in constants.arrays.details) {
                    if (constants.arrays.details.hasOwnProperty(detail)) {

                        let present = constants.arrays.details[detail];
                        present.id = counter;

                        newArray[counter] = present;

                        nextHtml += `<tr data-id="${counter}">`;
                        nextHtml += `<td><div class="m-typeahead"><input class="form-control form-control-sm m-input" type="text" placeholder="Buscar producto..." value="${present.name}" disabled/></div></td>`;
                        nextHtml += `<td><input class="form-control form-control-sm text-center" type="text" value="${present.quantity}" disabled /></td>`;
                        //nextHtml += `<td><select class="form-control form-control-sm m-input" disabled><option value="${present.presentationId}">${present.presentationName}</option></td>`;
                        nextHtml += `<td><input class="form-control form-control-sm text-right" type="text" value="${present.unitaryPrice}" disabled /></td>`;
                        //nextHtml += `<td><input class="form-control form-control-sm text-right" type="text" value="${parseFloat(present.discount).toFixed(2)}" disabled/></td>`;

                        nextHtml += `<td class="text-center"><span style="overflow: visible; width: 132px;">` +
                            //`<a href="javascript:;" class="btn btn-success m-btn m-btn--icon m-btn--icon-only" data-documentdetail-action="edit" title="Editar"><i class="la la-edit"></i></a>` +
                            ` <a href="javascript:;" class="btn btn-danger m-btn m-btn--icon m-btn--icon-only" data-documentdetail-action="delete" title="Eliminar producto"><i class="la la-trash"></i></a></span></td></tr>`;

                        //console.log(present.isDiscountProd);
                        //if (!present.isDiscountProd) {
                        quantity = parseFloat(present.quantity);
                        unitaryPrice = parseFloat(present.unitaryPrice);
                        //discountPercent = parseFloat(present.discount);

                        rowPrice = quantity * unitaryPrice;
                        //totalDiscounts += (rowPrice * discountPercent) / 100.0;
                        totalNeto += rowPrice;
                        //} else {
                        //    totDiscountsAmount += parseFloat(present.unitaryPrice);
                        //}


                        counter++;
                    }
                }

                constants.arrays.details = newArray;

                //nextHtml += '<tr id="-" class="tr--hover"><td><select data-select="product" class="form-control form-control-sm"><option></option></select></td><td><input class="form-control form-control-sm text-center" type="text" value="0" disabled /></td><td><input class="form-control form-control-sm text-right" type="text" value="" disabled /></td><td class="text-center">--</td><td class="text-center"><span style="overflow: visible; width: 132px;"><a href="javascript:;" class="btn btn-info btn-sm m-btn m-btn--icon disabled" data-documentdetail-action="create" title="Agregar producto"><span><i class="la la-plus"></i><span> AGREGAR </span></span></a></span></td></tr>';

                $("#ctsf-table-invoicedetail > tbody").html(nextHtml);

                $("#ctsf-table-invoicedetail > tbody input[type='text']").focus(function () {
                    const data = $(this).val();

                    $(this).closest("tr").removeClass("tr--hover");
                });


                $("#ctsf-table-invoicedetail > tbody input[type='text']").blur(function () {
                    const data = $(this).val();

                    if (data === null || data === "") {
                        $(this).closest("tr").addClass("tr--hover");
                    } else {
                        $(this).closest("tr").removeClass("tr--hover");
                    }
                });

                select.init();

                totalIgv = totalNeto - (totalNeto / 1.18);

                var valorVenta = totalNeto - totalIgv;

                totalNeto = totalNeto - totalDiscounts;

                totalNeto = totalNeto - totDiscountsAmount;

                $("#iIscTotalAmount").val(valorVenta.toFixed(2));
                $("#iIgvTotalAmount").val(totalIgv.toFixed(2));
                $("#iSalesTotalAmount").val(totalNeto.toFixed(2));

                events.concepts.init();
            }
        }
    };

    var modals = {
        client: {
            shown: function () {
                $("#newmember-modaltrigger").click(function () {
                    var typeOfSale = $("#typeOfSale").val();

                    form.client.object.resetForm();

                    switch (typeOfSale) {

                        case "2":

                            $("#IdentificationDocumentType").html("<option value='2'>DNI</option>");

                            $("#rucRow").addClass("d-none");
                            $('#BusinessName').rules('remove', 'required');

                            $("#dniRow").removeClass("d-none");
                            $('#Name').rules('add', { required: true });
                            $('#PatSurname').rules('add', { required: true });

                            $("#ctsf-button-query").closest(".input-group-append").addClass("d-none");

                            $("#ctsf-modal-newmember").modal("show");

                            break;
                        case "3":

                            $("#IdentificationDocumentType").html("<option value='10'>RUC</option>");

                            $("#dniRow").addClass("d-none");
                            $('#Name').rules('remove', 'required');
                            $('#PatSurname').rules('remove', 'required');

                            $("#rucRow").removeClass("d-none");
                            $('#BusinessName').rules('add', { required: true });

                            $("#ctsf-button-query").closest(".input-group-append").removeClass("d-none");

                            $("#ctsf-modal-newmember").modal("show");

                            break;

                        default:
                            return;
                    }
                });
            },
            init: function () {
                modals.client.shown();
            }
        },
        init: function () {
            modals.client.init();
        }
    };

    var datepicker = {
        init: function () {
            //$("#voucher-date").datepicker({
            //    endDate: "0d"
            //}).on("changeDate", function (e) {
            //    $(this).valid();
            //});;
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            modals.init();
            events.init();
            datepicker.init();
            $("#IdentificationDocumentNumber").inputmask({ mask: "9", repeat: 11, greedy: !1 });
        }
    };
}();

$(function () {
    InitApp.init();
})