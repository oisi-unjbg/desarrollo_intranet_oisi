
var study = function () {

    function formatCountry(state) {
        if (!state.flag) {
            return state.text;
        }
        var baseUrl = "http://www.geonames.org/flags/s";
        var $state = $(
            "<span><img src='" + baseUrl + "/" + state.flag.toLowerCase() + ".png' class='img-flag' /> " + state.text + "</span>"
        );
        return $state;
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
                    case 5:
                        $("#exampleModalLabel").text("Agregar Institución");
                        $("#labelName").text("Nombre de Institución: ");
                        break;
                }
                $("#Type").val(type);
                $("#addModal").modal("toggle");
            },
            update: function (type) {
                switch (type) {
                    case 5:
                        $("#InstitutionId").empty();
                        $("#InstitutionId").html(`<option value="0" selected disabled>Seleccione un Instituto</option>`);
                        select2.institutions.load();
                        break;
                }
            },
            clear: function () {
                modal.create.object.resetForm();
            }
        },
        events: function () {
            $("#btnInstitutionAdd").on("click", function () {
                modal.create.show(5)
            });
        }
    };


    var select2 = {
        init: function() {
            this.institutionType.init();
            this.institutions.init();

            this.country.init();
            this.country.initEvents();

            this.departments.init();
            this.departments.initEvents();

            this.provinces.init();
            this.provinces.initEvents();

            this.districts.init();

            this.country.fill("StudyCountryCode");
            this.departments.fill("StudyDepartmentId", null, false);
            this.provinces.fill("StudyProvinceId", null, false);
            this.districts.fill("StudyDistrictId", null, false);
            this.workerStudyModality.init();
        },
        workerStudyModality: {
            init: function () {
                $("#WorkerStudyModality").select2();
            }
        },
        country: {
            init: function() {
                $(".select2-country").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
            },
            initEvents: function() {
                $(".select2-country").on("change",
                    function() {
                        var id = $(this).prop("id");
                        var selectorId = id.replace("CountryCode", "DepartmentId");
                        select2.departments.fill(selectorId, $(this).val(), false);
                    });
            },
            fill: function(id) {
                $("#" + id).prop("disabled", true);
                $.ajax({
                    url: ("/paises/get").proto().parseURL()
                }).done(function(result) {
                    $("#" + id).select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result.items,
                        templateResult: formatCountry,
                        templateSelection: formatCountry
                    });
                    if ($("#" + id + "Default").val() !== "") {
                        $("#" + id).val($("#" + id + "Default").val()).trigger("change");
                    } else {
                        $("#" + id).val("PE").trigger("change");
                    }
                    $("#" + id).prop("disabled", false);
                });
            }
        },
        departments: {
            init: function(id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                } else {
                    $(".select2-departments").select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                }
            },
            initEvents: function() {
                $(".select2-departments").on("change",
                    function() {
                        var id = $(this).prop("id");
                        var selectorId = id.replace("Department", "Province");
                        //var allowClear = (id === "SecondaryEducationDepartmentId");
                        select2.provinces.fill(selectorId, $(this).val(), false);
                    });
            },
            clear: function(id) {
                $("#" + id).empty();
                this.init(id);
            },
            fill: function(id, countryCode, allowClear) {
                if (id) {
                    $("#" + id).prop("disabled", true);
                } else {
                    $(".select2-departments").prop("disabled", false);
                }
                if (countryCode != null) {
                    $.ajax({
                        url: ("/departamentos/get?countryCode=" + countryCode).proto().parseURL()
                    }).done(function (result) {
                        if (id) {
                            select2.departments.clear(id);
                            $("#" + id).select2({
                                data: result.items,
                                placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                                allowClear: allowClear
                            });
                            if (result.items.length) {
                                $("#" + id).prop("disabled", false);
                                if ($("#" + id + "Default").val() !== _app.constants.guid.empty &&
                                    $("#" + id + "Default").val() !== "") {
                                    $("#" + id).val($("#" + id + "Default").val());
                                } else if (allowClear) {
                                    $("#" + id).val(null);
                                }
                            }
                            $("#" + id).val($(`#${id}Default`).val()).trigger("change");
                        } else {
                            $(".select2-departments").select2({
                                data: result.items,
                                placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                                allowClear: true
                            });
                            if (result.items.length) {
                                $(".select2-departments").prop("disabled", false);
                            }
                            $(".select2-departments").trigger("change");
                        }
                    });
                }
            }
        },
        provinces: {
            init: function(id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                } else {
                    $(".select2-provinces").select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                }
            },
            initEvents: function() {
                $(".select2-provinces").on("change",
                    function() {
                        var id = $(this).prop("id");
                        var selectorId = id.replace("Province", "District");
                        var parentId = id.replace("District", "Department");
                        //var allowClear = (id === "SecondaryEducationProvinceId");
                        select2.districts.fill(selectorId, $(this).val(), $("#" + parentId).val(), false);
                    });
            },
            clear: function(id) {
                $("#" + id).empty();
                this.init(id);
            },
            fill: function(id, departmentId, allowClear) {
                $("#" + id).prop("disabled", true);
                $.ajax({
                    url: ("/departamentos/" + departmentId + "/provincias/get").proto().parseURL()
                }).done(function(result) {
                    select2.provinces.clear(id);
                    $("#" + id).select2({
                        data: result.items,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        allowClear: allowClear
                    });
                    if (result.items.length) {
                        $("#" + id).prop("disabled", false);
                        $("#" + id).val(null);
                    }
                    $("#" + id).val($(`#${id}Default`).val()).trigger("change");
                });
            }
        },
        districts: {
            init: function(id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                } else {
                    $(".select2-districts").select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                }
            },
            clear: function(id) {
                $("#" + id).empty();
                this.init(id);
            },
            fill: function(id, provinceId, departmentId, allowClear) {
                $("#" + id).prop("disabled", true);
                $.ajax({
                    url: ("/departamentos/" + departmentId + "/provincias/" + provinceId + "/distritos/get").proto()
                        .parseURL()
                }).done(function(result) {
                    select2.districts.clear(id);
                    $("#" + id).select2({
                        data: result.items,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        allowClear: allowClear
                    });
                    if (result.items.length) {
                        $("#" + id).prop("disabled", false);
                        $("#" + id).val(null);
                    }
                    $("#" + id).val($(`#${id}Default`).val()).trigger("change");
                });
            }
        },
        institutions: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/instituciones/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#InstitutionId").select2({
                        data: result
                    });
                    if ($("#InstitutionDefault").val() !== _app.constants.guid.empty) {
                        $("#InstitutionId").val($("#InstitutionDefault").val()).trigger("change");
                    }
                });
            }
        },
        institutionType: {
            init: function() {
                $("#InstitutionType").select2({
                    minimumResultsForSearch: -1,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            this.birthDate.init();
        },
        birthDate: {
            init: function () {
                $("#ExpeditionDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                })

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

    var switchInput = {
        init: function () {
            this.isApprovedBySunedu.init();
            this.isComplementary.init();
        },
        isApprovedBySunedu: {
            init: function () {
                $("#IsApprovedBySunedu").bootstrapSwitch({
                    onText: _app.sharedLocalizer.general.yes,
                    offText: _app.sharedLocalizer.general.no,
                    onColor: "success",
                    offColor: "danger"
                });
                if ($('#IsApprovedBySunedu').is(':checked')) {
                    $("#SuneduFileContainer").css("display", "flex");
                }
                this.events();
            },
            events: function () {
                $('#IsApprovedBySunedu').on('switchChange.bootstrapSwitch', function (e) {
                    if ($(this).is(':checked')) {
                        $("#SuneduFileContainer").css("display", "flex");
                    } else {
                        $("#SuneduFileContainer").css("display", "none");
                    }
                });
            }
        },
        isComplementary: {
            init: function () {
                $("#IsComplementary").bootstrapSwitch({
                    onText: _app.sharedLocalizer.general.yes,
                    offText: _app.sharedLocalizer.general.no,
                    onColor: "success",
                    offColor: "danger"
                });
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
                location.href = `/educacion/usuarios/${result.userId}/doctorados/${result.studyId}/detalle`.proto().parseURL();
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

    return {
        init: function () {
            $(".btn-back").on("click", function () {
                var userid = $(this).data("userid");
                window.location.href = `/educacion/usuarios/${userid}`
            });
            modal.init();
            datepicker.init();
            validate.init();
            select2.init();
            switchInput.init();
        }
    };
}();

$(function () {
    study.init();
});
