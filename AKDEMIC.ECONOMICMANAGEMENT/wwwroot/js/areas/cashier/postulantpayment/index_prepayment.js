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
                    location.reload();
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

    var datatable = {
        concept: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/venta-rapida/conceptos/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = $("#input-search-concept").val();
                },
                serverSide: true,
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
                        data: "isTaxed",
                        render: function (data) {
                            return data == true ? "SI" : "NO";
                        }
                    },
                    {
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" data-fixed="${data.isFixed}" data-account="${data.accountId}" data-accounting="${data.accounting}" class="btn btn-info btn-sm m-btn m-btn--icon add" title=""><i class="la la-plus"></i></button> 
                            </div>`;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.concept.object = $("#concepts_table").DataTable(datatable.concept.options);

                $("#input-search-concept").doneTyping(function () {
                    datatable.concept.reload();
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
                                    const isFixedAmount = $(this).data("fixed");
                                    const accountId = $(this).data("account");
                                    const accountingplan = $(this).data("accounting");
                                    const rowId = "-";

                                    //let fieldQuantity = $(row).find("> :nth-child(2) > input");
                                    //let fieldPresentations = $(row).find("> :nth-child(3) > select");
                                    let fieldUPrice = $(row).find("> :nth-child(3)");
                                    //let fieldDiscount = $(row).find("> :nth-child(5) > input");
                                    let fieldIndicator = $(row).find("> :nth-child(4)");

                                    let quantity = $("#quantity").val();
                                    let unitaryPrice = $(fieldUPrice).html();
                                    let indicator = $(fieldIndicator).html() == "SI" ? "GRAVADO" : "NO";

                                    let fieldName = $(row).find("> :nth-child(2)").html();
                                    //let product = fieldName.select2('data');

                                    //$("#ctsf-table-invoicedetail select[data-select='product']").select2("destroy");

                                    constants.arrays.details[rowId] = {
                                        id: rowId,
                                        productId: id,
                                        name: fieldName,
                                        quantity: quantity,
                                        unitaryPrice: unitaryPrice,
                                        indicator: indicator,
                                        paymentId: null,
                                        fixed: isFixedAmount,
                                        account: accountId,
                                        accountingplan: accountingplan
                                    };

                                    constants.functions.refreshDetails();

                                    swal.close();
                                    $("#concept-modal").modal("hide");
                                });
                            },
                            allowOutsideClick: () => !swal.isLoading()
                        });
                    });
            },
            reload: function () {
                datatable.concept.object.ajax.reload();
            },
            adjust: function () {
                datatable.users.object.columns.adjust();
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
            this.applicationTerm.init();
            this.admissionType.init();
            this.schoolType.init();
        },
        applicationTerm: {
            load: function () {
                $.ajax({
                    url: "/periodos-admision/activos/get",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#ApplicationTermId").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo"
                        }).trigger("change");
                    });
            },
            onChange: function () {
                $("#ApplicationTermId").on("change", function () {
                    var applicationTermId = $(this).val();

                    $("#AdmisionTypeId").empty();

                    $.ajax({
                        url: `/periodo-admision/${applicationTermId}/modalidades/get`,
                        type: "GET"
                    })
                        .done(function (e) {
                            $("#AdmisionTypeId").select2({
                                data: e.items,
                                placeholder: "Seleccionar modalidad",
                                disabled: false
                            }).trigger("change");
                        });
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        admissionType: {
            load: function (applicationTErmId) {
                $("#AdmisionTypeId").select2({
                    placeholder: "Seleccionar modalidad",
                    disabled: true
                })
            },
            onChange: function () {
                $("#AdmisionTypeId").on("change", function () {
                    $("#SchoolType").val(null).trigger("change");
                })
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        schoolType: {
            load: function () {
                $("#SchoolType").select2({
                    placeholder: "Seleccionar...",
                    minimumResultsForSearch: -1
                })
            },
            onChange: function () {
                $("#SchoolType").on("change", function () {

                    var value = $(this).val();

                    if (value === null)
                        return;

                    mApp.block("#ctsf-table-invoicedetail", {
                        message: "Cargando conceptos..."
                    });

                    var applicationTermId = $("#ApplicationTermId").val();
                    var admissionTypeId = $("#AdmisionTypeId").val();

                    $.ajax({
                        url: `/pago-postulante/get-concepto-pago-previo-postulante/${applicationTermId}/${admissionTypeId}/${value}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            constants.arrays.details = {};
                            console.log(e);
                            const id = _app.constants.guid.empty;
                            const rowId = 0
                            let quantity = 1;
                            let indicator = e.taxed ? "GRAVADO" : "NO";

                            constants.arrays.details[rowId] = {
                                id: rowId,
                                productId: e.id,
                                name: e.text,
                                quantity: quantity,
                                unitaryPrice: e.price,
                                indicator: indicator,
                                paymentId: null,
                                fixed: e.isFixedAmount,
                                account: e.accountId,
                                accountingplan: e.accountingplan
                            };
                            console.log(constants.arrays.details);

                            constants.functions.refreshDetails();
                        })
                        .fail(function (e) {
                            toastr.error(e.responseText, "Error!");
                        })
                        .always(function (e) {
                            mApp.unblock("#ctsf-table-invoicedetail");
                        })
                })
            },
            init: function () {
                this.load();
                this.onChange();
            }
        }
    };

    var form = {
        sale: {
            object: $("#invoice-form").validate({
                submitHandler: function (e) {
                    let details = $.map(constants.arrays.details, function (value) {
                        if (value.productId != _app.constants.guid.empty) {
                            return [value];
                        }
                    });

                    if (details.length === 0) {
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
                        Details: JSON.stringify(details),
                        //PaymentType: $('input[name=PaymentType]:checked').val(),
                        //Voucher: $("#voucher").val(),
                        //VoucherDate: $("#voucher-date").val(),
                        //VoucherAmount: $("#voucher-amount").val(),
                        Address: $("#address").val(),
                        ApplicationTermId: $("#ApplicationTermId").val(),
                        AdmisionTypeId: $("#AdmisionTypeId").val(),
                        SchoolType: $("#SchoolType").val(),
                        "Client.DocumentType": $("#Client_DocumentType").val(),
                        "Client.Document": $("#Client_Document").val(),
                        "Client.Name": $("#Client_Name").val(),
                        "Client.PaternalSurname": $("#Client_PaternalSurname").val(),
                        "Client.MaternalSurname": $("#Client_MaternalSurname").val(),
                        Comment: $("#comment").val(),
                        UserId: $("#UserId").val(),
                        ClientId: $("#ClientId").val(),
                        UserType: $("input[name='UserType']:checked").val(),
                        Date: $("#Date").val()
                    };

                    $(".btn-submit").addLoader();
                    mApp.block($("#invoice-form"), {});

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: paymentData
                    }).done(function (data) {
                        modal.reciptFile.load(data);
                        //swal({
                        //    title: '&Eacute;XITO',
                        //    text: "Documento creado satisfactoriamente.",
                        //    type: 'success',
                        //    confirmButtonClass: 'btn btn-secondary',
                        //    cancelButtonClass: 'btn btn-success',
                        //    showCancelButton: true,
                        //    cancelButtonText: "Cerrar",
                        //    confirmButtonText: "Visualizar PDF",
                        //    allowOutsideClick: false,
                        //    allowEscapeKey: false,
                        //    preConfirm: function () {
                        //        return new Promise(function () {
                        //            window.open("/pagos/recibo/generar-pdf?id=" + data, "_blank");
                        //            $(".swal2-actions button").removeAttr("disabled");
                        //        });
                        //    }
                        //})
                        //    .then(() => {
                        //        window.location.href = "/pago-postulante";
                        //    });

                    }).fail(function (e) {
                        toastr.error(e.resposeText, _app.constants.toastr.title.error);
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
                this.add();
                events.concepts.delete();
                events.concepts.updateAmount();
                this.updateConcept();
            },
            add: function () {
                $("#btn-new").click(function () {

                    const id = _app.constants.guid.empty;
                    const isFixedAmount = true;
                    const accountId = _app.constants.guid.empty;
                    const accountingplan = "-";

                    const rowId = "-";

                    let quantity = 1;
                    let unitaryPrice = 0;
                    let indicator = "NO";

                    let fieldName = "---";

                    constants.arrays.details[rowId] = {
                        id: rowId,
                        productId: id,
                        name: fieldName,
                        quantity: quantity,
                        unitaryPrice: unitaryPrice,
                        indicator: indicator,
                        paymentId: null,
                        fixed: isFixedAmount,
                        account: accountId,
                        accountingplan: accountingplan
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
            },
            updateConcept: function () {
                $(".concept-select").change(function () {
                    var data = $(this).select2('data');
                    console.log(data);
                    var rowId = $(this).closest("tr").data("id");

                    constants.arrays.details[rowId].name = data[0].text;
                    constants.arrays.details[rowId].productId = data[0].id;
                    constants.arrays.details[rowId].unitaryPrice = data[0].price;
                    constants.arrays.details[rowId].fixed = data[0].fixed;

                    var indicator = constants.arrays.details[rowId].taxed ? "GRAVADO" : "NO";
                    constants.arrays.details[rowId].indicator = indicator;
                    constants.arrays.details[rowId].accountingplan = data[0].accountingplan;

                    constants.arrays.details[rowId].account = data[0].accountId;

                    constants.functions.refreshDetails();
                });
            },
            updateAmount: function () {
                $(".editable-amount").on('click focusin', function () {
                    if (this.value == 0) {
                        this.value = '';
                    }
                });
                $(".editable-amount").on('focusout', function () {
                    if (this.value == '') {
                        this.value = '0.00';
                    }
                });
                $(".editable-amount").change(function () {
                    const rowId = $(this).closest("tr").data("id");

                    if ($(this).val() == '') {
                        $(this).val('0.00');
                    } else {
                        var amount = parseFloat($(this).val());
                        $(this).val(amount.toFixed(2));
                    }

                    constants.arrays.details[rowId].unitaryPrice = $(this).val();

                    constants.functions.refreshDetails();
                });

                $(".editable-account").change(function () {
                    const rowId = $(this).closest("tr").data("id");

                    constants.arrays.details[rowId].account = $(this).val();
                    constants.functions.refreshDetails();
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
            init: function () {
                this.getuserserie();
            }
        },
        init: function () {
            events.typeofsale.init();

            $("input[type=radio][name=PaymentType]").change(function () {
                if (this.value == 2) {
                    $("#m_datatable_vouchers").collapse("show");
                    console.log("show");
                }
                else {
                    $("#m_datatable_vouchers").collapse("hide");
                }
            });

            $("input[type=radio][name=UserType]").change(function () {
                if (this.value == 2) {
                    $("#client-search-container").removeClass("m--hide");
                    $("#user-search-container").addClass("m--hide");

                    $("#UserId").rules("remove", "required");
                    $('#ClientId').rules('add', { required: true });

                }
                else {
                    $("#client-search-container").addClass("m--hide");
                    $("#user-search-container").removeClass("m--hide");

                    $("#ClientId").rules("remove", "required");
                    $('#UserId').rules('add', { required: true });
                }
            });

            events.concepts.init();

            $("select").on("select2:close", function (e) {
                $(this).valid();
            });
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
                var totalGravadoNeto = 0.0;
                var totalNoGravadoNeto = 0.0;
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

                        if (present.productId != _app.constants.guid.empty) {
                            nextHtml += `<td><input class="form-control form-control-sm text-left" value="${present.name}" disabled /></td>`;
                        } else {
                            nextHtml += `<td><input class="form-control form-control-sm text-left" value="-" disabled /></td>`;
                        }


                        //nextHtml += `</input></div></td>`;

                        nextHtml += `<td><div class="m-typeahead"><select class="form-control form-control-sm m-input editable-account" placeholder="Cuenta corriente...">`
                        $.each(accounts, function (i, val) {
                            if (val.Value == present.account) {
                                nextHtml += `<option value="${val.Value}" selected>${val.Text}</option>`;
                            } else nextHtml += `<option value="${val.Value}">${val.Text}</option>`;
                        })
                        nextHtml += `</select></div></td>`;


                        //nextHtml += `<td><input class="form-control form-control-sm text-center" type="text" value="${present.accountingplan}" disabled /></td>`;
                        nextHtml += `<td style="width: 20px;"><input class="form-control form-control-sm text-center" type="text" value="${present.quantity}" disabled /></td>`;
                        //nextHtml += `<td><select class="form-control form-control-sm m-input" disabled><option value="${present.presentationId}">${present.presentationName}</option></td>`;

                        if (present.fixed) {
                            nextHtml += `<td><input class="form-control form-control-sm text-right" type="number" value="${present.unitaryPrice}" disabled /></td>`;
                        } else {
                            nextHtml += `<td><input class="form-control form-control-sm text-right editable-amount" type="number" min="0" step="0.01" placeholder="0.00" value="${present.unitaryPrice}" /></td>`;
                        }

                        //nextHtml += `<td><input class="form-control form-control-sm text-right" type="text" value="${parseFloat(present.discount).toFixed(2)}" disabled/></td>`;

                        //nextHtml += `<td class="text-center"><span style="overflow: visible; width: 132px;">` +
                        //    //`<a href="javascript:;" class="btn btn-success m-btn m-btn--icon m-btn--icon-only" data-documentdetail-action="edit" title="Editar"><i class="la la-edit"></i></a>` +
                        //    ` <a href="javascript:;" class="btn btn-danger m-btn m-btn--icon m-btn--icon-only" data-documentdetail-action="delete" title="Eliminar producto"><i class="la la-trash"></i></a></span></td></tr>`;

                        //console.log(present.isDiscountProd);
                        //if (!present.isDiscountProd) {
                        quantity = parseFloat(present.quantity);
                        unitaryPrice = parseFloat(present.unitaryPrice);
                        //discountPercent = parseFloat(present.discount);

                        rowPrice = quantity * unitaryPrice;

                        //totalDiscounts += (rowPrice * discountPercent) / 100.0;
                        if (present.indicator == "GRAVADO") {
                            totalGravadoNeto += rowPrice;
                        }
                        else {
                            totalNoGravadoNeto += rowPrice;
                        }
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

                //select.init();
                var lastSelect = `.concept-select`;

                $(lastSelect).select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        delay: 1000,
                        url: "/conceptos/plan/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data) {
                            return {
                                results: //data.items
                                    $.map(data.items, function (item) {
                                        return {
                                            text: item.text,
                                            accountingplan: item.accountingplan,
                                            fixed: item.isFixed,
                                            taxed: item.isTaxed,
                                            price: item.price,
                                            id: item.id,
                                            accountId: item.accountId
                                        }
                                    })
                            }
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });


                var subtotal = totalNoGravadoNeto + (totalGravadoNeto / 1.18);
                totalIgv = totalNeto - subtotal;

                var valorVenta = totalNeto - totalIgv;
                totalNeto = totalNeto - totalDiscounts;

                totalNeto = totalNeto - totDiscountsAmount;

                $("#iIscTotalAmount").val(valorVenta.toFixed(2));
                $("#iIgvTotalAmount").val(totalIgv.toFixed(2));
                $("#iSalesTotalAmount").val(totalNeto.toFixed(2));

                //events.concepts.init();
                events.concepts.updateAmount();
                events.concepts.updateConcept();

            }
        }
    };

    var datepicker = {
        init: function () {
            $("#Date").datepicker().datepicker('setDate', new Date());
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
            datepicker.init();
            modal.init();
        }
    };
}();

$(function () {
    InitApp.init();
});