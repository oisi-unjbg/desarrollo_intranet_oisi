var InitApp = function () {
    var form = {
        init: function () {
            this.configuration.init();
        },
        configuration: {
            init: function () {
                $("#configForm").validate({
                    submitHandler: function (e) {
                        swal({
                            title: "Confirmacíon de cambios",
                            text: "Se actualizaran las cuentas corrientes relacionadas al usuario.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                mApp.block("#configForm");

                                $.ajax({
                                    url: $(e).attr("action"),
                                    type: "POST",
                                    data: $(e).serialize()
                                }).done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                }).fail(function (error) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }).always(function () {
                                    mApp.unblock("#configForm");
                                });
                            }
                        });
                    }
                });
            }
        }
    };

    var select = {
        currentAccounts: {
            init: function () {
                $.ajax({
                    url: ("/cuentas-corrientes/get").proto().parseURL()
                }).done(function (data) {
                    $("#incomesAccountSelect").select2({
                        data: data,
                        minimumResultsForSearch: 10
                    });
                    $("#incomesAccountSelect").val($("#incomesAccountId").val()).trigger("change");

                    $("#expensesAccountSelect").select2({
                        data: data,
                        minimumResultsForSearch: 10
                    });
                    $("#expensesAccountSelect").val($("#expensesAccountId").val()).trigger("change");
                });
            }
        },
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    $(".dependency-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    $("#cutdependencySelect").val($("#cutDependencyId").val()).trigger("change");
                });
            }
        },
        init: function () {
            this.currentAccounts.init();
            this.dependencies.init();
        }
    };

    return {
        init: function () {
            form.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});