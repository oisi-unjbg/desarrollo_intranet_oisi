var InitApp = function () {

    var budgetDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        bFilter: false,
        order: [[1, 'asc']],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'Excel',
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/oficina-presupuesto/reportes/saldo-por-centro-de-costo/get-excel`.proto().parseURL(),
                        {
                            httpMethod: 'GET',
                            data: {
                            },
                            successCallback: function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            }
                        }
                    ).done(function () {
                        //toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    })
                        .fail(function () {
                            toastr.error("Error al descargar el archivo", "Error");
                        })
                        .always(function () {
                            $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                        });
                }
            },
            {
                text: 'PDF',
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/oficina-presupuesto/reportes/saldo-por-centro-de-costo/get-pdf`.proto().parseURL(),
                        {
                            httpMethod: 'GET',
                            data: {
                            },
                            successCallback: function () {
                           //     toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            }
                        })
                        .always(function () {
                            $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                        }).done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                        });
                }
            }
        ],
        ajax: {
            url: "/oficina-presupuesto/reportes/saldo-por-centro-de-costo/list".proto().parseURL(),
            data: function (d) {
                delete d.columns;
            }
        },
        columns: [
            {
                title: "Código",
                data: "code"
            },
            {
                title: "Centro de costo",
                data: "dependency"
            },
            {
                title: "Saldo",
                data: "balance",
                className: "text-right",
                render: function (data) {
                    return "S/. " + data.toFixed(2);
                }
            },
            {
                title: "Saldo disponible",
                data: "available",
                className: "text-right",
                render: function (data) {
                    return "S/. " + data.toFixed(2);
                }
            }
        ],
    };

    var datatable = {
        init: function () {
            if (budgetDatatable === null) {
                budgetDatatable = $(".budgetDatatable-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                budgetDatatable.ajax.reload();
            }
        },
        initEvents: function () {
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    };
}();

$(function () {
    InitApp.init();
});