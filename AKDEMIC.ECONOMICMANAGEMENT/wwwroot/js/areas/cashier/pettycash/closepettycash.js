var InvoiceTable = function () {
    var datatable = {
        payment: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/caja/recibos/${$("#pettycash").val()}/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "number",
                        title: "Nro. de recibo"
                    },
                    {
                        data: "client",
                        title: "Cliente"
                    },
                    {
                        data: null,
                        title: "Monto Total",
                        className: "text-right",
                        render: function (data) {
                            return data.amount.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        title: "Estado",
                        render: function (data) {
                            if (data.state) return '<span class="m-badge m-badge--danger m-badge--wide">Anulado</span>';
                            else return '<span class="m-badge m-badge--success m-badge--wide">Pagado</span>';
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            return `<a href='/pagos/recibo/generar-pdf?id=${data.id}' target='_blank' class='btn btn-primary btn-sm m-btn--icon btn-answers'><i class='la la-print'></i>Reimprimir</a>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                //buttons: [
                //    'csv', 'excel', 'pdf'
                //],
                buttons: [{
                    text: 'Descargar Reporte - Excel',
                    action: function () {

                        $.fileDownload(`/historial/detalle/${$("#pettycash").val()}/excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {

                            console.log("entro");
                        })
                            .fail(function () { alert('File download failed!'); })
                            .always(function () {
                                console.log("always");
                            });

                    }
                }]
            },
            init: function () {
                datatable.payment.object = $("#data-table").DataTable(datatable.payment.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var excel = {
        init: function () {
            $("#btnExportExcel").click(function () {
                $.fileDownload(`/historial/detalle/${$("#pettycash").val()}/excel-todos-pagos`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data: {
                        },
                        successCallback: function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }
                    }
                ).done(function () {

                    console.log("entro");
                })
                    .fail(function () { alert('File download failed!'); })
                    .always(function () {
                        console.log("always");
                    });
            });
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.payment.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.payment.init();
            excel.init();
            search.init();
        }
    };
}();

$(function () {
    InvoiceTable.init();
});