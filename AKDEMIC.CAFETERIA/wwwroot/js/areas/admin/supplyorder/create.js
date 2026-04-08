var SupplyOrderCreation = function () {
    var Id = $("#Id").val();
    var private = {
        objects: {}
    };

    var datatable = null;
    var datatable1 = null;
    var datatable2 = null;
    var lstOrderDetails = {
        data: []
    };

    var options = {
        aaData: [],
        serverSide: false,
        data: [],
        columns: [
            { data: "supplyPackageName" },
            { data: 'supplyName' },
            { data: 'ummc' },
            { data: 'quantity' },
            { data: 'quantity_solicited' },
            {
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = '';
                    if (data.status === false) {
                        tmp += `<div class="m-form m-form__group">
                                    <input id = "${data.providerSupplyId}" data-id= "${data.providerSupplyId}" data-name="${data.supplyName}" class="form-control supply-order" name="${data.supplyName}" type="number" min="0" value="0" type="number   "/>
                                </div>`;
                        return tmp;
                    } else {                        
                        tmp += `Orden completada`;
                        return tmp;
                    }                   
                }
            }            
        ],
        order: [[0, 'asc']],
        rowGroup: {
            dataSrc: "supplyPackageName"
        },
        columnDefs: [
            {
                visible: false,
                targets: 0
            }
        ],
    };
    var listAjax = function () {
        $("#purchaseOrderId").on('change', function () {
            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: `/admin/solicitudes-de-insumos/obtener-detalle-de-insumos-clientside/${Id}`.proto().parseURL(),
                success: function (dataServer) {                                    
                    if (datatable != null) {                        
                        datatable.destroy();
                    }
                    if (datatable1 != null) {
                        datatable1.destroy();
                    }
                    if (datatable2 != null) {
                        datatable2.destroy();
                    }
                    options.aaData = dataServer;
                    datatable = $("#tbl-data-supply-detail-1").DataTable(options);
                    datatable1 = $("#tbl-data-supply-detail-2").DataTable(options);
                    datatable2 = $("#tbl-data-supply-detail-3").DataTable(options);
                }
            })
        });        
    };    

    var select = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/solicitudes-de-insumos/obtener-ordenes-de-servicio`.proto().parseURL()
        }).done(function (dataServer) {
            $("#purchaseOrderId").select2({                
                data: dataServer
            }).trigger('change');
        });
    };

    var validate = function () {
        $("#supply-order-detail-form").validate({      
            submitHandler: function (form) {
                $("#btnSave").addLoader();
                var formData = new FormData();                
                formData.append(`PurchaseOrderId`, $("#purchaseOrderId").val()); 
                var qty = 0;               
                $("#tbl-data-supply-detail-1 .supply-order").each(function (index, element) {
                    var providerSupplyId = $(element).data('id');
                    var supplyName = $(element).data('name');
                    var quantity = $(element).val();
                    qty= qty+quantity;
                    formData.append(`SupplyOrderDetailsBreakfast[${index}].ProviderSupplyId`, providerSupplyId);
                    formData.append(`SupplyOrderDetailsBreakfast[${index}].Quantity`, quantity);
                    formData.append(`SupplyOrderDetailsBreakfast[${index}].SupplyName`, supplyName);
                });
                $("#tbl-data-supply-detail-2 .supply-order").each(function (index, element) {
                    var providerSupplyId = $(element).data('id');
                    var supplyName = $(element).data('name');
                    var quantity = $(element).val();
                    qty= qty+quantity;
                    formData.append(`SupplyOrderDetailsLunch[${index}].ProviderSupplyId`, providerSupplyId);
                    formData.append(`SupplyOrderDetailsLunch[${index}].Quantity`, quantity);
                    formData.append(`SupplyOrderDetailsLunch[${index}].SupplyName`, supplyName);
                });
                $("#tbl-data-supply-detail-3 .supply-order").each(function (index, element) {
                    var providerSupplyId = $(element).data('id');
                    var supplyName = $(element).data('name');
                    var quantity = $(element).val();
                    qty= qty+quantity;
                    formData.append(`SupplyOrderDetailsDinner[${index}].ProviderSupplyId`, providerSupplyId);
                    formData.append(`SupplyOrderDetailsDinner[${index}].Quantity`, quantity);
                    formData.append(`SupplyOrderDetailsDinner[${index}].SupplyName`, supplyName);
                });
                if(qty>0){
                    $.ajax({
                        type: 'POST',
                        url: `/admin/solicitudes-de-insumos/registrar-detalle-solicitud-de-insumo`.proto().parseURL(),
                        processData: false,
                        contentType: false,
                        data: formData,
                        success: function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            window.location.href = `/admin/solicitudes-de-insumos`.proto().parseURL();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            $("#btnSave").removeLoader();
                        }
                    });
                }else{
                    toastr.error("Todos los insumos estan en cero", _app.constants.toastr.title.error);
                }
            }
        });
    };    

    return {
        init: function () {
            select();
            listAjax();
            validate();
        }
    };
}();

$(function () {
    SupplyOrderCreation.init();
});