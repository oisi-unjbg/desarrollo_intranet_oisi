var InitApp = function () {
    var selectedPayments = [];

    var events = {
        init: function () {
            this.visa();
        },
        visa: function () {
            $("#visa").on("click", function (e) {
                e.preventDefault();

                if (selectedPayments.length == 0) {
                    return;
                }

                for (var i = 0; i < selectedPayments.length; i++) {
                    $("#create-form").append(`<input value="${selectedPayments[i]}" name="Payments" hidden>`);
                }

                $("#visa").addLoader();
                $("#create-form").submit();
            });
        }
    };

    var datatable = {
        payments: {
            object: null,
            options: {
                ajax: {
                    url: "/usuario/deudas-pendientes/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    dataSrc: "",
                    data: function (data) {
                        data.search = "";
                    }
                },
                serverSide: false,
                select: {
                    style: 'multi'
                },
                language: {
                    select: {
                        rows: {
                            _: "%d deudas seleccionadas",
                            0: "0 deudas seleccionadas (seleccione una deuda)",
                            1: "1 deuda seleccionada"
                        }
                    }
                },
                columns: [
                    {
                        data: null,
                        title: "Tipo",
                        width: "100px",
                        render: function (row) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${row.type}</span>`;
                        }
                    },
                    {
                        data: "concept",
                        title: "Descripción"
                    },
                    {
                        data: "issueDate",
                        title: "Fecha emisión"
                    },
                    {
                        data: null,
                        title: "Total",
                        className: "text-right",
                        render: function (row) {
                            return "S/. " + row.totalamount.toFixed(2);
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object
                    .on('select', function (e, dt, type, indexes) {
                        var count = datatable.payments.object.rows({ selected: true }).count();
                        var checkedNodes = datatable.payments.object.rows({ selected: true }).data();

                        var totalPagar = 0.0;
                        selectedPayments.length = 0;

                        for (var i = 0; i < count; i++) {
                            var nodeAmount = checkedNodes[i].totalamount;
                            totalPagar = totalPagar + parseFloat(nodeAmount);
                            selectedPayments.push(checkedNodes[i].id)
                        }

                        $("#totalAmountToPay").text(`Total a Pagar : S/. ${totalPagar.toFixed(2)}`);

                        if (count > 0) {
                        $("#m_datatable_group_action_form").collapse("show");
                        } else {
                            $("#m_datatable_group_action_form").collapse("hide");
                        }
                    })
                    .on('deselect', function (e, dt, type, indexes) {
                        var count = datatable.payments.object.rows({ selected: true }).count();
                        var checkedNodes = datatable.payments.object.rows({ selected: true }).data();

                        var totalPagar = 0.0;
                        selectedPayments.length = 0;

                        for (var i = 0; i < count; i++) {
                            var nodeAmount = checkedNodes[i].totalamount;
                            totalPagar = totalPagar + parseFloat(nodeAmount);
                            selectedPayments.push(checkedNodes[i].id)
                        }

                        $("#totalAmountToPay").text(`Total a Pagar : S/. ${totalPagar.toFixed(2)}`);

                        if (count > 0) {
                            $("#m_datatable_group_action_form").collapse("show");
                        } else {
                            $("#m_datatable_group_action_form").collapse("hide");
                        }
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };


    return {
        init: function () {
            datatable.payments.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
