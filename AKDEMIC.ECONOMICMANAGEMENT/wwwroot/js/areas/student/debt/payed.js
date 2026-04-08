var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/deudas/pagadas/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Concepto",
                        data: "description"
                    },
                    {
                        title: "Fecha de Pago",
                        data: "paymentDate"
                    },
                    {
                        title: "Total",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            return "S/. " + data.total.toFixed(2);
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.payments.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.payments.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})