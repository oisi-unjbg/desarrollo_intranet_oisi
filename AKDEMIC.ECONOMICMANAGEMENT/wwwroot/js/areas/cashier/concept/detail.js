var InitApp = function () {
    var datatable = {
        conceptHistory: {
            object: null,
            options: {
                ajax: {
                    url: `/conceptos/${$("#Id").val()}/historial/get`.proto().parseURL(),
                    type: "GET",
                },
                columns: [
                    {
                        data: "oldAmount",
                        title: "Monto Anterior",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: "amount",
                        title: "Monto Nuevo",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: "createdBy",
                        title: "Usuario"
                    },
                    {
                        data: "createdAt",
                        title: "Fecha de Modificación"
                    },
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        init: function () {
            datatable.conceptHistory.init();
        }
    };
    var form = {
        object: $("#editForm").validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                mApp.block("#editForm");

                $.ajax({
                    url: $(form).attr("action"),
                    type: "POST",
                    data: $(form).serialize()
                }).done(function () {
                    datatable.conceptHistory.reload();
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock("#editForm");
                });
            }
        }),
    };
    var select2 = {
        init: function () {
            this.classifiers.init();
            this.dependencies.init();
            this.currentAccounts.init();
            this.accountingPlans.init();
            this.conceptDistributions.init();
            this.contasoft.init();
        },
        classifiers: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/clasificadores/get".proto().parseURL()
                }).done(function (data) {
                    $("#ClassifierId").select2({
                        data: data.items
                    });

                    $("#ClassifierId").val($("#old-classifierId").val()).trigger("change");

                });
            }
        },
        dependencies: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/centros-costo/usuario/get".proto().parseURL()
                }).done(function (data) {
                    $("#DependencyId").select2({
                        data: data.items,
                    });

                    $("#DependencyId").val($("#old-dependencyId").val()).trigger("change");
                });
            }
        },
        accountingPlans: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/planes-contables/get".proto().parseURL()
                }).done(function (data) {
                    $("#AccountingPlan").select2({
                        data: data
                    });

                    $("#AccountingPlan").val($("#old-accountingPlan").val()).trigger("change");
                });
            }
        },
        currentAccounts: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/cuentas-corrientes/get".proto().parseURL()
                }).done(function (data) {
                    $("#CurrentAccount").select2({
                        data: data
                    });
                    $("#CurrentAccount").val($("#old-currentAccount").val()).trigger("change");
                });
            }
        },
        conceptDistributions: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/distribucion-conceptos/get".proto().parseURL()
                }).done(function (data) {
                    $("#ConceptDistributionId").select2({
                        data: data.items
                    });
                    $("#ConceptDistributionId").val($("#old-conceptDistributionId").val()).trigger("change");
                });
            }
        },
        contasoft: {
            init: function () {
                $("#ContasoftConceptId").select2({
                    allowClear: true,
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        delay: 1000,
                        url: "/conceptos/get-conceptos-contasoft".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                search: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        }
    };
    var events = {
        init: function () {
            $('#IsDividedAmount').change(function () {
                if (this.checked) {
                    $("#ConceptDistributionBlock").removeClass("m--hide");
                    $("#ConceptDistributionId").rules("add", { required: true });
                } else {
                    $("#ConceptDistributionBlock").addClass("m--hide");
                    $("#ConceptDistributionId").rules("remove", "required");
                }
            });
        }
    };

    var switches = {
        init: function () {
            $("[data-switch=true]").bootstrapSwitch();
        }
    }

    return {
        init: function () {
            datatable.init();
            select2.init();
            events.init();
            switches.init();
        }
    }
}();

$(function () {
    InitApp.init();
});