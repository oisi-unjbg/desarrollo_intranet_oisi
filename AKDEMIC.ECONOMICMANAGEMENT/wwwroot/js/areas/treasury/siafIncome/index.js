var InitApp = function () {
    var datatable = {
        expenses: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                scrollX: true,
                url: "/tesoreria/ingreso-siaf/get/structure-income".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.DependecyId = $("#cost-center-select2 option:selected").val();
                    data.CaseFile = $("#tbCaseFile").val();
                    data.Year = $("#tbYear").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Año de Ejecución",
                        data: "executionYear"
                    },
                    {
                        title: "Mes de Ejecución",
                        data: "executionMonth"
                    },
                    {
                        title: "Expediente (Siaf)",
                        data: "caseFile"
                    },
                    {
                        title: "Fuente de Financiamiento",
                        data: "financingSource"
                    },
                    {
                        title: "Cod Documento",
                        data: "documentCod"
                    },
                    {
                        title: "Nombre de Documento",
                        data: "documentName"
                    },
                    {
                        title: "Num de Documento",
                        data: "documentNum"
                    },
                    {
                        title: "Fecha de Documento.",
                        data: "documentDate"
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
                        title: "Clasificador de Ingreso.",
                        data: "incomeClassifier"
                    },
                    {
                        title: "Nombre de Clasificador de Ingreso.",
                        data: "incomeClassifierName"
                    },
                    {
                        title: "Cod Centro de Costo",
                        data: "costCenterCod"
                    },
                    {
                        title: "Nombre Centro de Costo",
                        data: "costCenterName"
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
        loadIncome: {
            init: function () {
                $("#uploadIncomeForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadIncomeForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.expenses.object.ajax.reload();

                            $("#upload_modal_income").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadIncomeForm");
                        });

                        return false;
                    }
                });
            }
        },
        init: function () {
            this.loadIncome.init();
        }
    };

    var requerid = {
        init: function () {
            if ($("#tbRol").val() != "") {
                $('#cost-center-select2').prop('disabled', true);
                $(".centHide").hide();
            }
        }
    }

    var select = {
        costCenter: {
            init: function () {
                $.ajax({
                    url: ("/tesoreria/egresos-siaf/getCostCenter").proto().parseURL()
                }).done(function (data) {
                    $("#cost-center-select2").select2({
                        data: data
                    });
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#btnSearch").click(function () {
                datatable.expenses.object.ajax.reload();
            });

            $("#btnClearSearch").click(function () {
                $("#tbCaseFile").val("");
                $("#tbYear").val("");
                $("#cost-center-select2").val($("#cost-center-select2 option:first").val()).trigger("change");

                datatable.expenses.object.ajax.reload();
            });
        }
    }
    return {
        init: function () {
            datatable.expenses.init();
            select.costCenter.init();
            form.init();
            search.init();
            requerid.init();
        }
    };
}();

$(function () {
    InitApp.init();
});