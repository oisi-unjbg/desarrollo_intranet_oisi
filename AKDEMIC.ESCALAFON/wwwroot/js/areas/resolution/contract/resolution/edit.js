
var resolution = function () {

    var select2 = {
        init: function () {
            this.dependencies.init();
            this.documentType.init();
            this.categories.init();
            this.conditions.init();
            this.dedications.init();
        },
        dedications: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/dedicacion/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#TeacherDedicationId").select2({
                        data: result
                    });

                    if ($("#TeacherDedicationIdDefault").val() !== "") {
                        $("#TeacherDedicationId").val($("#TeacherDedicationIdDefault").val()).trigger("change");
                    }
                });
            }
        },
        conditions:{
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/condiciones-laborales/get").proto().parseURL()
                }).done(function (result) {
                    $("#ConditionId").select2({
                        data: result
                    });
                    if ($("#ConditionIdDefault").val() !== "") {
                        $("#ConditionId").val($("#ConditionIdDefault").val()).trigger("change");
                    }

                    $("#ConditionId").prop("disabled", false);
                });
            }
        },
        categories:{
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/categorias-laborales/get").proto().parseURL()
                }).done(function (result) {
                    $("#CategoryId").select2({
                        data: result
                    });
                    if ($("#CategoryIdDefault").val() !== "") {
                        $("#CategoryId").val($("#CategoryIdDefault").val()).trigger("change");
                    }

                    $("#CategoryId").prop("disabled", false);
                });
            }
        },
        dependencies: {
            init: function () {
                $("#Dependency").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                $("#Dependency").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/dependencias/get").proto().parseURL()
                }).done(function (result) {
                    $("#Dependency").select2({
                        allowClear: true,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result
                    });
                    if ($("#DependencyDefault").val() !== "") {
                        $("#Dependency").val($("#DependencyDefault").val()).trigger("change");
                    }

                    $("#Dependency").prop("disabled", false);
                });
            }
        },
        documentType: {
            init: function () {
                $("#DocumentType").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            this.dates.init();
        },
        dates: {
            init: function () {
                $("#ExpeditionDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $("#BeginDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#EndDate").datepicker("setStartDate", e.date);
                });

                $("#EndDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#BeginDate").datepicker("setEndDate", e.date);
                });

                $("#BeginDate, #ExpeditionDate").datepicker("setEndDate", moment().toDate());
            }
        }
    };

    var form = {
        submit: function (formElement) {
            showPageLoaderForSaving();
            var formData = new FormData($(formElement).get(0));
            $("#edit-form input, select, .btn-submit").attr("disabled", true);

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (result) {
                    location.href = `/resolucion/usuarios/${result.userId}/contratos/tipos/${result.resolutionTypeId}/resoluciones/${result.resolutionId}/detalle`.proto().parseURL();
                })
                .fail(function (e) {
                    $("#edit-form input, select, .btn-submit").attr("disabled", false);
                    hidePageLoader();
                    showToastrFail(e.responseText);
                });
        }
    };

    var validate = {
        init: function () {
            $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    var switchInput = {
        init: function () {
            this.IsAcademicActivity.init();
        },
        IsAcademicActivity: {
            init: function () {
                $("#IsAcademicActivity").bootstrapSwitch({
                    onText: _app.sharedLocalizer.general.yes,
                    offText: _app.sharedLocalizer.general.no,
                    onColor: "success",
                    offColor: "danger"
                });
                if ($('#IsAcademicActivity').is(':checked')) {
                    $("#TeacherActivityContainer").css("display", "flex");
                }
                this.events();
            },
            events: function () {
                $('#IsAcademicActivity').on('switchChange.bootstrapSwitch', function (e) {
                    if ($(this).is(':checked')) {
                        $("#TeacherActivityContainer").css("display", "flex");
                    } else {
                        $("#TeacherActivityContainer").css("display", "none");
                    }
                });
            }
        }
    };

    var externalInstitution = {
        init: function () {
            if ($("#resolutionType").val() === "Instituciones Externas") {
                $("#ExternalOrganizationContainer").css("display", "flex");
            } else {
                $("#ExternalOrganizationContainer").css("display", "none");
            }
        }
    };

    return {
        init: function () {
            externalInstitution.init();
            switchInput.init();
            select2.init();
            datepicker.init();
            validate.init();
        }
    };

}();

$(function () {
    resolution.init();
});
