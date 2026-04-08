var index = function () {

    var datatable = {
        detailed: {
            object: null,
            options: {
                ajax: {
                    url: `/reportes/conceptos-ingresos/get-detallado`,
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.cashierId = $("#select_cashier").val();
                    }
                },
                columns: [
                    {
                        data: "cashier",
                        title : "Cajero"
                    },
                    {
                        data: "invoice",
                        title : "Serie"
                    },
                    {
                        data: "conceptDescription",
                        title : "Concepto"
                    },
                    {
                        data: "client",
                        title : "Cliente"
                    },
                    {
                        data: "date",
                        title : "Fecha"
                    },
                    {
                        data: "totalAmount",
                        title : "Monto"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "PDF",
                        action: function () {
                            var start = $("#startDate").val();
                            var end = $("#endDate").val();
                            var cashierId = $("#select_cashier").val();
                            var url = `/reportes/conceptos-ingresos/detallado/pdf?startDate=${start}&endDate=${end}&cashierId=${cashierId}`;
                            window.open(url, "_blank");
                        }
                    },
                ]
            },
            reload: function () {
                if (datatable.detailed.object == null) {
                    datatable.detailed.object = $("#data-table").DataTable(datatable.detailed.options);
                } else {
                    datatable.detailed.object.ajax.reload();
                }
            },
        }
    }

    var select2 = {
        cashier: {
            init: function () {
                $.ajax({
                    url: `/usuarios-cajero/get`,
                    type : "GET"
                })
                    .done(function (e) {
                        $("#select_cashier").select2({
                            data: e,
                            placeholder : "Seleccionar cajero"
                        })
                    })
            }
        },
        init: function () {
            select2.cashier.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#btn-show").on("click", function () {
                datatable.detailed.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }
    
    return {
        init: function () {
            select2.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});