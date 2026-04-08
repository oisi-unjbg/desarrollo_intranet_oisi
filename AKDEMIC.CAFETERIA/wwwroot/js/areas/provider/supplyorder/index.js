var SupplyOrder = function () {
    var private = {
        objects: {}
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/proveedor/solicitudes-de-insumos/obtener-solicitudes-de-insumos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { data: "code" },
            { data: "fullName" },
            { data: "createdAt" },        
            {
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = "";
                    if (data.state) {
                        tmp += `<span class="m-badge m-badge--success m-badge--wide">Entregado</span>`;                             
                    } else {
                        tmp += `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                    }
                    return tmp;

                }
            },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-sm btn-info details"> <i class="fa fa-eye"></i> </button>`


                }
            }
        ]
    };

    var options_supply_details = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: ``,
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { data: "supplyPackageName" },
            { data: "supplyName" },
            { data: "ummc" },
            { data: "quantity" }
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

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".details", function () {
                //var id = $(this).data('id');
                //$("#add_supply_detail_modal").modal("show");
                //if (private.objects["tbl-supply-detail-data"] != null) {
                //    private.objects["tbl-supply-detail-data"].destroy();
                //}
                //options_supply_details.ajax.url = `/proveedor/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}`.proto().parseURL();
                //private.objects["tbl-supply-detail-data"] = $("#tbl-data-supply-detail").DataTable(options_supply_details);
                var id = $(this).data('id');
                $("#add_supply_detail_modal").modal("show");
                if (private.objects["tbl-supply-detail-data-1"] != null) {
                    private.objects["tbl-supply-detail-data-1"].destroy();
                } 
                if (private.objects["tbl-supply-detail-data-2"] != null) {
                    private.objects["tbl-supply-detail-data-2"].destroy();
                }  
                if (private.objects["tbl-supply-detail-data-3"] != null) {
                    private.objects["tbl-supply-detail-data-3"].destroy();
                }      
                options_supply_details.ajax.url =`/proveedor/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}/1`.proto().parseURL();
                private.objects["tbl-supply-detail-data-1"] = $("#tbl-data-supply-detail-1").DataTable(options_supply_details);
                
                options_supply_details.ajax.url = `/proveedor/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}/2`.proto().parseURL();
                private.objects["tbl-supply-detail-data-2"] = $("#tbl-data-supply-detail-2").DataTable(options_supply_details);
                
                options_supply_details.ajax.url = `/proveedor/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}/3`.proto().parseURL();
                private.objects["tbl-supply-detail-data-3"] = $("#tbl-data-supply-detail-3").DataTable(options_supply_details);
            });

        }

    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            //validate.add();
            //validate.edit();
        }
    };
}();

$(function () {
    SupplyOrder.init();
});