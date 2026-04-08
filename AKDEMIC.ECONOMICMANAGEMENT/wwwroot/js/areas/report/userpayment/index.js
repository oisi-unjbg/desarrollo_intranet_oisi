var InitApp = function () {

    var status = {
        1: { "title": "Pendiente", "class": " m-badge--metal" },
        2: { "title": "Pagado", "class": " m-badge--success" },
        3: { "title": "Anulado", "class": " m-badge--danger" }
    };

    var datatable = {
        payments: {
            object: null,
            options: {
                serverSide: false,
                responsive: false,
                scrollX: true,
                ajax: {
                    url: "/reportes/pagos-usuario/pagos/get".proto().parseURL(),
                    type: "GET",
                    dataSrc: "",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.code = $("#code").val();
                        data.type = $("input[name='type-radio']:checked").val();
                        data.search = $("#search2").val();
                    }
                },
                orderable: [],
                columns: [
                    {
                        data: "term",
                        width: "100px",
                        title: "Periodo"
                    },
                    {
                        data: "concept",
                        title: "Concepto",
                    },
                    {
                        data: "type",
                        title: "Tipo",
                        width: "100px",
                        render: function (data) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${data}</span>`;
                        }
                    },
                    {
                        data: "issueDate",
                        width: "100px",
                        title: "Fecha emisión"
                    },
                    {
                        data: "total",
                        title: "Monto",
                        className: "text-right",
                        width: "120px",
                        render: function (data) {
                            console.log(data);
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: "status",
                        title: "Estado",
                        width: "100px",
                        render: function (data) {
                            return '<span class="m-badge ' + status[data].class + ' m-badge--wide">' + status[data].title + "</span>";
                        }
                    },
                    {
                        data: "paymentDate",
                        width: "100px",
                        title: "Fecha pago"
                    },
                    {
                        data: "invoice",
                        width: "120px",
                        title: "Recibo"
                    },
                    {
                        data: "voucher",
                        width: "120px",
                        title: "Voucher"
                    },
                    {
                        data: "voucherDate",
                        width: "100px",
                        title: "F. Voucher"
                    },
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#payments-table").DataTable(this.options);
                    this.object.columns.adjust().draw();
                }
                else {
                    this.object.clear().draw();
                    this.object.ajax.reload();
                    this.object.columns.adjust().draw();
                }
            },
            empty: function () {
                if (this.object != null)
                    this.object.clear().draw();
            }
        },
        init: function () {

        }
    };

    var searchInput = {
        validate: function () {
            var code = $("#code_user").val();

            if (code === "") {
                datatable.payments.destroy();
                $("#info-portlet").addClass("m--hide");

                swal("Debe ingresar un usuario", "Debe ingresar un código de usuario primero.", "warning");
                return;
            }

            mApp.blockPage();

            $.ajax({
                type: "GET",
                url: `/reportes/pagos-usuario/${code}/valida`.proto().parseURL(),
                data: {
                    type: $("input[name='type-radio']:checked").val()
                }
            }).done(function (data) {
                $("#code").val(data.code);
                $("#fullname").val(data.name);
                $("#dni").val(data.dni);
                datatable.payments.reload();

                $("#empty-message").hide();
                $("#info-portlet").removeClass("m--hide");
                $("#table-container").show();
            }).fail(function () {
                $("#empty-message").show();
                $("#table-container").hide();
                $("#info-portlet").addClass("m--hide");
                datatable.payments.empty();

                swal("Usuario incorrecto", "El código de usuario ingresado no existe.", "error");
            }).always(function () {
                mApp.unblockPage();
            });
        },
        init: function () {
            $("#code_search").on("click", function () {
                searchInput.validate();
            });

            $("#code_user").on("keypress", function (e) {
                if (e.keyCode === 13) searchInput.validate();
            });
        }
    }

    return {
        init: function () {
            searchInput.init();
        }
    }
}();

$(function () {
    InitApp.init();
});