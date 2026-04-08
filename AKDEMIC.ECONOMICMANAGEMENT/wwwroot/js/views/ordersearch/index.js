var InitApp = function () {

    var searchForm = {
        show: function () {
            $("#OrderDetailContainer").css("display", "block");
        },
        hide: function () {
            $("#OrderDetailContainer").css("display", "none");
        },
        load: function () {
            mApp.block("#OrderDetailContainer", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: `/seguimiento-ordenes/detalle-orden/buscar`.proto().parseURL(),
                type: "GET",
                data: {
                    supplierRuc: $("#SearchRuc").val(),
                    orderNumber: $("#SearchOrderNumber").val()
                }
            }).done(function (data) {
                console.log(data);
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                searchForm.show();
                $("input[name='Id']").val(data.id);
                $("input[name='FundingSource']").val(data.fundingSourceText);
                $("input[name='IsDelivered']").val(data.isDeliveredText);
                $("input[name='Type']").val(data.typeText);
                $("input[name='Status']").val(data.statusText);
                $("input[name='Title']").val(data.title);
                $("input[name='Dependency']").val(data.dependency);
                $("textarea[name='Description']").val(data.description);
                $("input[name='Item']").val(data.item);
                $("input[name='StartDate']").val(data.startDate);
                $("input[name='EndDate']").val(data.endDate);
                $("input[name='SupplierName']").val(data.supplierName);
                $("input[name='SupplierRUC']").val(data.supplierRUC);
                $("input[name='Cost']").val(data.cost.toFixed(2));

                datatable.expenses.reload();
                datatable.orderHistoryfiles.reload();
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
                searchForm.hide();
            }).always(function () {
                mApp.unblock("#OrderDetailContainer", { type: "loader", message: "Cargando..." });
            });
        },
        events: function () {
            $("#searchForm").validate();
            $("#searchBTN").on("click", function () {
                $("#searchBTN").addLoader();
                if ($("#searchForm").valid()) {
                    searchForm.load();
                }
                $("#searchBTN").removeLoader();
            });
        },
        init: function () {
            this.events();
        }
    };

    var datatable = {
        expenses: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/seguimiento-ordenes/gastos/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.userRequirementId = $("input[name='Id']").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Concepto",
                        data: "concept"
                    },
                    {
                        title: "Recibo",
                        data: "receipt"
                    },
                    {
                        title: "Monto",
                        data: "amount"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#expenses-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        },
        orderHistoryfiles: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/seguimiento-ordenes/archivos-de-cambios/list`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.userRequirementId = $("input[name='Id']").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre de Archivo",
                        data: "fileName"
                    },
                    {
                        title: "Opciones",
                        data: null
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#orderHistoryfiles-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        },
    };


    return {
        init: function () {
            searchForm.init();
        }
    }
}();

$(function () {
    InitApp.init();
})