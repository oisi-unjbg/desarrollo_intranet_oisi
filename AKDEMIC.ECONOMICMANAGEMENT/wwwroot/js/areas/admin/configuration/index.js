var InitApp = function () {
    var switchInput = {
        init: function () {
            this.hasPartialPayment.init();
            this.multiplePayments.init();
            this.conceptToDocumentaryProcedure.init();
            this.CanEditTicket.init();
            this.IncludeSignature.init();
            this.validatePayments.init();
            this.allowDependencySelection.init();
        },
        hasPartialPayment: {
            init: function () {
                $("#HasPartialPayment").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        multiplePayments: {
            init: function () {
                $("#MultiplePayments").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        conceptToDocumentaryProcedure: {
            init: function () {
                $("#ConceptToDocumentaryProcedure").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        CanEditTicket: {
            init: function () {
                $("#CanEditTicket").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        IncludeSignature: {
            init: function () {
                $("#IncludeSignature").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        validatePayments: {
            init: function () {
                $("#ValidatePayments").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        allowDependencySelection: {
            init: function () {
                $("#AllowDependencySelection").bootstrapSwitch({
                    onText: "Si",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        }
    };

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
                            text: "Se actualizaran las variables del sistema. Esto afecttará de manera inmediata a las funcionalidades relacionadas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {

                                if ($("#EvaluationsByCompetence").prop("checked")) {

                                    var total = 0;

                                    arrayEvaluations.forEach(function (element) {
                                        total += (element.percentage * 1);
                                    });

                                    if (total !== 100) {
                                        swal({
                                            title: "Datos incorrectos",
                                            text: "El porcentaje total de las evaluaciones debe ser igual a 100",
                                            type: "error",
                                            showCancelButton: false,
                                            confirmButtonText: "Ok",
                                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                        });

                                        return false;
                                    }
                                }

                                mApp.block("#configForm");

                                var formData = new FormData($(e)[0]);

                                $.ajax({
                                    url: $(e).attr("action"),
                                    type: "POST",
                                    data: formData,
                                    contentType: false,
                                    processData: false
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
        dependency: {
            init: function () {
                //$.ajax({
                //    url: ("/centros-costo/get").proto().parseURL()
                //}).done(function (data) {
                //    $("#administrativeDependencySelect").select2({
                //        data: data.items,
                //        minimumResultsForSearch: 10
                //    });
                //    $("#administrativeDependencySelect").val($("#administrativeDependencyId").val()).trigger("change");

                //    $("#investigationDependencySelect").select2({
                //        data: data.items,
                //        minimumResultsForSearch: 10
                //    });
                //    $("#investigationDependencySelect").val($("#investigationDependencyId").val()).trigger("change");
                //});
            }
        },
        concept: {
            init: function () {
                $.ajax({
                    url: ("/conceptos/json/get").proto().parseURL()
                }).done(function (data) {
                    $("#dummieConceptSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#dummieConceptSelect").val($("#dummieConceptId").val()).trigger("change");
                });
            }
        },
        init: function () {
            this.dependency.init();
            this.concept.init();
        }
    };

    return {
        init: function () {
            switchInput.init();
            form.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});