var PurchaseOrderCreation = function () {
    var private = {
        objects: {}
    };
    var lstSupplies = {
        data: []
    };

    var datepicker = function () {
        $("#startDate").datepicker({            
            clearBtn: false,
            orientation: "bottom",
            format: _app.constants.formats.datetimepicker
        }).on('changeDate', function (selected) {
            $("#endDate").datepicker('setStartDate', $(this).val());            
        });

        $("#endDate").datepicker({
            clearBtn: false,
            orientation: "bottom",
            format: _app.constants.formats.datetimepicker,            
        }).on('changeDate', function (selected) {
            $("#startDate").datepicker('setEndDate', $(this).val());
        });
    };


    var counter = 0;
    var totalCalculated = 0.0;
    var igvCalculated = 0.0;
    var sumCalculated = 0.0;

    var deleteOrderDetail = function () {
        private.objects["tbl-data"].on("click", ".btn-delete", function () {
            var counter = $(this).data("id");
            var index = -1;
            for (var i = 0; i < lstSupplies.data.length; i += 1) {
                if (lstSupplies.data[i]["counterId"] === counter) {
                    index = i;
                    break;
                }
            }
            lstSupplies.data.splice(index, 1);
            private.objects["tbl-data"].clear();
            private.objects["tbl-data"].rows.add(lstSupplies.data);
            private.objects["tbl-data"].draw();
            console.log(lstSupplies.data);
            resultAVG();

        });
    };

    var options = {
        serverSide: false,
        processing: false,
        lengthChange: false,
        data: lstSupplies.data,
        columns: [
            { data: "supplyPackageName" },
            //{ data: "item" },
            { data: "name" },
            { data: "ummc" },
            { data: "quantity" },
            { data: "unitPrice" },
            { data: "price" },
            { data: "igv" },
            { data: "import" },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
								<button data-id="${result.counterId}" class ="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class ="la la-trash"></i></button>
							</div>`;
                }
            },
        ],
        order: [[0, 'asc']],
        columnDefs: [
            {
                visible: false,
                targets: 0
            },
        ],
        drawCallback: function (settings) {
            var api = this.api();
            var rows = api.rows({ page: 'all' }).nodes();
            var last = null;

            total = [];
            api.column(0, { page: 'all' }).data().each(function (group, i) {
                group_assoc = group.replace(/\s/g, "_");
                if (typeof total[group_assoc] != 'undefined') {
                    total[group_assoc] = parseFloat(total[group_assoc]) + parseFloat(api.column(7).data()[i]);
                } else {
                    total[group_assoc] = parseFloat(api.column(7).data()[i]);
                }
                if (last !== group) {
                    $(rows).eq(i).before(
                        '<tr class="group">' +
                        '<td colspan="6">' + group + '</td>' +
                        '<td class="' + group_assoc + '"></td>' +
                        '<td></td>' +
                        '</tr>'
                    );

                    last = group;
                }
            });
            for (var key in total) {
                $("." + key).html("S/. " + parseFloat(total[key]).toFixed(2));
            }
        }
    };

    var select = function () {
        $("#result").html(`S/.0.00`);
        $("#igv").html(`S/.0.00`);
        $("#totalsum").html(`S/.0.00`);

        $.ajax({
            type: 'GET',
            url: `/admin/ordenes-de-compra/obtener-proveedores`.proto().parseURL()
        }).done(function (dataServer) {
            $("#providerId").select2({
                placeholder : "Seleccionar proveedor.",
                //minimumResultsForSearch: -1,
                data: dataServer
            }).val(null).trigger("change");


            $("#providerId").on("change", function () {

                $.ajax({
                    type: "GET",
                    url: `/admin/ordenes-de-compra/get-proveedor/${$(this).val()}`
                })
                    .done(function (e) {
                        $("#provider_businessname").val(e.fullName);
                        $("#provider_ruc").val(e.document);
                        $("#provider_address").val(e.address);
                        $("#provider_username").val(e.userName);
                        $("#provider_contactname").val(e.contactName);
                        $("#provider_contactphone").val(e.phoneContact);
                        $("#provider_phonenumber").val(e.phoneNumber);
                    })

                $("#supplyId").empty();
                $.ajax({
                    type: 'GET',
                    url: ("/admin/ordenes-de-compra/obtener-insumos/" + $("#providerId").val()).proto().parseURL()
                }).done(function (dataServer) {
                    $("#supplyId").select2({
                        minimumResultsForSearch: -1,
                        data: dataServer
                    });
                });
                lstSupplies.data = [];
                private.objects["tbl-data"].rows.add(lstSupplies.data);
                private.objects["tbl-data"].clear().draw();
            });

            $.ajax({
                type: 'GET',
                url: ("/admin/ordenes-de-compra/obtener-insumos/" + $("#providerId").val()).proto().parseURL()
            }).done(function (dataServer) {
                $("#supplyId").select2({
                    minimumResultsForSearch: -1,
                    data: dataServer
                });
            });
        });
    };

    var validate = {
        add: function () {
            $("#add_unit_measure_form").validate({
                //rules: {
                //    quantity: {
                //        pattern: /^(\d*)?\d+$/
                //    },
                //},
                //messages: {
                //    test: {
                //        pattern: 'Formato inválido'
                //    }
                //},                
                submitHandler: function (form) {
                    var supplyId = $("#supplyId").val().split("/")[0];
                    var supplyPackageName = $("#supplyId").val().split("/")[1];
                    var temp = $("#supplyId :selected").text();
                    var supplyName = temp.replace(/\s*\(.*?\)\s*/g, '')
                    var supplyUmmc = temp.match(/\((.*)\)/).pop();
                    var quantity = $("#quantity").val();
                    var unitPrice = $("#unitPrice").val();
                    var price = quantity * unitPrice;
                    var objectToAdd = { "supplyId": supplyId, "ummc": supplyUmmc, "quantity": quantity, "unitPrice": unitPrice, "igv": (price * IGV_CONSTANT).toFixed(2), "price": (price - (price * IGV_CONSTANT)).toFixed(2), "import": (quantity * unitPrice).toFixed(2), "name": supplyName, "counterId": counter, "supplyPackageName": supplyPackageName };
                    var canAdd = true;
                    for (var i = 0; i < lstSupplies.data.length; i++) {
                        if (lstSupplies.data[i]["supplyId"] === supplyId) {
                            canAdd = false;
                            break;
                        }
                    }
                    if (canAdd) {
                        lstSupplies.data.push(objectToAdd);
                        private.objects["tbl-data"].row.add(objectToAdd);
                        counter++;
                        private.objects["tbl-data"].draw();
                        resultAVG();
                    } else {
                        return false;
                    }

                }
            });

        }
    };

    var resultAVG = function () {
        if (lstSupplies.data.length === 0) {
            totalCalculated = 0.00;
            igvCalculated = 0.00;
            sumCalculated = 0.00;
        } else {
            totalCalculated = 0.00;
            igvCalculated = 0.00;
            sumCalculated = 0.00;
            for (var z = 0; z < lstSupplies.data.length; z++) {
                totalCalculated += parseFloat(lstSupplies.data[z].import);
            }
            igvCalculated = IGV_CONSTANT * totalCalculated;
            sumCalculated = totalCalculated + igvCalculated;
        }
        var totalString = `S/. ${totalCalculated.toFixed(2)}`
        var totalStringIGV = `S/. ${igvCalculated.toFixed(2)}`
        var totalStringSum = `S/. ${sumCalculated.toFixed(2)}`

        $("#result").html(totalString);
        $("#igv").html(totalStringIGV);
        $("#totalsum").html(totalStringSum);

    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data-order-detail").DataTable(options);
            deleteOrderDetail();
            //private.objects["tbl-data"].on('order.dt search.dt', function () {
            //    private.objects["tbl-data"].column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
            //        cell.innerHTML = i + 1;
            //    });
            //}).draw();
        }
    };

    var httpAddData = function () {
        $("#btnSave").on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            btn.addLoader();
            var formData = new FormData();
            var providerId = $("#providerId").val();
            var numberValue = $("#number").val();
            var startDateValue = $("#startDate").val();
            var endDateValue = $("#endDate").val();
            formData.append("Number", `${numberValue}`);
            formData.append("ProviderId", `${providerId}`);
            formData.append("StartDate", `${startDateValue}`);
            formData.append("EndDate", `${endDateValue}`);
            if (providerId == null) {
                toastr.warning("Seleccionar un proveedor para la creación de la orden", _app.constants.toastr.title.warning);
                $(this).removeLoader();
                return false;
            }

            if (lstSupplies.data.length <= 0) {
                toastr.warning("El detalle de la orden está vacia", _app.constants.toastr.title.warning);
                $(this).removeLoader();
            } else {
                for (var i = 0; i < lstSupplies.data.length; i++) {
                    formData.append(`PurchaseOrderDetails[${i}].SupplyId`, lstSupplies.data[i].supplyId);
                    formData.append(`PurchaseOrderDetails[${i}].Quantity`, lstSupplies.data[i].quantity);
                    formData.append(`PurchaseOrderDetails[${i}].UnitPrice`, lstSupplies.data[i].unitPrice);
                    formData.append(`PurchaseOrderDetails[${i}].Amount`, lstSupplies.data[i].import);
                }
                $.ajax({
                    type: 'POST',
                    url: `/admin/ordenes-de-compra/registrar-orden-de-compra`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    data: formData,
                    success: function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        window.location.href = `/admin/ordenes-de-compra`.proto().parseURL();
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        btn.removeLoader();
                    },
                    complete: function () {
                        btn.removeLoader();
                    }
                });
            }


        });
    };

    return {
        init: function () {

            select();
            dataTable.init();
            datepicker();
            validate.add();
            httpAddData();
        }
    };
}();

$(function () {
    PurchaseOrderCreation.init();
});