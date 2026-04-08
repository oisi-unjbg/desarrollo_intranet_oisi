var InitApp = function () {

    var totalAmount = 0;
    var availableAmount = 0;

    var datatable = {
        budget: {
            object: null,
            options: {
                responsive: false,
                scrollX: true,
                processing: true,
                serverSide: true,
                filter: false,
                lengthChange: false,
                paging: false,          
                ordering: false,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "",
                    "infoEmpty": "",
                    "zeroRecords": "No existen registros",
                    "info": "",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": ">>",
                        "previous": "<<"
                    }
                },
                ajax: {
                    url: "/dependencia/saldo-presupuestal/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.search = "";
                        data.id = $("#dependency").val();
                    }
                },
                data: [],
                columns: [
                    {
                        title: "Fecha",
                        data: "date",
                        width: "75px"
                    },
                    {
                        title: "SIAF",
                        data: "siaf"
                    },
                    {
                        title: "Recibo ingreso",
                        data: "invoice"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "A la orden",
                        data: "order"
                    },
                    {
                        title: "Concepto",
                        data: "concept"
                    },
                    {
                        title: "Mes",
                        data: "month"
                    },
                    {
                        title: "Transferencia",
                        data: "transfer",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Provisión",
                        data: "provision",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Debe",
                        data: "income",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Haber",
                        data: "expense",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Saldo",
                        data: null,
                        className: "text-right",
                        render: function (data) {
                            totalAmount = totalAmount + data.income - data.expense + data.transfer;
                            return "S/. " + totalAmount.toFixed(2);
                        }
                    },
                    {
                        title: "Disponible",
                        data: null,
                        className: "text-right",
                        render: function (data) {
                            availableAmount = availableAmount + data.income - data.expense - data.provision + data.transfer;
                            return "S/. " + availableAmount.toFixed(2);
                        }
                    }
                ],
                rowCallback: function (row, data, index) {
                    if (data.income > 0 || data.transfer > 0) {
                        $('td', row).css('color', 'Green');
                    }
                    else if (data.expense > 0 || data.transfer < 0) {
                        $('td', row).css('color', 'Red');
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', {
                        text: 'PDF',
                        action: function () {
                            $.fileDownload(`/dependencia/saldo-presupuestal/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        id: $("#dependency").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () { alert('Falló la descarga del archivo!'); })
                                .always(function () {
                                });
                        }
                    }
                ]
            },

            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            load: function () {
                totalAmount = 0;
                availableAmount = 0;

                if (this.object === null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/dependencia/saldo-presupuestal/dependencias/get".proto().parseURL()
                }).done(function (data) {
                    $("#dependency").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    var event = {
        init: function () {
            $("#search").on("click", function () {

                if ($("#dependency").val() == null) {
                    toastr.error("Debe seleccionar un centro de costo", _app.constants.toastr.title.error);
                    return;
                }

                datatable.budget.load();
            });
        }
    };

    return {
        init: function () {
            event.init();
            select.dependencies.init();
        }
    };
}();

$(function () {
    InitApp.init();
});