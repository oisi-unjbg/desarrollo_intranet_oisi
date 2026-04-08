var InitApp = function () {

    var datatable = {
        expenditure: {
            object: null,
            options: getSimpleDataTableConfiguration({
                serverSide: true,
                url: "/dependencia/provision-gastos/get".proto().parseURL(),
                data: function (data) {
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
                        title: "Documento Ref.",
                        data: "document"
                    },
                    {
                        title: "Orden",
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
                        orderable: false,
                        render: function (data) {
                            switch (data) {
                                case 2: return `<span class="m-badge m-badge--success m-badge--wide"> Aceptado </span>`;
                                case 3: return `<span class="m-badge m-badge--danger m-badge--wide"> Rechazado </span>`;
                                default: return `<span class="m-badge m-badge--metal m-badge--wide"> Pendiente </span>`;
                            }
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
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
                        if (error.responseText !== null && error.responseText !== "") $("#create-form-alert-txt").html(error.responseText);
                        else $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#create-form-alert").removeClass("m--hide").show();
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
                    url: "/dependencias/usuario/get".proto().parseURL()
                }).done(function (data) {
                    $("#cDependency").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            $("#cDate").datepicker().datepicker("setDate", new Date());
        }
    };

    return {
        init: function () {
            datatable.expenditure.init();
            select.dependencies.init();
            datepicker.init();
        }
    };
}();

$(function () {
    InitApp.init();
});