var InvoiceTable = function () {
    var datatable = {
        payment: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/admin/cajeros/${$("#UserId").val()}/historial/${$("#pettycash").val()}/recibos/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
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
                            var editUrl = `/admin/cajeros/${$("#UserId").val()}/historial/detalle/${$("#pettycash").val()}/recibo/${data.id}/editar`.proto().parseURL();
                            return `<a href='/pagos/recibo/generar-pdf?id=${data.id}' target='_blank' class='btn btn-primary btn-sm m-btn--icon btn-answers'><i class='la la-print'></i>Reimprimir</a>`
                                + ` <a href='${editUrl}' class='btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only'><i class="la la-edit"></i></a>`;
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

                        $.fileDownload(`/admin/cajeros/${$("#UserId").val()}/historial/detalle/${$("#pettycash").val()}/excel`.proto().parseURL(),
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
                $.fileDownload(`/admin/cajeros/${$("#UserId").val()}/historial/detalle/${$("#pettycash").val()}/excel-todos-pagos`.proto().parseURL(),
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

    var form = {
        amount: {
            init: function () {
                $("#update-amount-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#update-amount-form");

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            window.location.reload();

                            $("#update-modal").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html(_app.constants.ajax.message.error);

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#update-amount-form");
                        });
                    }
                });
            }
        }
    };

    return {
        init: function () {
            datatable.payment.init();
            excel.init();
            form.amount.init();
        }
    };
}();

$(function () {
    InvoiceTable.init();
});