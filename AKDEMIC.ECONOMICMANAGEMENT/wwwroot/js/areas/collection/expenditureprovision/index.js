var InitApp = function () {

    var datatable = {
        expenditure: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/recaudacion/provision-gastos/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Centro",
                        data: "dependency"
                    },
                    {
                        title: "Concepto",
                        data: "concept"
                    },
                    {
                        title: "Fecha solicitud",
                        data: "date"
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
                        title: "Estado",
                        data: "status",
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