
var InitApp = function () {
    var startDatetime = $("#start-datetime").val();
    var endDateTime = $("#end-datetime").val();
    var datatable = {
        invoices: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            url: `/documentos-emitidos/recibos/get?startDatetime=${startDatetime}&endDateTime=${endDateTime}`.proto().parseURL()
                        }
                    }
                },
                columns: [
                    {
                        field: "type",
                        title: "Tipo",
                        template: function (row) {
                            switch (row.type) {
                                case 2: return "<span class='m-badge m-badge--warning m-badge--wide'>Boleta</span>";
                                case 3: return "<span class='m-badge m-badge--success m-badge--wide'>Factura</span>";
                                default:
                                    return "<span class='m-badge m-badge--primary m-badge--wide'>Boleta interna</span>";
                            }
                        }
                    },
                    {
                        field: "issueDate",
                        title: "Fecha Emision"
                    },
                    {
                        field: "number",
                        title: "Nro. de recibo"
                    },
                    {
                        field: "client",
                        title: "Cliente"
                    },
                    {
                        field: "amount",
                        title: "Monto Total",
                        textAlign: "right",
                        template: function (row) {
                            return row.amount.toFixed(2);
                        }
                    },
                    {
                        field: "sunatStatus",
                        title: "ESTADO SUNAT",
                        textAlign: "right",
                        template: function (row) {
                            if (row.type === 2 || row.type === 3) {
                                switch (row.sunatStatus) {
                                    case 1: return "<span class='m-badge m-badge--success m-badge--wide'>EMITIDO</span>";
                                    case 2: return "<span class='m-badge m-badge--warning m-badge--wide'>PENDIENTE</span>";
                                    case 3: return "<span class='m-badge m-badge--danger m-badge--wide'>ERROR</span>";
                                    case 4: return "<span class='m-badge m-badge--info m-badge--wide'>SIN EMITIR</span>";
                                    case 5: return "<span class='m-badge m-badge--danger m-badge--wide'>ANULADO</span>";
                                    default:
                                        return "<span class='m-badge m-badge--secondary m-badge--wide'>NO EMITIDO</span>";
                                }
                            } else {
                                return '--';
                            }
                        }
                    },
                    {
                        field: "options",
                        title: "OPCIONES",
                        textAlign: "center",
                        width: "500px",
                        template: function (row) {
                            if (row.type === 2 || row.type === 3) {
                                var buttons = "";

                                if (row.sunatStatus) {

                                    switch (row.sunatStatus) {
                                        case 1:
                                            buttons += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon download-ticket"><span><i class="la la-download"></i><span> Descargar Recibo </span></span></button> `;
                                            buttons += `<button data-id="${row.id}" class="btn btn-success btn-sm m-btn m-btn--icon download-cdr"><span><i class="la la-download"></i><span> Descargar CDR </span></span></button> `;
                                            buttons += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon cancel-document"><span><i class="la la-trash"></i><span> Anular </span></span></button> `;
                                            break;
                                        case 2:
                                            buttons += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon download-ticket"><span><i class="la la-download"></i><span> Descargar Recibo </span></span></button> `;
                                            buttons += `<button data-id="${row.id}" class="btn btn-warning btn-sm m-btn m-btn--icon queryTicket"><span><i class="la la-refresh"></i><span> Consultar </span></span></button> `;
                                            break;
                                        case 5:
                                            buttons += `<button data-id="${row.id}" class="btn btn-success btn-sm m-btn m-btn--icon download-cdr"><span><i class="la la-download"></i><span> Descargar CDR (Emisión) </span></span></button> `;

                                            switch (row.cancel_state.sunatStatus) {
                                                case 1:
                                                    buttons += `<button data-id="${row.cancel_state.id}" class="btn btn-danger btn-sm m-btn m-btn--icon download-cancel-cdr"><span><i class="la la-download"></i><span> Descargar CDR (Anulación) </span></span></button> `;
                                                    break;
                                                case 2:
                                                    buttons += `<button data-id="${row.cancel_state.id}" class="btn btn-warning btn-sm m-btn m-btn--icon queryTicket-cancel"><span><i class="la la-refresh"></i><span> Consultar CDR (Anulación) </span></span></button> `;
                                                    break;
                                                default:
                                                    buttons += "";
                                            }
                                            break;
                                        default:
                                            buttons += '--';
                                    }

                                }

                                return buttons;
                            } else {
                                return '--';
                            }
                        }
                    }
                ]
            },
            init: function () {
                datatable.invoices.object = $("#invoice_table").mDatatable(datatable.invoices.options);
                datatable.invoices.optionsActions();
                $("#total-amount").text("0.00");

                var startDatetime = $("#start-datetime").val();
                var endDateTime = $("#end-datetime").val();
                $.ajax({
                    type: "get",
                    url: `/documentos-emitidos/recibos/monto-total/get?startDatetime=${startDatetime}&endDateTime=${endDateTime}`.proto().parseURL()
                })
                    .done((data) => {
                        $("#total-amount").text(parseFloat(data).toFixed(2));
                    });
                $("#search-by-date").click(function () {

                    var startDatetime = $("#start-datetime").val();
                    var endDateTime = $("#end-datetime").val();

                    if (datatable.invoices.object !== undefined) datatable.invoices.object.destroy();
                    datatable.invoices.options.data.source.read.url = `/documentos-emitidos/recibos/get?startDatetime=${startDatetime}&endDateTime=${endDateTime}`.proto().parseURL();
                    datatable.invoices.object = $("#invoice_table").mDatatable(datatable.invoices.options);
                    datatable.invoices.optionsActions();
                    $("#total-amount").text("0.00");

                    $.ajax({
                        type: "get",
                        url: `/documentos-emitidos/recibos/monto-total/get?startDatetime=${startDatetime}&endDateTime=${endDateTime}`.proto().parseURL()
                    })
                        .done((data) => {
                            $("#total-amount").text(parseFloat(data).toFixed(2));
                        });

                });
            },
            reload: function () {
                datatable.invoices.object.reload();
            },
            optionsActions: function () {
                datatable.invoices.object
                    .on("click", ".queryTicket", function () {
                        var id = $(this).data("id");

                        $(this).addClass("m-loader m-loader--light m-loader--right");
                        $(this).attr("disabled", "disabled");

                        $.ajax({
                            url: `/documentos-emitidos/${id}/consultar-ticket?type=1`,
                            type: "get"
                        })
                            .done(() => {
                                toastr.success("Consulta exitosa.", "COMPLETO");
                                datatable.invoices.reload();
                            })
                            .fail((jqXhr) => {
                                toastr.error(jqXhr.responseText, "ERROR");
                            })
                            .always(() => {
                                $(this).removeClass("m-loader m-loader--light m-loader--right");
                                $(this).removeAttr("disabled");
                            });
                    })
                    .on("click", ".queryTicket-cancel", function () {
                        var id = $(this).data("id");

                        $(this).addClass("m-loader m-loader--light m-loader--right");
                        $(this).attr("disabled", "disabled");

                        $.ajax({
                            url: `/documentos-emitidos/${id}/consultar-ticket?type=2`,
                            type: "get"
                        })
                            .done(() => {
                                toastr.success("Consulta exitosa.", "COMPLETO");
                                datatable.invoices.reload();
                            })
                            .fail((jqXhr) => {
                                toastr.error(jqXhr.responseText, "ERROR");
                            })
                            .always(() => {
                                $(this).removeClass("m-loader m-loader--light m-loader--right");
                                $(this).removeAttr("disabled");
                            });
                    })
                    .on("click", ".download-cdr", function () {
                        var id = $(this).data("id");

                        $(this).addClass("m-loader m-loader--light m-loader--right");
                        $(this).attr("disabled", "disabled");

                        $.ajax({
                            url: `/documentos-emitidos/${id}/obtener-cdr`,
                            type: "get"
                        })
                            .done((data) => {
                                toastr.success("Consulta exitosa.", "COMPLETO");
                                window.location.href = data;
                            })
                            .fail((jqXhr) => {
                                toastr.error(jqXhr.responseText, "ERROR");
                            })
                            .always(() => {
                                $(this).removeClass("m-loader m-loader--light m-loader--right");
                                $(this).removeAttr("disabled");
                            });
                    })
                    .on("click", ".download-cancel-cdr", function () {
                        var id = $(this).data("id");

                        $(this).addClass("m-loader m-loader--light m-loader--right");
                        $(this).attr("disabled", "disabled");

                        $.ajax({
                            url: `/documentos-emitidos/${id}/obtener-cancel-cdr`,
                            type: "get"
                        })
                            .done((data) => {
                                toastr.success("Consulta exitosa.", "COMPLETO");
                                window.location.href = data;
                            })
                            .fail((jqXhr) => {
                                toastr.error(jqXhr.responseText, "ERROR");
                            })
                            .always(() => {
                                $(this).removeClass("m-loader m-loader--light m-loader--right");
                                $(this).removeAttr("disabled");
                            });
                    })
                    .on("click", ".sendDocument", function () {
                        var id = $(this).data("id");

                        $(this).addClass("m-loader m-loader--light m-loader--right");
                        $(this).attr("disabled", "disabled");

                        $.ajax({
                            url: `/documentos-emitidos/${id}/emitir-documento`,
                            type: "get"
                        })
                            .done(() => {
                                toastr.success("El documento ha sido emitido satisfactoriamente.", "EMITIDO");
                                datatable.invoices.reload();
                            })
                            .fail((jqXhr) => {
                                toastr.error(jqXhr.responseText, "ERROR");
                                console.log(jqXhr);
                            })
                            .always(() => {
                                $(this).removeClass("m-loader m-loader--light m-loader--right");
                                $(this).removeAttr("disabled");
                            });
                    })
                    .on("click", ".download-ticket", function () {
                        var id = $(this).data("id");
                        window.location.href = `/documentos-emitidos/${id}/imprimir-recibo`;
                    })
                    .on("click", ".cancel-document", function () {
                        var id = $(this).data("id");
                        $("#cancel-document-form").find("#InvoiceId").val(id);
                        $("#cancel-document-modal").modal("show");
                    });

            }
        },
        init: function () {
            datatable.invoices.init();
        }
    };

    var datetime = {

        init: function () {
            var submitFormObject = $("#cancel-document-form").validate({
                rules: {
                    InvoiceId: {
                        required: true
                    },
                    Description: {
                        required: true
                    }
                },
                submitHandler: function (form, e) {
                    e.preventDefault();
                    mApp.block(form);

                    $(form).ajaxSubmit({
                        success: function () {
                            toastr.success("El documento se ha anulado satisfactoriamente.");
                            submitFormObject.resetForm();
                            $("#cancel-document-modal").modal(hide);
                            datatable.invoices.reload();
                        },
                        error: function () {
                            toastr.error("El documento no se ha podido anular.");
                        },
                        complete: function () {
                            mApp.unblock(form);
                        }
                    });
                }
            });

            $("#start-datetime").datepicker();
            $("#end-datetime").datepicker();
        }
    };

    var reports = {

        downloadExcel: function () {
            $("#download-excel").click(function () {

                var startDatetime = $("#start-datetime").val();
                var endDateTime = $("#end-datetime").val();

                window.location.href = `/documentos-emitidos/recibos/get-reporte?startDate=${startDatetime}&endDate=${endDateTime}`;
            });
        },
        init: function () {
            reports.downloadExcel();
        }
    };

    return {
        init: function () {
            datatable.init();
            datetime.init();
            reports.init();
        }
    }

}();

$(function () {
    InitApp.init();
});