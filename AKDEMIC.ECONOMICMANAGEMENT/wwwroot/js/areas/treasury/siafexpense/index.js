var InitApp = function () {
    var datatable = {
        expenses: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                scrollX: true,
                url: "/tesoreria/egresos-siaf/get/structure-expenses".proto().parseURL(),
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
                        title: "Clasificador de Gasto.",
                        data: "expenseClassifier"
                    },
                    {
                        title: "Nombre de Clasificador de Gasto.",
                        data: "expenseClassifierName"
                    },
                    {
                        title: "Cod Proyecto Actividad",
                        data: "projectActivityCode"
                    },
                    {
                        title: "Nombre Proyecto Actividad",
                        data: "projectActivityName"
                    },
                    {
                        title: "Meta",
                        data: "goals"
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
                        title: "Proveedor y/o Beneficiario",
                        data: "provider"
                    },
                    {
                        title: "Cod Centro de Costo",
                        data: "costCenterCod"
                    },
                    {
                        title: "Nombre Centro de Costo",
                        data: "costCenterName"
                    },
                    {
                        title: "Cod Actividad Operativa POA",
                        data: "pOAOperationalActivityCod"
                    },
                    {
                        title: "Nombre Actividad Operativa POA",
                        data: "pOAOperationalActivityName"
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
        load: {
            init: function () {
                $("#uploadForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.expenses.object.ajax.reload();

                            $("#upload_modal").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadForm");
                        });

                        return false;
                    }
                });
            }
        },
        init: function () {
            this.load.init();
        }
    };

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

    var requerid = {
        init: function () {
            if ($("#tbRol").val() != "") {
                $('#cost-center-select2').prop('disabled', true);
                $(".centHide").hide();
            }
        }
    }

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