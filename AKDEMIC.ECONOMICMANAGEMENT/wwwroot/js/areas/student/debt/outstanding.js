
var InitApp = function () {
    var datatable = {
        object: null,
        options: {
            data: {
                source: {
                    read: {
                        method: "GET",
                        url: "/deudas/pendientes/get".proto().parseURL()
                    }
                }
            },
            columns: [
                {
                    field: "id",
                    title: "#",
                    sortable: false,
                    width: 40,
                    textAlign: "center",
                    selector: { class: "m-checkbox--solid m-checkbox--brand", name: "Payments" }
                },
                {
                    field: "type",
                    title: "Tipo",
                    width: 100,
                    template: function (row) {
                        return `<span class="m-badge m-badge--brand m-badge--wide">${row.type}</span>`;
                    }
                },
                {
                    field: "concept",
                    title: "Concepto"
                },
                {
                    field: "issueDate",
                    title: "Fecha emisión"
                },
                {
                    field: "totalamount",
                    title: "Monto Total",
                    textAlign: "right",
                    template: function (row) {
                        return "S/. " + row.totalamount.toFixed(2);
                    }
                }
            ]
        },
        init: function () {
            datatable.object = $(".m-datatable").mDatatable(datatable.options);

            datatable.object.on("m-datatable--on-check m-datatable--on-uncheck m-datatable--on-layout-updated", function (e) {
                var checkedNodes = datatable.object.rows(".m-datatable__row--active").nodes();
                var count = checkedNodes.length;

                $("#m_datatable_selected_number").html(count);
                var totalPagar = 0.0;
                if (count > 0) {
                    $("#m_datatable_group_action_form").collapse("show");
                    for (var i = 0; i < count; i++) {
                        var rowData = checkedNodes[i].innerText;
                        totalPagar = totalPagar + parseFloat(rowData.split("/. ").pop());
                    }
                } else {
                    $("#m_datatable_group_action_form").collapse("hide");
                    for (var i = 0; i < count; i++) {
                        var rowData = checkedNodes[i].innerText;
                        totalPagar = totalPagar + parseFloat(rowData.split("/. ").pop());
                    }
                }
                $("#totalAmountToPay").text(`Total a Pagar : S/. ${totalPagar.toFixed(2)}`);
            });
        }
    };

    var events = {
        init: function () {
            this.visa();
        },
        visa: function () {
            $("#visa").on("click", function (e) {
                e.preventDefault();
                $("#create-form").submit();
                $("#visa").addLoader();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});
