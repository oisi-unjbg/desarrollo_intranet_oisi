var PurchaseOrder = function () {
   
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
            url: `/admin/ordenes-de-compra/obtener-ordenes-de-compra`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { data: "code" },
            { data: "fullName" },
            { data: "createdAt" },
            { data: "startDate" },
            { data: "endDate" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    if (row.state) {
                        return `<span class="m-badge m-badge--success m-badge--wide">Cumplido</span>`;
                    } else {
                        return `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                    }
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

    var options_order_details = {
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
            { data: "quantity" },
            { data: "quantity_solicited" },
            { data: "price" },
            { data: "status" },
        ],
        order: [[0, 'asc']],
        //rowGroup: {
        //    dataSrc: "supplyPackageName"
        //},
        columnDefs: [
            {
                visible: false,
                targets: 0
            }
        ],
        drawCallback: function (settings) {
            var api = this.api();
            var rows = api.rows({ page: 'all' }).nodes();
            var last = null;

            total = [];
            api.column(0, { page: 'all' }).data().each(function (group, i) {
                group_assoc = group.replace(/\s/g, "_");
                if (typeof total[group_assoc] != 'undefined') {
                    total[group_assoc] = parseFloat(total[group_assoc]) + parseFloat(api.column(5).data()[i]);
                } else {
                    total[group_assoc] = parseFloat(api.column(5).data()[i]);
                }
                if (last !== group) {
                    $(rows).eq(i).before(
                        '<tr class="group">' +
                        '<td colspan="4">' + group + '</td>' +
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
        $.ajax({
            type: 'GET',
            url: `/admin/ordenes-de-compra/obtener-insumos`.proto().parseURL()
        }).done(function (dataServer) {
            $("#supplyId").select2({
                minimumResultsForSearch: -1,
                data: dataServer
            });
        });        
    };   


    var events = {
        datatable_init: function () {           
            private.objects["tbl-data"].on("click", ".details", function () {
                var id = $(this).data('id');
                $("#add_order_detail_modal").modal("show");
                if (private.objects["tbl-order-detail-data"] != null) {
                    private.objects["tbl-order-detail-data"].destroy();
                }
                options_order_details.ajax.url = `/admin/ordenes-de-compra/obtener-detalle-orden-de-compra/${id}`.proto().parseURL();
                private.objects["tbl-order-detail-data"] = $("#tbl-data-order-detail").DataTable(options_order_details);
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
            select();
            dataTable.init();
            inputs.init();
            //validate.add();
            //validate.edit();
        }
    };
}();

$(function () {
    PurchaseOrder.init();
});