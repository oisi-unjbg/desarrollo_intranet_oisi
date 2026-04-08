var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {       
                ajax: {
                    url: "/reportes/pagos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.type = $("#type-select").val();
                        data.formatId = $("#format-select").val();
                        data.userId = $("#cashier-select").val();
                    }
                },
                columns: [
                    {
                        title: "Serie",
                        data: "series"
                    },
                    {
                        title: "Número",
                        data: "number"
                    },
                    {
                        title: "Fec. Pago",
                        data: "date"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Razon Social",
                        data: "client"
                    },
                    {
                        title: "Clasificador",
                        data: "classifier"
                    },
                    {
                        title: "Producto / Servicio",
                        data: "concept"
                    },
                    {
                        title: "Cantidad",
                        data: "quantity"
                    },
                    {
                        title: "Importe",
                        data: null,
                        className: "text-right",
                        render: function (data) {
                            return `<span> S/. ${data.total.toFixed(2)} </span>`;
                        }
                    },
                    {
                        title: "N° Cta.",
                        data: "account"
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

                            $.fileDownload(`/reportes/pagos/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        startDate: $("#startDate").val(),
                                        endDate: $("#endDate").val(),
                                        type: $("#type-select").val(),
                                        formatId: $("#format-select").val(),
                                        userId: $("#cashier-select").val(),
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
                totalCalculated = 0;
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
            this.type.init();
            this.format.init();
            this.cashier.init();
        },
        type: {
            init: function () {
                $("#type-select").select2();

                $("#type-select").on("change", function (e) {
                    var type = $(this).val();
                    console.log(type);

                    switch (type) {
                        case 1:
                        case '1':
                            $("#format-select-container").removeClass("m--hide");
                            $("#cashier-select-container").addClass("m--hide");
                            break;
                        case 2:
                        case '2':
                            $("#format-select-container").addClass("m--hide");
                            $("#cashier-select-container").removeClass("m--hide");
                            break;
                        default:
                            $("#format-select-container").addClass("m--hide");
                            $("#cashier-select-container").addClass("m--hide");
                            break;
                    }
                });
            }
        },
        format: {
            init: function () {
                $.ajax({
                    url: "/formatos-banco/get".proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $("#format-select").select2({
                        data: data.items,
                        placeholder: "Seleccionar formato",
                        minimumResultsForSearch: 10
                    });
                });
            }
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