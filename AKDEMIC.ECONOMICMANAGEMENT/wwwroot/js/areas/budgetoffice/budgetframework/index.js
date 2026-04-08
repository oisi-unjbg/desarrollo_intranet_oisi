var InitApp = function () {
    var datatable = {
        budget: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                url: "/oficina-presupuesto/marco-presupuestal/getDatatable".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Centro de Costo",
                        data: "costCenter"
                    },
                    {
                        title: "Marco Presupuestal",
                        data: "budget"
                    },
                    {
                        title: "Año",
                        data: "year"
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

    var select = {
        costCenter: {
            init: function () {
                $.ajax({
                    url: ("/oficina-presupuesto/marco-presupuestal/getCostCenter").proto().parseURL()
                }).done(function (data) {
                    $("#cost-center-select2").select2({
                        data: data.results,
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    var form = {
        add: {
            init: function () {
                $("#addBudgetFrameworkForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#addBudgetFrameworkForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.budget.reload();

                            $("#add_modal").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#add-alert-text").html(error.responseText);
                            else $("#add-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#addBudgetFrameworkForm");
                        });

                        return false;
                    }
                });
            }
        },
        init: function () {
            this.add.init();
        }
    };

    return {
        init: function () {
            datatable.budget.init();
            select.costCenter.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});