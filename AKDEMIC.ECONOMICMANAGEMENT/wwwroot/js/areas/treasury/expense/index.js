var InitApp = function () {

    var datatable = {
        expenses: {
            object: null,
            options: {
                ajax: {
                    url: "/tesoreria/gastos/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = "";
                    }
                },          
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "SIAF",
                        data: "code"
                    },
                    {
                        title: "Recibo",
                        data: "invoice"
                    },
                    {
                        title: "Documento Ref.",
                        data: "document"
                    },
                    {
                        title: "Orden",
                        data: "order"
                    },
                    {
                        title: "Concepto",
                        data: "concept"
                    },


                    {
                        title: "Mes Pago",
                        data: "month"
                    },


                    {
                        title: "Unidad Operativa",
                        data: "dependency"
                    },                 
                    {
                        title: "Tipo",
                        data: null,
                        render: function (data) {
                            var status = private.ExpenseType;
                            return status[data.type].title;
                        }
                    },    
                    {
                        title: "Monto",
                        data: "amount",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                 
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            if(data.status){
                                return '<span class="m-badge m-badge--danger m-badge--wide">Anulado</span>';
                            }else  {
                                return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button> <button type="button" data-object="${data.proto().encode()}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-cancel" title=""><i class="fa fa-times"></i> Anular</button>`;
                            }
                        }
                    }
                ],
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                     .on("click", ".btn-edit", function () {
                         var object = $(this).data("object").proto().decode();

                         if (object.relatedOrder != null) {
                             $("#eRelateExpenseToOrder").prop('checked', true);
                             $("#edit-order-select").show();
                             $("#ePrevOrderId").val(object.relatedOrder);
                             //select.orders.loadEditOrders(object.dependencyId, object.relatedOrder);
                         }
                         else {
                             $("#eRelateExpenseToOrder").prop('checked', false);
                             $("#edit-order-select").hide();
                             $("#ePrevOrderId").val("");
                             //select.orders.loadEditOrders(object.dependencyId, null);
                         }

                         if (object.type == 2) {
                             $("#edit-related-order-container").show();
                         }
                         else {
                             $("#edit-related-order-container").hide();
                         }

                         $("#editModal").modal("toggle");
                         $("#eId").val(object.id);
                         $("#eCode").val(object.code);
                         $("#eOrder").val(object.order);
                         $("#eInvoice").val(object.invoice);
                         $("#eDocument").val(object.document);
                         $("#eConcept").val(object.concept);
                         $("#eAmount").val(object.amount);
                         $("#eDate").val(object.date);
                         $("#eMonth").val(object.month);
                         $('#eMonth').datepicker('setDate', object.month);
                         $("#eDependency").val(object.dependencyId).trigger("change");
                         $("#eType").val(object.type).trigger("change");
                         $("#eComment").html(object.comment);
                     });

                $("#data-table")
                     .on("click", ".btn-cancel", function () {
                        var object = $(this).data("object").proto().decode();
                        var id = object.id;
                        swal({
                            title: "¿Está seguro?",
                            text: "El gasto será anulado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, anular",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    url: `/tesoreria/gastos/cancelar`,
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function () {
                                        datatable.expenses.reload();
                                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    },
                                    error: function () {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    }
                                });
                            }
                        });
                     });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#createForm").validate({
                submitHandler: function (e) {
                    mApp.block("#createForm");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $("#createAlert").addClass("m--hide");

                        form.create.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.expenses.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-form-alert-txt").html(error.responseText);
                        else $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#create-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#createForm");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#cDate").datepicker("setDate", new Date());
                $("#cMonth").datepicker("setDate", new Date());
            }
        },
        edit: {
            object: $("#editForm").validate({
                submitHandler: function (e) {
                    mApp.block("#editForm");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $("#editAlert").addClass("m--hide");

                        form.edit.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.expenses.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-form-alert-txt").html(error.responseText);
                        else $("#edit-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#edit-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#editForm");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
                $("#eDate").datepicker("setDate", new Date());
                $("#eMonth").datepicker("setDate", new Date());
            }
        }   
    };
    var private = {
        ExpenseType: {
            "0": { "title": "Saldo anterior", "class": " m-badge--success" },
            "1": { "title": "Devolución", "class": " m-badge--info" },
            "2": { "title": "Gasto", "class": " m-badge--warning" },
            "3": { "title": "Anulación", "class": " m-badge--danger" },
        },        
    };
    var datepicker = {
        init: function () {
            $("#eMonth").datepicker({
                format: "mm/yyyy",
                viewMode: "months",
                minViewMode: "months"
            }).datepicker('setDate', new Date());

            $("#cMonth").datepicker({
                format: "mm/yyyy",
                viewMode: "months",
                minViewMode: "months"
            }).datepicker('setDate', new Date());

            $("#cDate").datepicker().datepicker('setDate', new Date());
            $("#eDate").datepicker().datepicker('setDate', new Date());
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    $("#cDependency").select2({
                        data: data.items,
                        dropdownParent: $("#createModal")
                        //minimumResultsForSearch: 10
                    });

                    $("#eDependency").select2({
                        data: data.items,
                        dropdownParent: $("#editModal")
                        //minimumResultsForSearch: 10
                    });

                    $("#cDependency").on("change", function () {
                        var dependencyId = $("#cDependency").val();
                        select.orders.loadCreateOrders(dependencyId);
                    });
                    $("#cDependency").trigger("change");


                    $("#eDependency").on("change", function () {
                        var dependencyId = $("#eDependency").val();
                        var orderId = $("#ePrevOrderId").val();

                        if (orderId == "" || orderId == null)
                            select.orders.loadEditOrders(dependencyId, null);
                        else
                            select.orders.loadEditOrders(dependencyId, orderId);
                    });
                    $("#eDependency").trigger("change");
                });
            }
        },
        orders: {
            init: function () {
                $("#cOrderId").select2({
                    dropdownParent: $("#createModal"),
                    disabled: true
                });

                $("#eOrderId").select2({
                    dropdownParent: $("#editModal"),
                    disabled: true
                });
            },
            loadCreateOrders: function (id) {
                $.ajax({
                    url: "/tesoreria/gastos/ordenes/get".proto().parseURL(),
                    data: {
                        dependencyId: id
                    }
                }).done(function (data) {
                    $("#cOrderId").empty();
                    $("#cOrderId").select2({
                        data: data.items,
                        dropdownParent: $("#createModal"),
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            loadEditOrders: function (id, orderId) {
                $.ajax({
                    url: "/tesoreria/gastos/ordenes/get".proto().parseURL(),
                    data: {
                        dependencyId: id
                    }
                }).done(function (data) {
                    $("#eOrderId").empty();

                    $("#eOrderId").select2({
                        data: data.items,
                        dropdownParent: $("#editModal"),
                        minimumResultsForSearch: 10,
                        disabled: false
                    });

                    if (orderId != undefined && orderId != null) {
                        $("#eOrderId").val(orderId);
                        $("#eOrderId").trigger("change");
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#cRelateExpenseToOrder").change(function () {
                if (this.checked) {
                    $("#create-order-select").show();
                }
                else {
                    $("#create-order-select").hide();
                }
            });
            $("#eRelateExpenseToOrder").change(function () {
                if (this.checked) {
                    $("#edit-order-select").show();
                }
                else {
                    $("#edit-order-select").hide();
                }
            });

            $('#cType').on('change', function () {
                if (this.value == 2) {
                    $("#related-order-container").show();
                }
                else
                    $("#related-order-container").hide();
            });
            $('#eType').on('change', function () {
                if (this.value == 2) {
                    $("#edit-related-order-container").show();
                }
                else
                    $("#edit-related-order-container").hide();
            });
        }
    }

    return {
        init: function () {
            select.orders.init();
            datatable.expenses.init();
            datepicker.init();
            select.dependencies.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});