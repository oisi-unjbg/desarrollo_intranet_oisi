var InitApp = function () {

    var datatable = {
        expenditure: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/tesoreria/provision-gastos/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "F. solicitud",
                        data: "date"
                    },
                    {
                        title: "Centro",
                        data: "dependency"
                    },
                    {
                        title: "SIAF",
                        data: "code"
                    },
                    {
                        title: "Documento ref.",
                        data: "document"
                    },
                    {
                        title: "A la orden de",
                        data: "order"
                    },
                    {
                        title: "Concepto",
                        data: "concept"
                    },
                    {
                        title: "Mes pago",
                        data: "month",
                        width: "70px"
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Estado",
                        data: "status",
                        width: "80px",
                        orderable: false,
                        render: function (data) {
                            switch (data) {
                                case 2: return `<span class="m-badge m-badge--success m-badge--wide"> Aceptado </span>`;
                                case 3: return `<span class="m-badge m-badge--danger m-badge--wide"> Rechazado </span>`;
                                default: return `<span class="m-badge m-badge--metal m-badge--wide"> Pendiente </span>`;
                            }
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "70px",
                        orderable: false,
                        render: function (data) {
                            console.log(data.status);

                            if (data.status === 1) {
                                return `<button data-id="${data.id}" class="btn btn-success btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill approve" title="Admitir"><i class="la la-check"></i></button>`
                                    + ` <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill disapprove" title="No admitir"><i class="la la-close"></i></button>`;
                            } else {
                                return "---";
                            }
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                    .on("click", ".approve", function () {
                        var id = $(this).data("id");
                        changeState(id, true);
                    })
                    .on("click", ".disapprove", function () {
                        var id = $(this).data("id");
                        changeState(id, false);
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var changeState = function (id, status) {
        mApp.block(".m-content");
        $.ajax({
            url: "/tesoreria/provision-gastos/estado".proto().parseURL(),
            type: "POST",
            data: {
                id: id,
                approved: status
            }
        }).done(function () {
            datatable.expenditure.reload();
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
        }).fail(function (error) {
            if (error.responseText !== null && error.responseText !== "") toastr.error(error.responseText, _app.constants.toastr.title.error);
            else toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
        }).always(function () {
            mApp.unblock(".m-content");
        });
    };

    var form = {
        create: {
            object: $("#createForm").validate({
                submitHandler: function (e) {
                    mApp.block("#createForm");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $("#createAlert").addClass("m--hide");

                        form.create.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.expenditure.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#createForm");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    $("#cDependency").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    return {
        init: function () {
            datatable.expenditure.init();

            select.dependencies.init();
        }
    };
}();

$(function () {
    InitApp.init();
});