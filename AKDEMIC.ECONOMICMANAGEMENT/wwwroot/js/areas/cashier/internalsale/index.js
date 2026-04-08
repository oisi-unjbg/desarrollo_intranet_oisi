$.validator.addMethod(
    /* The value you can use inside the email object in the validator. */
    "regex",

    /* The function that tests a given string against a given regEx. */
    function (value, element, regexp) {
        /* Check if the value is truthy (avoid null.constructor) & if it's not a RegEx. (Edited: regex --> regexp)*/

        if (regexp && regexp.constructor != RegExp) {
            /* Create a new regular expression using the regex argument. */
            regexp = new RegExp(regexp);
        }

        /* Check whether the argument is global and, if so set its last index to 0. */
        else if (regexp.global) regexp.lastIndex = 0;

        /* Return whether the element is optional or the result of the validation. */
        return this.optional(element) || regexp.test(value);
    }
);

$.extend($.validator.messages, {
    regex: "Por favor, ingrese un formato válido",
});

var InitApp = function () {
    var firstConceptAvailable = true;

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
        groups: {
            object: null,
            options: {
                serverSide: true,
                ajax: {
                    url: "/pagos/agrupaciones/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search3").val();
                    }
                },
                pageLength: 8,
                orderable: [],
                columns: [
                    {
                        title: "Agrupación",
                        data: "name"
                    },
                    {
                        title: "N° conceptos",
                        data: "count"
                    },
                    {
                        title: "Total",
                        width: 70,
                        className: "text-right",
                        data: "total",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        width: 50,
                        orderable: false,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only btn-confirmation" title=""><i class="la la-plus"></i></button>
                            </div>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#group-table").DataTable(this.options);

                $('#group-table').on('click', '.btn-confirmation', function (e) {
                    var id = $(this).data("id");
                    datatable.groups.confirmation(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            },
            confirmation: function (id) {
                swal({
                    confirmButtonText: "Si",
                    cancelButtonText: "No",
                    showCancelButton: true,
                    title: "¿Generar deuda del grupo de conceptos?",
                    text: "Se generará la deuda de todos los conceptos relacionados a la agrupación.",
                    type: "warning",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/conceptos/agrupaciones/get`.proto().parseURL(),
                                type: "GET",
                                data: {
                                    groupId: id
                                },
                                success: function (concepts) {
                                    $.each(concepts, function (index, value) {
                                        const rowId = `-${index}`;
                                        let quantity = 1;
                                        var indicator = value.isTaxed ? "GRAVADO" : "NO";

                                        constants.arrays.details[rowId] = {
                                            id: rowId,
                                            productId: value.id,
                                            name: value.text,
                                            quantity: quantity,
                                            unitaryPrice: value.price,
                                            indicator: indicator,
                                            paymentId: null,
                                            fixed: value.isFixed,
                                            account: value.accountId,
                                            accountingplan: value.accountingplan
                                        };
                                    });

                                    constants.functions.refreshDetails();

                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    $("#group-modal").modal("hide");
                                },
                                error: function (e) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                },
                                complete: function () {
                                    swal.close();
                                }
                            });
                        });
                    },
                    allowOutsideClick: () => !swal.isLoading()
                });
            }
        },
        init: function () {
            datatable.concept.init();
            this.groups.init();
        }
    };

    var select = {
        init: function () {
            select.users.init();
            select.client.init();
            this.documentType.init();
            this.dependency.init();
        },
        users: {
            init: function () {
                $("#UserId").select2({
                    placeholder: "Buscar un usuario interno",
                    ajax: {
                        url: "/usuarios/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true,
                        delay: 500
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        },
        client: {
            init: function () {
                $("#ExternalUserId").select2({
                    width: "100%",
                    allowClear: false,
                    placeholder: "Buscar un usuario externo",
                    ajax: {
                        url: "/venta-interna/clientes/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page,
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: false
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                }).on('select2:selecting', function (event) {
                    $('#ExternalUserId').find('option').remove();
                });
            }
        },
        documentType: {
            init: function () {
                $("#IdentificationDocumentType").change(function () {
                    $("#IdentificationDocumentNumber").val("");
                    if ($(this).val() == 10) {
                        $("#DocumentNumber").attr("maxlength", 11);
                    }
                    else {
                        $("#DocumentNumber").attr("maxlength", 8);
                    }
                });

                $("#eIdentificationDocumentType").change(function () {
                    $("#eIdentificationDocumentNumber").val("");
                    if ($(this).val() == 10) {
                        $("#eDocumentNumber").attr("maxlength", 11);
                    }
                    else {
                        $("#eDocumentNumber").attr("maxlength", 8);
                    }
                });
            }
        },
        dependency: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/usuario/get".proto().parseURL()
                }).done(function (data) {
                    $("#DependencyId").select2({
                        data: data.items,
                        placeholder: "Seleccionar centro de costo",
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    var form = {
        sale: {
            object: $("#invoice-form").validate({
                rules: {
                    "ExternalUserId": {
                        required: true
                    }
                },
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
                        Comment: $("#comment").val(),
                        UserId: $("#UserId").val(),
                        ExternalUserId: $("#ExternalUserId").val(),
                        UserType: $("input[name='UserType']:checked").val(),
                        Date: $("#Date").val(),
                        DependencyId: $("#DependencyId").val(),
                    };

                    $(".btn-submit").addLoader();
                    mApp.block($("#invoice-form"), {});

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: paymentData
                    }).done(function (data) {
                        modal.reciptFile.load(data);
                    }).fail(function () {
                        toastr.error("Ocurrió un problema en el servidor", _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock($("#invoice-form"));
                        $(".btn-submit").removeLoader();
                    });
                }
            })
        },
        client: {
            object: $("#client-register-form").validate({
                rules: {
                    Name: { letterswithspace: true },
                    Email: {
                        //email: true,
                        //required: false,
                        regex: /^$|^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}\b$/
                    }
                },
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    mApp.block("#client-register-form");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function (data) {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.client.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        var option = new Option(data.name, data.id, true, true);
                        $("#ExternalUserId").append(option).trigger('change');

                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#client-alert-text").html(error.responseText);
                        else $("#client-alert-text").html(_app.constants.ajax.message.error);

                        $("#client-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#client-register-form");

                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            clear: function () {
                form.client.object.resetForm();
            }
        },
        clientEdit: {
            object: $("#client-edit-form").validate({
                rules: {
                    Name: { letterswithspace: true },
                    Email: {
                        regex: /^$|^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}\b$/
                    }
                },
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    mApp.block("#client-edit-form");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function (data) {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.clientEdit.clear();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        var option = new Option(data.name, data.id, true, true);
                        $("#ExternalUserId").append(option).trigger('change');

                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-client-alert-text").html(error.responseText);
                        else $("#edit-client-alert-text").html(_app.constants.ajax.message.error);

                        $("#edit-client-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#client-edit-form");
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            clear: function () {
                form.clientEdit.object.resetForm();
            }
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
                    var rowId = $(this).closest("tr").data("id");
                    console.log(data);
                    constants.arrays.details[rowId].name = data[0].text;
                    constants.arrays.details[rowId].productId = data[0].id;
                    constants.arrays.details[rowId].unitaryPrice = data[0].price;
                    constants.arrays.details[rowId].fixed = data[0].fixed;

                    var indicator = data[0].taxed ? "GRAVADO" : "NO";

                    constants.arrays.details[rowId].indicator = indicator;
                    constants.arrays.details[rowId].accountingplan = data[0].accountingplan;
                    //constants.arrays.details[rowId].dependencyId = data[0].dependencyId;

                    if (firstConceptAvailable) {
                        $("#DependencyId").val(data[0].dependencyId).trigger("change");
                        firstConceptAvailable = false;
                    }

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

                $(".editable-quantity").on('focusout', function () {
                    if (this.value == '') {
                        this.value = 1;
                    }
                });
                $(".editable-quantity").change(function () {
                    const rowId = $(this).closest("tr").data("id");

                    if ($(this).val() == '') {
                        $(this).val(1);
                    }

                    constants.arrays.details[rowId].quantity = $(this).val();

                    constants.functions.refreshDetails();
                });

                $(".editable-account").change(function () {
                    console.log("entro");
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
                console.log("entro");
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
                    $('#ExternalUserId').rules('add', { required: true });

                }
                else {
                    $("#client-search-container").addClass("m--hide");
                    $("#user-search-container").removeClass("m--hide");

                    $("#ExternalUserId").rules("remove", "required");
                    $('#UserId').rules('add', { required: true });
                }
            });

            events.concepts.init();

            $("select").on("select2:close", function (e) {
                $(this).valid();
            });

            $("#btn-edit-client").click(function () {
                var id = $('#ExternalUserId').val();

                if (id == null || id == '') {
                    toastr.error("Debe seleccionar un cliente primero", _app.constants.toastr.title.error)
                    return false;
                }

                $.ajax({
                    url: `/venta-interna/clientes/get-cliente?id=${id}`.proto().parseURL()
                }).done(function (data) {
                    $('#eIdentificationDocumentType').val(data.documentType).trigger('change');
                    $('#eDocumentNumber').val(data.document);
                    $('#eName').val(data.name);
                    $('#ePaternalSurname').val(data.paternalSurname);
                    $('#eMaternalSurname').val(data.maternalSurname);
                    $('#eEmail').val(data.email);
                    $('#ePhonenumber').val(data.phoneNumber);
                    $('#eAddress').val(data.address);
                    $('#eId').val(data.id);

                    $('#eIsPublicSector').prop("checked", data.isPublicSector);

                    $('#client-edit-modal').modal('toggle');
                });
            });

            $('#IdentificationDocumentType').change(function () {
                if (this.value == 10) {
                    $('#PaternalSurname').val(null);
                    $('#MaternalSurname').val(null);
                    $('#create-surnames-container').addClass('m--hide');

                    $('#Name-label').text('NOMBRE EMPRESA');
                    $('#DocumentNumber').attr("maxlength", 11);
                    $('#create-sector-container').removeClass('m--hide');
                } else /*if (this.value == 2)*/ {
                    $('#create-surnames-container').removeClass('m--hide');

                    $('#Name-label').text('NOMBRE');
                    $('#DocumentNumber').attr("maxlength", 20);
                    $('#create-sector-container').addClass('m--hide');
                    $("#IsPublicSector").prop("checked", false);
                }
            });

            $('#eIdentificationDocumentType').change(function () {
                if (this.value == 10) {
                    $('#ePaternalSurname').val(null);
                    $('#eMaternalSurname').val(null);
                    $('#edit-surnames-container').addClass('m--hide');

                    $('#eName-label').text('NOMBRE EMPRESA');
                    $('#eDocumentNumber').attr("maxlength", 11);
                    $('#edit-sector-container').removeClass('m--hide');
                } else /*if (this.value == 2)*/ {
                    $('#edit-surnames-container').removeClass('m--hide');

                    $('#eName-label').text('NOMBRE');
                    $('#eDocumentNumber').attr("maxlength", 20);
                    $('#edit-sector-container').addClass('m--hide');
                    $("#eIsPublicSector").prop("checked", false);
                }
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
                var showAmountWarning = false;

                for (let detail in constants.arrays.details) {
                    if (constants.arrays.details.hasOwnProperty(detail)) {

                        let present = constants.arrays.details[detail];
                        present.id = counter;

                        newArray[counter] = present;

                        nextHtml += `<tr data-id="${counter}">`;
                        //nextHtml += `<td><div class="m-typeahead"><input class="form-control form-control-sm m-input" type="text" placeholder="Buscar producto..." value="${present.name}" /></div></td>`;
                        nextHtml += `<td><div class="m-typeahead"><select class="form-control form-control-sm m-input concept-select" placeholder="">`;
                        if (present.productId != _app.constants.guid.empty) {
                            nextHtml += `<option value="${present.productId}" selected>${present.name}</option>`;
                        }
                        nextHtml += `</select></div></td>`;

                        nextHtml += `<td><div class="m-typeahead"><select class="form-control form-control-sm m-input editable-account" placeholder="Cuenta corriente...">`
                        $.each(accounts, function (i, val) {
                            if (val.Value == present.account) {
                                nextHtml += `<option value="${val.Value}" selected>${val.Text}</option>`;
                            } else nextHtml += `<option value="${val.Value}">${val.Text}</option>`;
                        })
                        nextHtml += `</select></div></td>`;


                        //nextHtml += `<td><input class="form-control form-control-sm text-center" type="text" value="${present.accountingplan}" disabled /></td>`;
                        if (present.fixed)
                            nextHtml += `<td style="width: 20px;"><input class="form-control form-control-sm text-center editable-quantity" type="number" min='1' value="${present.quantity}" /></td>`;
                        else
                            nextHtml += `<td style="width: 20px;"><input class="form-control form-control-sm text-center" type="text" value="${present.quantity}" disabled /></td>`;
                        //nextHtml += `<td><select class="form-control form-control-sm m-input" disabled><option value="${present.presentationId}">${present.presentationName}</option></td>`;

                        if (present.fixed) {
                            nextHtml += `<td><input class="form-control form-control-sm text-right" type="number" value="${present.unitaryPrice}" disabled /></td>`;
                        } else {
                            nextHtml += `<td><input class="form-control form-control-sm text-right editable-amount" type="number" min="0" step="0.01" placeholder="0.00" value="${present.unitaryPrice}" /></td>`;
                        }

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
                        if (present.indicator == "GRAVADO") {
                            totalGravadoNeto += rowPrice;

                            console.log(rowPrice);
                            if (rowPrice >= 700.0) {
                                showAmountWarning = true;
                            }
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

                if (showAmountWarning) {
                    $("#amount-alert").removeClass("m--hide");
                }
                else {
                    $("#amount-alert").addClass("m--hide");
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
                                            accountId: item.accountId,
                                            dependencyId: item.dependencyId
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
            events.init();
            datepicker.init();
            modal.init();

            const id = _app.constants.guid.empty;
            const isFixedAmount = true;
            const accountId = _app.constants.guid.empty;
            //const dependencyId = _app.constants.guid.empty;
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
                accountingplan: accountingplan,
                //dependencyId: dependencyId
            };

            constants.functions.refreshDetails();
        }
    };
}();

$(function () {
    InitApp.init();
});