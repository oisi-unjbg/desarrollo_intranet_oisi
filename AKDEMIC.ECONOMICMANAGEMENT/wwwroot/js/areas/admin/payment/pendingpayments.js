var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/estado-pagos/pendientes/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                order: [[2, "desc"]],
                columns: [
                    {
                        data: "type",
                        title: "Tipo",
                        width: 100,
                        render: function (data) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${data}</span>`;
                        }
                    },
                    {
                        data: "user",
                        title: "Solicitante"
                    },
                    {
                        data: "concept",
                        title: "Concepto"
                    },
                    {
                        data: "issueDate",
                        title: "Fecha emisión",
                        width: 100
                    },
                    {
                        data: "totalamount",
                        title: "Monto Total",
                        width: 90,
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: "status",
                        title: "Estado",
                        orderable: false,
                        width: 100,
                        className: "text-center",
                        render: function (data) {
                            switch (data) {
                                case 1: return "<span class='m-badge m-badge--warning m-badge--wide'>Pendiente</span>";
                                case 2: return "<span class='m-badge m-badge--success m-badge--wide'>Pagado</span>";
                                case 3: return "<span class='m-badge m-badge--danger m-badge--wide'>Anulado</span>";
                                default:
                                    return "<span class='m-badge m-badge--secundary m-badge--wide'>--</span>";
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            return '<button data-paymentid="' + row.id + '" type="button" class="btn btn-sm m-btn m-btn--icon btn-success btn-approve"><span><i class="la la-check"></i><span> Aprobar </span></span></button>';
                        }
                    }
                ]
            },
            events: {
                buttons: function () {
                    $("#data-table")
                        .on("click", ".btn-approve", function () {
                            var id = $(this).data("id");
                            $.ajax({
                                url: `/admin/estado-pagos/pendientes/actualizar/${id}`.proto().parseURL(),
                                type: "POST",
                            }).done(function () {
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.payments.reload();
                            }).fail(function (e) {
                                if (e.responseText !== null && e.responseText !== "") {
                                    toastr.error(e.responseText, _app.constants.toastr.title.error);
                                }
                                else {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        })
                },
                init: function () {
                    this.buttons();
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events.init();
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        init: function () {
            datatable.payments.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.payments.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
