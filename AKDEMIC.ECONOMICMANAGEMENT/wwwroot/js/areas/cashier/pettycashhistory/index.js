var InitApp = function () {
    var datatable = {
        object: null,
        options: {
            data: {
                source: {
                    read: {
                        method: "GET",
                        url: "/historial/cajas/get".proto().parseURL()
                    }
                }
            },
            columns: [
                {
                    field: "date",
                    title: "Fecha"
                    //width: 150
                },
                {
                    field: "invoices",
                    title: "Nro. recibos"
                },
                {
                    field: "annulled",
                    title: "Anulados"
                },
                {
                    field: "initial",
                    title: "Inicial",
                    textAlign: "right",
                    template: function (row) {
                        return `S/. ${row.initial.toFixed(2)}`;
                    }
                },
                {
                    field: "collected",
                    title: "Recaudado",
                    textAlign: "right",
                    template: function (row) {
                        return `S/. ${row.collected.toFixed(2)}`;
                    }
                },
                {
                    field: "declared",
                    title: "Declarado",
                    textAlign: "right",
                    template: function (row) {
                        return `S/. ${row.declared.toFixed(2)}`;
                    }
                },
                {
                    field: "options",
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    template: function (row) {
                        var detailUrl = `/historial/detalle/${row.id}`.proto().parseURL();
                        return `<a href="${detailUrl}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="flaticon-coins"></i><span> Detalle </span></span></a>`;
                    }
                }
            ]
        },
        init: function() {
            datatable.object = $(".m-datatable").mDatatable(datatable.options);
        }
    }
    var excel = {
        init: function () {
            $("#btnExportExcel").click(function () {
                $.fileDownload(`/historial/detalle/excel-todos-pagos`.proto().parseURL(),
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
    }
    return {
        init: function () {
            datatable.init();
            excel.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});

