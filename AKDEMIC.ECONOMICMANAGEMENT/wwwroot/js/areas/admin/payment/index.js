var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/estado-pagos/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.status = $("#PaymentStatus").val();
                    }
                },
                order: [[2, "desc"]],
                columns: [
                    {
                        data: "type",
                        title: "Tipo",
                        width: 100,
                        render: function (data) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${data}</span>`;
                        }
                    },
                    {
                        data: "concept",
                        title: "Concepto"
                    },
                    {
                        data: "code",
                        title: "Usuario",
                        width: 100
                    },
                    {
                        data: "user",
                        title: "Nombre completo"
                    },
                    {
                        data: "issueDate",
                        title: "Fecha emisión",
                        width: 100
                    },
                    {
                        data: "totalamount",
                        title: "Monto Total",
                        width: 90,
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: "status",
                        title: "Estado",
                        orderable: false,
                        width: 100,
                        className: "text-center",
                        render: function (data) {
                            switch (data) {
                                case 1: return "<span class='m-badge m-badge--warning m-badge--wide'>Pendiente</span>";
                                case 2: return "<span class='m-badge m-badge--success m-badge--wide'>Pagado</span>";
                                case 3: return "<span class='m-badge m-badge--danger m-badge--wide'>Anulado</span>";
                                default:
                                    return "<span class='m-badge m-badge--secundary m-badge--wide'>--</span>";
                            }
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        init: function () {
            datatable.payments.init();

            $("#PaymentStatus").change(function () {
                datatable.payments.reload();
            });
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
    };
}();

$(function () {
    InitApp.init();
});
