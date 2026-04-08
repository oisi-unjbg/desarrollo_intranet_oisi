var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/reportes/ingreso-diario-cajero/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;

                        data.date = $("#date").val();
                    }
                },
                columns: [
                    {
                        title: "Partida",
                        data: "code"
                    },
                    {
                        title: "Denominación",
                        data: "name"
                    },
                    {
                        title: "Del Día",
                        className: "text-right",
                        data: "amount"
                    },
                    {
                        title: "Saldo Anterior",
                        className: "text-right",
                        data: "prevAmount"
                    },
                    {
                        title: "Acumulado",
                        className: "text-right",
                        data: "total"
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Reporte PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reportes/ingreso-diario-cajero/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        date: $("#date").val(),
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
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

    var datepicker = {
        init: function () {
            $("#date").datepicker();
        }
    }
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
            datepicker.init();
        }        
    };
}();

$(function () {
    InitApp.init();
});