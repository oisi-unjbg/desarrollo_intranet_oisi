var InitApp = function () {

    var datatable = {
        expenses: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/dependencia/salida-gastos/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                pageLength: 50,
                serverSide: true,
                orderable: [],
                columns: [
                    {
                        title: "Centro costo",
                        data: "dependency"
                    },
                    {
                        title: "Usuario",
                        data: "user",
                        oderable: false
                    },
                    {
                        title: "Responsable",
                        data: "name",
                        oderable: false
                    },
                    {
                        title: "Motivo",
                        data: "description",
                        oderable: false
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Estado",
                        data: "state",
                        oderable: false
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        }
    };

    return {
        init: function () {
            datatable.expenses.init();
        }
    };
}();

$(function () {
    InitApp.init();
});