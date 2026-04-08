var InitApp = function () {
    var datatable = {
        budget: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                url: "/oficina-presupuesto/saldo/getDatatable".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Centro de Costo",
                        data: "costCenter"
                    },
                    {
                        title: "Egreso",
                        data: "expense"
                    },
                    {
                        title: "Marco Presupuestal",
                        data: "budgetFramework"
                    },
                    {
                        title: "Año",
                        data: "year"
                    },
                    {
                        title: "Saldo",
                        data: "balance"
                    }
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
            datatable.budget.init();
        }
    };
}();

$(function () {
    InitApp.init();
});