var InitApp = function () {
    var datatable = {
        expenses: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                url: "/tesoreria/egresos-siaf/derivados/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Expediente",
                        data: "record"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Nombre",
                        data: "client"
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Docu. A.",
                        data: "documenta"
                    },
                    {
                        title: "Concepto",
                        data: "description"
                    },
                    {
                        title: "Recibir",
                        data: null,
                        render: function (data) {

                            if (data.received) {
                                return `Recibido`;
                            }

                            return `<button class="btn btn-primary btn-sm m-btn--icon btn-sm m-btn--icon-only btn-received" data-id=${data.id}><i class="la la-check"></i></button>`;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-received', function (e) {
                    var id = $(this).data("id");

                    mApp.block(".m-portlet__body");

                    $.ajax({
                        url: "/tesoreria/egresos-siaf/derivados/recibido".proto().parseURL(),
                        type: "POST",
                        data: {
                            id: id
                        }
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.expenses.reload();
                    }).fail(function () {
                        toastr.success(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock(".m-portlet__body");
                    });
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    return {
        init: function () {
            datatable.expenses.init();
        }
    };
}();

$(function () {
    InitApp.init();
});