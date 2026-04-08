var InitApp = function () {

    var datatable = {
        payments: {
            object: null,
            options: {
                serverSide: false,
                ordering: false,
                ajax: {
                    url: `/matricula/pagos-pendientes/get`.proto().parseURL(),
                    type: "GET",
                    dataSrc: ""
                },
                columns: [
                    {
                        data: "type",
                        title: "Tipo",
                        width: "120px",
                        render: function (data) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${data}</span>`;
                        }
                    },
                    {
                        data: 'code',
                        title: 'Código',
                        width: "70px"
                    },
                    {
                        data: 'concept',
                        title: 'Concepto'
                    },
                    {
                        data: "issueDate",
                        title: "Fecha emisión",
                        width: "150px"
                    },
                    {
                        data: 'import',
                        title: 'Importe',
                        width: "150px",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ],
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();

                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };

                    // Total over all pages
                    total = api
                        .column(4)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    // Update footer
                    $(api.column(4).footer()).html("S/. " + total.toFixed(2));
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        }
    };

    return {
        init: function () {
            datatable.payments.init();
        }
    };
}();

$(function () {
    InitApp.init();
});