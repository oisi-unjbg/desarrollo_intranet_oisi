var SupplyOrder = function () {
    var private = {
        objects: {}
    };

    var select = function () {
        $.ajax({
            type: 'GET',
            url: `/almacen/solicitudes-de-insumos/obtener-proveedores`.proto().parseURL()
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
    };

    var select_event = function () {

    };

    var inputs = {
        init: function () {
            $("#search").doneTypingCustom(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/almacen/solicitudes-de-insumos/obtener-solicitudes-de-insumos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.providerId = $("#provider_select").val();
            }
        },
        columns: [
            { data: "code", "title" : "Código" },
            { data: "fullName", "title": "Empresa" },
            { data: "document", "title": "Documento" },
            { data: "purchaseOrder", "title" : "Orden de Compra"},
            { data: "createdAt", "title": "Fec. Creacion" },
            {
                title : "Detalle",
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-sm btn-info details"> <i class="fa fa-eye"></i> </button>`
                }
            },
            {
                title: "¿Está recibido?",
                data: null,
                title: "¿Está recibida?",
                render: function (data) {
                    if (data.state) {
                        return "Recibida"
                    } else {
                        return `<button data-id="${data.id}" class="btn btn-sm btn-info confirm"> Confirmar </button>`;
                    }

                }
            },
            {
                data: null,
                title: "Opciones",
                render: function (data) {
                    var tpm = "";
                    if (!data.state) {
                        tpm += `<button data-id="${data.id}"  type="button" class="btn btn-danger btn-delete m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                    } else {
                        tpm += "-";
                    }
                    return tpm;
                }
            }
        ],
        buttons: [
            {
                text: "Reporte de solicitudes",
                action: function () {
                    var url = `/almacen/solicitudes-de-insumos/obtener-solicitudes-de-insumos/excel`;
                    window.open(url, "_blank");
                }
            }
        ]
    };

    var options_supply_details = {
        columnDefs: [
            { "orderable": false, "targets": [2] }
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
            { data: "status" }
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

            private.objects["tbl-data"].on("click", ".btn-delete", function () {
                var aid = $(this).data('id');
                $(this).addLoader();
                $.ajax({
                    url: `/almacen/solicitudes-de-insumos/eliminar?id=${aid}`.proto().parseURL(),
                    type: "POST"
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    private.objects["tbl-data"].ajax.reload();
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    $(this).removeLoader();
                });
            });

            private.objects["tbl-data"].on("click", ".details", function () {
                //var id = $(this).data('id');
                //$("#add_supply_detail_modal").modal("show");
                //if (private.objects["tbl-supply-detail-data"] != null) {
                //    private.objects["tbl-supply-detail-data"].destroy();
                //}
                //options_supply_details.ajax.url = `/almacen/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}`.proto().parseURL();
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
                options_supply_details.ajax.url = `/almacen/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}/1`.proto().parseURL();
                private.objects["tbl-supply-detail-data-1"] = $("#tbl-data-supply-detail-1").DataTable(options_supply_details);

                options_supply_details.ajax.url = `/almacen/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}/2`.proto().parseURL();
                private.objects["tbl-supply-detail-data-2"] = $("#tbl-data-supply-detail-2").DataTable(options_supply_details);

                options_supply_details.ajax.url = `/almacen/solicitudes-de-insumos/obtener-detalle-de-insumos/${id}/3`.proto().parseURL();
                private.objects["tbl-supply-detail-data-3"] = $("#tbl-data-supply-detail-3").DataTable(options_supply_details);
            });

            private.objects["tbl-data"].on("click", ".confirm", function () {
                var aid = $(this).data('id');
                $(this).addLoader();
                $.ajax({
                    url: `/almacen/solicitudes-de-insumos/cambiar-estado`.proto().parseURL(),
                    type: "POST",
                    data: {
                        id: aid
                    }
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    private.objects["tbl-data"].ajax.reload();
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    $(this).removeLoader();
                });
            });

        }

    };

    var dataTable = {
        init: function () {
            if (private.objects["tbl-data"] != null) {
                private.objects["tbl-data"].ajax.reload();
            } else {
                private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            }
            events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            select();
            select_event();
            //validate.add();
            //validate.edit();
        }
    };
}();

$(function () {
    SupplyOrder.init();
});