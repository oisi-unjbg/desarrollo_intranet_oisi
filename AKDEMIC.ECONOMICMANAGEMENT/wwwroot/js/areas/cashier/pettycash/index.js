var InitApp = function () {
    var canEditTicket = $("#CanEditTicket").val() == 'true' || $("#CanEditTicket").val() == 'TRUE' || $("#CanEditTicket").val() == 'True';
    var datatable = {
        invoices: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            url: "/caja/recibos/get".proto().parseURL()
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
                        field: "state",
                        title: "Estado",
                        template: function (row) {
                            if (row.state) return '<span class="m-badge m-badge--danger m-badge--wide">Anulado</span>';
                            else return '<span class="m-badge m-badge--success m-badge--wide">Pagado</span>';
                        }
                    },
                    //{
                    //    field: "detail",
                    //    title: "Detalle",
                    //    sortable: false,
                    //    filterable: false,
                    //    template: function (row) {
                    //        return '<button data-id="' + row.id + '" class="btn btn-secondary btn-sm m-btn m-btn--icon detail"><span><i class="la la-edit"></i><span> Detalle </span></span></button>';
                    //    }
                    //},
                    //{
                    //    field: "anulled",
                    //    title: "Anular",
                    //    sortable: false,
                    //    filterable: false,
                    //    template: function (row) {
                    //        if (row.state) return "---";
                    //        return '<button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon delete"><span><i class="la la-edit"></i><span> Anular </span></span></button>';
                    //    }
                    //},
                    {
                        field: "options",
                        title: "Opciones",
                        sortable: false,
                        filterable: false,
                        template: function (row) {
                            var tpm = "";

                            if (row.state) {
                                tpm += '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only detail" title="Detalle"><i class="la la-eye"></i></button>';
                            } else {
                                var editUrl = `/caja/recibo/${row.id}/editar`.proto().parseURL();

                                if (canEditTicket) {
                                    tpm += '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only detail" title="Detalle"><i class="la la-eye"></i></button>'
                                        + ` <a href="${editUrl}" class="btn btn-brand btn-sm m-btn m-btn--icon m-btn--icon-only" title="Editar"><i class="la la-edit"></i></a>`
                                        + ' <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only delete" title="Anular"><i class="la la-trash"></i></button>';

                                } else {
                                    tpm += '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only detail" title="Detalle"><i class="la la-eye"></i></button>'
                                        + ' <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only delete" title="Anular"><i class="la la-trash"></i></button>';
                                }
                            }

                            tpm += `<a href='/pagos/recibo/generar-pdf?id=${row.id}' target='_blank' class='btn ml-1 btn-primary btn-sm m-btn--icon btn-answers'><i class='la la-print'></i>Reimprimir</a>`;

                            return tpm;
                        }
                    }
                ]
            },
            init: function () {
                datatable.invoices.object = $("#invoice_table").mDatatable(datatable.invoices.options);

                $("#invoice_table")
                    .on("click", ".delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Anular el recibo generado?",
                            text: "Una vez anulado no podrá cambiar su estado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, anularlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            html: `Una vez anulado no podrá cambiar su estado.</br>
                                       <div class="form-group m-form__group col-xl-12">
                                            <div class="m-input  m-input--solid">
                                                <label for="Reason"></label>
                                                <textarea placeholder="Observación" class="form-control" id="observation" style="resize:none;" required></textarea>
                                            </div>
                                        </div>`,
                            preConfirm: () => {
                                var observation = $("#observation").val();
                                if ($.trim(observation) == "") {
                                    $('#observation').addClass('invalid').after('<div class="invalid-feedback">El campo es obligatorio</div>');
                                    return false;
                                }
                            },
                        }).then(function (result) {
                            if (result.value) {

                                var observation = $("#observation").val();

                                $.ajax({
                                    url: "/caja/recibo/anular".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id,
                                        observation: observation
                                    }
                                }).done(function () {
                                    datatable.invoices.reload();

                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                }).fail(function (error) {
                                    if (error.responseText !== null && error.responseText !== "")
                                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                                    else
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                });

                            }
                        });
                    })
                    .on("click", ".detail", function () {
                        var id = $(this).data("id");

                        $("#detail_modal").modal("show");
                        datatable.details.load(id);
                    });
            },
            reload: function () {
                datatable.invoices.object.reload();
            }
        },
        details: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            url: null
                        }
                    }
                },
                columns: [
                    {
                        field: "concept",
                        title: "Concepto"
                    },
                    {
                        field: "cost",
                        title: "<span>Costo</span>",
                        textAlign: "right",
                        width: 70,
                        template: function (row) {
                            return row.cost.toFixed(2);
                        }
                    }
                ]
            },
            load: function (id) {
                if (datatable.details.object !== undefined && datatable.details.object !== null) datatable.details.object.destroy();

                datatable.details.options.data.source.read.url = `/caja/recibo/${id}/detalle`.proto().parseURL();
                datatable.details.object = $("#detail_table").mDatatable(datatable.details.options);
            }
        },
        init: function () {
            datatable.invoices.init();
        }
    }

    var pettyCash = {
        simulator: function () {
            swal.queue([
                {
                    title: "Simular cierre",
                    confirmButtonText: "Continuar",
                    cancelButtonText: "Cancelar",
                    text: "Este cierre de caja solo es una simulación del cierre final a partir de los pagos realizados hasta el momento",
                    type: "warning",
                    showLoaderOnConfirm: true,
                    showCancelButton: true
                }
            ]).then((result) => {
                if (result.value) {
                    swal({
                        input: "number",
                        title: "Monto recaudado",
                        text: "Ingrese el monto total recaudado",
                        showLoaderOnConfirm: true,
                        showCancelButton: true,
                        confirmButtonText: "Continuar",
                        cancelButtonText: "Cancelar"
                    }).then((result) => {
                        if (result.value) {
                            if ($.isNumeric(result.value)) {
                                window.location.href = `/caja/simular-cierre/${result.value}`.proto().parseURL();
                            } else {
                                swal({
                                    type: "error",
                                    title: "Valor incorrecto",
                                    text: "Debe ingresar un valor númerico válido"
                                });
                            }
                        }
                    });
                }
            });
        },
        close: function () {
            swal.queue([
                {
                    title: "Cierre de caja",
                    confirmButtonText: "Continuar",
                    cancelButtonText: "Cancelar",
                    text: "Se procederá a cerrar la caja, una vez cerrada no podrá registrar nuevos pagos en la misma",
                    type: "warning",
                    showLoaderOnConfirm: true,
                    showCancelButton: true
                }
            ]).then((result) => {
                if (result.value) {
                    swal({
                        input: "number",
                        title: "Monto recaudado",
                        text: "Ingrese el monto total recaudado",
                        showLoaderOnConfirm: true,
                        showCancelButton: true,
                        confirmButtonText: "Continuar",
                        cancelButtonText: "Cancelar"
                    }).then((result) => {
                        if (result.value) {
                            if ($.isNumeric(result.value)) {
                                _app.modules.form.post("/caja/cierre".proto().parseURL(), { declaredAmount: result.value });
                            } else {
                                swal({
                                    type: "error",
                                    title: "Valor incorrecto",
                                    text: "Debe ingresar un valor númerico válido"
                                });
                            }
                        }
                    });
                }
            });
        },
        init: function () {
            $("#simulator").click(function () {
                pettyCash.simulator();
            });

            $("#close").click(function () {
                pettyCash.close();
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            pettyCash.init();
        }
    }

}();

$(function () {
    InitApp.init();
});