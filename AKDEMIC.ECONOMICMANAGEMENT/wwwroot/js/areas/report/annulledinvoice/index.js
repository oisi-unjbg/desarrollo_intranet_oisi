var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                ajax: {
                    url: "/reportes/recibos-anulados/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.userId = $("#cashier-select").val();
                    }
                },
                columns: [
                    {
                        title: "Recibo",
                        data: "invoice"
                    },
                    {
                        title: "Fecha Pago",
                        data: "date"
                    },
                    {
                        title: "Nombre",
                        data: "client"
                    },
                    {
                        title: "Total",
                        data: null,
                        className: "text-right",
                        render: function (data) {
                            return `<span> S/. ${data.total.toFixed(2)} </span>`;
                        }
                    },
                    {
                        title: "Cajero",
                        data: "cashier"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reportes/recibos-anulados/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        startDate: $("#startDate").val(),
                                        endDate: $("#endDate").val(),
                                        userId: $("#cashier-select").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            )
                                .done(function () {
                                })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            load: function () {
                if (this.object === null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        init: function () {
            this.cashier.init();
        },
        cashier: {
            init: function () {
                $.ajax({
                    url: "/usuarios-cajero/get".proto().parseURL()
                }).done(function (data) {

                    data.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $("#cashier-select").select2({
                        data: data,
                        placeholder: "Seleccionar cajero",
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    var event = {
        init: function () {
            $("#search").on("click", function () {
                datatable.payments.load();
            });
        }
    };

    return {
        init: function () {
            event.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});