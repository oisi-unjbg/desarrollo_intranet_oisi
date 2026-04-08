var RequirementDetail = function () {
    var OrderId = $("#OrderId").val();
    var Id = $("#Id").val();
    var private = {
        objects: {}
    };

    var itemsDatatable = null;
    var receveidDatatable = null;
    
    var events = function () {
        private.objects["tbl-files"].on("click", ".download", function () {
            var aid = $(this).data("id");
            $.fileDownload(`/ordenes-de-compra/descargar-archivo/${aid}`.proto().parseURL(), {
                httpMethod: 'GET', successCallback: function (url) {

                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }
            });
        });

        itemsDatatable.on("click", ".details", function () {
            var uId = $(this).data("id");
            var name = $(this).data("name");
            var total = $(this).data("total");
            $("#item").text(name);
            $("#request").text("Total solicitadas: " + total);
            $("#receveid-modal").one("shown.bs.modal", function () {
                dataTable.received.init(uId);
            });
            $("#receveid-modal").modal("show");

        });
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/ordenes-de-compra/listar-archivos/${Id}`.proto().parseURL()
        },
        columns: [
            { data: "fileName" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<a class="btn btn-secondary" href="/descargar-archivo/${data.path}" download> <i class="flaticon-download"></i> </a>`;
                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: ""
        },
        columns: [
            { title: "Item", data: "item" },
            { title: "Und. Medida", data: "unitMeasurementItem" },
            { title: "Req Cant.", data: "quantityItem" },
            { title: "Recepcionadas", data: "received" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = '';
                    tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" data-total="${data.quantityItem}" data-name="${data.item}"> <i class="flaticon-eye"></i> </button> `;
                    return tmp;

                }
            }
        ]
    };

    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: ""
        },
        columns: [
            { title: "Usuario", data: "user" },
            { title: "Fecha", data: "createdAtFormat" },
            { title: "Recepcionadas Ant.", data: "quantityItemPre" },
            { title: "Recepcionadas Post.", data: "quantityItemPost" },
            { title: "Observación", data: "observation" },
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
        },
        items: {
            init: function () {
                options2.ajax.url = `/ordenes-de-compra/lista-server-no-entregados/items/${Id}`.proto().parseURL();
                if (itemsDatatable != null) {
                    itemsDatatable.destroy();
                }
                else {
                    itemsDatatable = $(".items-datatable").DataTable(options2);
                    events();

                }
            },
            reload: function () {
                itemsDatatable.ajax.reload();
            }
        },
        received: {
            init: function (uId) {
                options3.ajax.url = `/ordenes-de-compra/lista-server-no-entregados/recibidos-historial/${uId}/${Id}`.proto().parseURL();
                if (receveidDatatable != null) {
                    receveidDatatable.destroy();
                }
                else {
                    receveidDatatable = $(".receveid-datatable").DataTable(options3);

                }
            },
            reload: function () {
                receveidDatatable.ajax.reload();
            },
            destroy: function () {
                receveidDatatable.destroy();
                $(".receveid-datatable").empty();
                receveidDatatable = null;
            }
        },
    };

    var eventhide = function () {
        $("#receveid-modal").on("hidden.bs.modal", function () {
            dataTable.received.destroy(); $("#createAlert").addClass("m--hide").hide();
            $("#item").text("");
            $("#request").text("");
        });
    }

    return {
        init: function () {            
            dataTable.init();
            dataTable.items.init();
            eventhide();
        }
    };
}();
$(function () {
    RequirementDetail.init();
});