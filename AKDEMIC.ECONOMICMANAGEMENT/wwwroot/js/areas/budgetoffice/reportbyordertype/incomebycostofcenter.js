var InitApp = function () {
    var datatable = {
        classifiers: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/oficina-presupuesto/reportes/ingresos-por-centro-de-costo/list".proto().parseURL(),
                data: function (data) {
                    data.searchValue = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "account"
                    },
                    {
                        title: "Centro de costo",
                        data: "name"
                    },
                    {
                        title: "Monto total",
                        data: "totalAmount",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    return {
        init: function () {
            datatable.classifiers.init();
        }
    };
}();

$(function () {
    InitApp.init();
});