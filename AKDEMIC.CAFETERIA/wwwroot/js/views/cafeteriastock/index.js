var CafeteriaStock = function () {
    var private = {
        objects: {}
    };
    var select = function () {
        $.ajax({
            type: 'GET',
            url: `/stock-de-insumos/obtener-proveedores`.proto().parseURL()
        }).done(function (dataServer) {
            $("#provider_select").select2({
                data: dataServer,
                placeholder: "Seleccionar",
                allowClear: true
            });
            $("#provider_select").on('change', function () {
                dataTable.init();
            });
            });

        $("#TurnType").select2({            
            placeholder: "Seleccionar",
            allowClear: true
        }).val(null).trigger("change"); ;
        $("#TurnType").on('change', function () {
            dataTable.init();
        });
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
            { "orderable": false, "targets": [2] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/stock-de-insumos/obtener-stock`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.providerId = $("#provider_select").val();
                values.turnTypeId = $("#TurnType").val();
            }
        },
        columns: [
            { data: "supplyPackageName" },
            { data: "supplyName" },
            { data: "quantity" },
            { data: "turn"}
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

    var dataTable = {
        init: function () {
            if (private.objects["tbl-data"] != null) {
                private.objects["tbl-data"].ajax.reload();
            } else {
                private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            }            
            //private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            //events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            select();
        }
    };
}();

$(function () {
    CafeteriaStock.init();
});