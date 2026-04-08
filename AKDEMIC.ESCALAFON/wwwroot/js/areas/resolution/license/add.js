var license = function () {
    var licenseAlert = {
        init: function () {
            $.ajax({
                url: `/resolucion/usuarios/${$("#UserId").val()}/licencias/alerta`,
                type: "GET"
            }).done(function (result) {
                $("#messageAlert").text(result.message);

                if (!result.hasLicenseTimeLeft) {
                    $("#add-form :input").prop("disabled", true);
                    $("#messageAlert").addClass("text-danger");
                } else
                {
                    $("#messageAlert").addClass("text-success");
                }
            });
        }
    };

    var modal = {
        init: function () {
            this.events();
        },
        create: {
            object: $("#add-form-modal").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        modal.create.clear();
                        modal.create.update(parseInt($("#Type").val()));
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                    });
                }
            }),
            show: function (type) {
                $("#btnSave").removeLoader();
                switch (type) {
                    case 2:
                        $("#exampleModalLabel").text("Agregar Tipo de Licencia/Permiso");
                        $("#labelName").text("Nombre de Tipo de Licencia/Permiso: ");
                        break;
                }
                $("#Type").val(type);
                $("#addModal").modal("toggle");
            },
            update: function (type) {
                switch (type) {
                    case 2:
                        $("#LicenseResolutionTypeId").empty();
                        $("#LicenseResolutionTypeId").html(`<option value="0" selected disabled>Seleccione un Tipo de Licencia</option>`);
                        select2.licenseResolutionType.load();
                        break;
                }
            },
            clear: function () {
                modal.create.object.resetForm();
            }
        },
        events: function () {
            $("#btnLicenseResolutionTypeAdd").on("click", function () {
                modal.create.show(2);
            });
        }
    };

    var select2 = {
        init: function() {
            this.licenseResolutionType.init();
            this.documentType.init();
        },
        licenseResolutionType: {
            init: function() {
                $("#LicenseResolutionTypeId").select2();
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipos-de-licencia/get`.proto().parseURL()
                }).done(function (result) {
                    $("#LicenseResolutionTypeId").select2({
                        data: result
                    });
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

    var switchInput = {
        init: function () {
            this.isRemunerated.init();
        },
        isRemunerated: {
            init: function () {
                $("#IsRemunerated").bootstrapSwitch({
                    onText: _app.sharedLocalizer.general.yes,
                    offText: _app.sharedLocalizer.general.no,
                    onColor: "success",
                    offColor: "danger"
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
            $("#add-form input, select, .btn-submit").attr("disabled", true);
            
            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
            .done(function (result) {
                location.href = `/resolucion/usuarios/${result.userId}/licencias/${result.licenseId}/detalle`.proto().parseURL();
            })
            .fail(function (e) {
                $("#add-form input, select, .btn-submit").attr("disabled", false);
                hidePageLoader();
                showToastrFail(e.responseText);
            });
        }
    };

    var validate = {
        init: function () {
            $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            licenseAlert.init();
            modal.init();
            switchInput.init();
            datepicker.init();
            validate.init();
            select2.init();
        }
    };

}();

$(function () {
    license.init();
});
