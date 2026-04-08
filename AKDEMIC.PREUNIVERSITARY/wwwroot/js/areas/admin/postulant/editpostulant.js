var EditPostulant = function () {
    var init = function () {
        select2.init();
        radio.init();
        datepicker.init();
        checkbox.init();
        fileInput.init();

        $(".m-form__group-sub label").addClass("text-primary");
        $("#inscription-form").validate({
            submitHandler: function (form, e) {
                var data = $(form).serialize();
                var formData = new FormData($(form)[0]);

                $(form).find("input").prop("disabled", true);
                $(form).find("select").prop("disabled", true);
                $(form).find("#btnSave").addLoader();
                $.ajax({
                    url: $(form).attr("action"),
                    method: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $(form).find("#btnSave").removeLoader();
                        $(form).find("input").prop("disabled", false);
                        $(form).find("select").prop("disabled", false);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        });
    }

    var select2 = {
        init: function () {
            this.schools.init();

            this.country.init();
            this.country.initEvents();
            this.departments.init();
            this.departments.initEvents();

            this.provinces.init();
            this.provinces.initEvents();

            this.districts.init();

            this.country.fill();

            this.departments.fill("DepartmentId", null, false);
            this.departments.fill("SecondaryEducationDepartmentId", null, false);

            this.admissionType.init();
            this.maritalStatus.init();
            this.nationality.init();
            this.campus.init();
            this.campus.initEvents();
            this.careers.init();
            this.channels.init();
        },
        departments: {
            init: function (id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: "Departamento"
                    });
                }
                else {
                    $(".select2-departments").select2({
                        placeholder: "Departamento"
                    });
                }
            },
            initEvents: function () {
                $(".select2-departments").on("change", function () {
                    var id = $(this).prop("id");
                    var selectorId = id.replace("Department", "Province");
                    //var allowClear = (id === "SecondaryEducationDepartmentId");
                    var allowClear = false;

                    if (id === "SecondaryEducationDepartmentId") {
                        $("#SecondaryEducationSchoolId").val(null).trigger("change");

                        $("#SecondaryEducationSchoolId").select2({
                            placeholder: "Seleccione un colegio",
                            disabled: true
                        });
                    }

                    select2.provinces.fill(selectorId, $(this).val(), allowClear);
                });
            },
            clear: function (id) {
                $("#" + id).empty();
                this.init(id);
            },
            fill: function (id, countryCode, allowClear) {
                if (id) {
                    $("#" + id).prop("disabled", true);
                }
                else {
                    $(".select2-departments").prop("disabled", false);
                }
                var code = countryCode || "";
                $.ajax({
                    url: ("/departamentos/get?countryId=" + code).proto().parseURL()
                }).done(function (result) {
                    if (id) {
                        select2.departments.clear(id);
                        $("#" + id).select2({
                            data: result.items,
                            placeholder: "Departamento",
                            allowClear: allowClear
                        });
                        if (result.items.length) {
                            $("#" + id).prop("disabled", false);
                            if ($("#" + id + "Default").val() !== _app.constants.guid.empty && $("#" + id + "Default").val() !== "") {
                                $("#" + id).val($("#" + id + "Default").val());
                                $("#" + id + "Default").val(_app.constants.guid.empty).trigger("change");
                            }
                            else if (allowClear) {
                                $("#" + id).val(null);
                            }
                        }
                        $("#" + id).trigger("change");
                    }
                    else {
                        $(".select2-departments").select2({
                            data: result.items,
                            placeholder: "Departamento",
                            allowClear: true
                        });
                        if (result.items.length) {
                            $(".select2-departments").prop("disabled", false);
                        }
                        $(".select2-departments").trigger("change");
                    }
                });
            }
        },
        provinces: {
            init: function (id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: "Provincia"
                    });
                } else {
                    $(".select2-provinces").select2({
                        placeholder: "Provincia"
                    });
                }
            },
            initEvents: function () {
                $(".select2-provinces").on("change", function () {
                    var id = $(this).prop("id");
                    var selectorId = id.replace("Province", "District");
                    var parentId = id.replace("District", "Department");
                    //var allowClear = (id === "SecondaryEducationProvinceId");
                    var allowClear = false;

                    if (id === "SecondaryEducationProvinceId") {
                        $("#SecondaryEducationSchoolId").val(null).trigger("change");

                        if ($("#SecondaryEducationProvinceId").val() != null)
                            select2.schools.load();
                    }
                    else
                        select2.districts.fill(selectorId, $(this).val(), $("#" + parentId).val(), allowClear);
                });
            },
            clear: function (id) {
                $("#" + id).empty();
                this.init(id);
            },
            fill: function (id, departmentId, allowClear) {
                $("#" + id).prop("disabled", true);
                $.ajax({
                    url: ("/departamentos/" + departmentId + "/provincias/get").proto().parseURL()
                }).done(function (result) {
                    select2.provinces.clear(id);
                    $("#" + id).select2({
                        data: result.items,
                        placeholder: "Provincia",
                        allowClear: allowClear
                    });
                    if (result.items.length) {
                        $("#" + id).prop("disabled", false);
                        if ($("#" + id + "Default").val() !== _app.constants.guid.empty && $("#" + id + "Default").val() !== "") {
                            $("#" + id).val($("#" + id + "Default").val());
                            $("#" + id + "Default").val(_app.constants.guid.empty).trigger("change");
                        }
                        else if (allowClear) {
                            $("#" + id).val(null);
                        }
                    }
                    $("#" + id).trigger("change");
                });
            }
        },
        districts: {
            init: function (id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: "Distrito"
                    });
                }
                else {
                    $(".select2-districts").select2({
                        placeholder: "Distrito"
                    });
                }
            },
            clear: function (id) {
                $("#" + id).empty();
                this.init(id);
            },
            fill: function (id, provinceId, departmentId, allowClear) {
                $("#" + id).prop("disabled", true);
                $.ajax({
                    url: `/departamentos/${departmentId}/provincias/${provinceId}/distritos/get`.proto().parseURL()
                }).done(function (result) {
                    select2.districts.clear(id);
                    $("#" + id).select2({
                        data: result.items,
                        placeholder: "Distrito",
                        allowClear: allowClear
                    });
                    if (result.items.length) {
                        $("#" + id).prop("disabled", false);
                        if ($("#" + id + "Default").val() !== _app.constants.guid.empty && $("#" + id + "Default").val() !== "") {
                            $("#" + id).val($("#" + id + "Default").val());
                            $("#" + id + "Default").val(_app.constants.guid.empty).trigger("change");
                        }
                        else if (allowClear) {
                            $("#" + id).val(null);
                        }
                    }
                    $("#" + id).trigger("change");
                });
            }
        },
        campus: {
            init: function () {
                $(".select2-campus").prop("disabled", true);
                $.ajax({
                    url: "/sedes/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-campus").select2({
                        data: result.items
                    });
                    if (result.items.length) {
                        $(".select2-campus").prop("disabled", false);
                        if ($("#CampusIdDefault").val() !== _app.constants.guid.empty && $("#CampusIdDefault").val() !== "") {
                            $(".select2-campus").val($("#CampusIdDefault").val());
                            $("#CampusIdDefault").val(_app.constants.guid.empty).trigger("change");
                        }
                    }
                    $(".select2-campus").trigger("change");
                });
            },
            initEvents: function () {
                $(".select2-campus").on("change", function () {
                    select2.careers.fill($(this).val());
                });
            }
        },
        careers: {
            init: function () {
                $(".select2-careers").select2({
                    placeholder: "Carrera"
                });
                $(".select2-careers").prop("disabled", true);
                $(".select2-careers").empty();
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items,
                        placeholder: "Carrera"
                    });
                    if (result.items.length) {
                        $(".select2-careers").prop("disabled", false);
                        if ($("#CareerIdDefault").val() !== _app.constants.guid.empty && $("#CareerIdDefault").val() !== "") {
                            $(".select2-careers").val($("#CareerIdDefault").val());
                            $("#CareerIdDefault").val(_app.constants.guid.empty).trigger("change");
                        }
                    }
                    $(".select2-careers").trigger("change");
                });
            },
            fill: function (campusId) {
                $(".select2-careers").prop("disabled", true);
                $(".select2-careers").empty();
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items,
                        placeholder: "Carrera"
                    });
                    if (result.items.length) {
                        $(".select2-careers").prop("disabled", false);
                        if ($("#CareerIdDefault").val() !== _app.constants.guid.empty && $("#CareerIdDefault").val() !== "") {
                            $(".select2-careers").val($("#CareerIdDefault").val());
                            $("#CareerIdDefault").val(_app.constants.guid.empty).trigger("change");
                        }
                    }
                    $(".select2-careers").trigger("change");
                });
            }
        },
        maritalStatus: {
            init: function () {
                $(".select2-maritalstatus").select2();
            }
        },
        nationality: {
            init: function () {
                $(".select2-nationality").select2();
            }
        },
        admissionType: {
            init: function () {
                $(".select2-admissiontype").prop("disabled", true);
                $.ajax({
                    url: ("/tiposadmision/get").proto().parseURL()
                }).done(function (result) {
                    $(".select2-admissiontype").select2({
                        data: result.items
                    });
                    if (result.items.length) {
                        if ($("#PostulationTypeIdDefault").val() !== "") {
                            $(".select2-admissiontype").val($("#PostulationTypeIdDefault").val()).trigger("change");
                        }
                        $(".select2-admissiontype").prop("disabled", false);
                    }
                });
            }
        },
        country: {
            init: function () {
                $(".select2-country").select2({
                    placeholder: "Seleccione un País"
                });
            },
            initEvents: function () {
                $("#BirthCountryCode").on("change", function () {
                    var id = $(this).prop("id");
                    var selectorId = id.replace("CountryCode", "DepartmentId");
                    select2.departments.fill(selectorId, $(this).val(), false);
                });

                $("#Phone1").keypress(function (event) {
                    if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                        event.preventDefault();
                    }
                }).on('paste', function (event) {
                    event.preventDefault();
                });

                $("#Phone2").keypress(function (event) {
                    if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                        event.preventDefault();
                    }
                }).on('paste', function (event) {
                    event.preventDefault();
                });
                $("#DNI").keypress(function (event) {
                    if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                        event.preventDefault();
                    }
                }).on('paste', function (event) {
                    event.preventDefault();
                });
            },
            fill: function () {
                $(".select2-country").prop("disabled", true);
                $.ajax({
                    url: "/paises/get".proto().parseURL()
                }).done(function (result) {

                    $(".select2-country").select2({
                        data: result.items,
                        templateResult: formatCountry,
                        templateSelection: formatCountry
                    });
                    if ($("#BirthCountryIdDefault").val() !== "") {
                        $(".select2-country").val($("#BirthCountryIdDefault").val()).trigger("change");
                    }
                    else {
                        $(".select2-country").val("PE").trigger("change");
                    }
                    $(".select2-country").prop("disabled", false);
                });
            }
        },

        schools: {
            init: function () {
                $("#SecondaryEducationSchoolId").select2({
                    placeholder: "Seleccione un Colegio",
                    disabled: true
                });

                $('input[type=radio][name=SecondaryEducationType]').change(function () {
                    $("#SecondaryEducationSchoolId").val(null).trigger("change");

                    if (this.value == 5) {
                        $("#foreign-school-information").removeClass("m--hide");
                        $("#local-school-information").addClass("m--hide");

                        $("#SecondaryEducationName").rules("add", "required");
                        $("#SecondaryEducationSchoolId").rules("remove", "required");
                    }
                    else {
                        $("#foreign-school-information").addClass("m--hide");
                        $("#local-school-information").removeClass("m--hide");

                        $("#SecondaryEducationName").rules("remove", "required");
                        $("#SecondaryEducationSchoolId").rules("add", "required");
                    }
                });
            },
            load: function () {
                $("#SecondaryEducationSchoolId").select2({
                    disabled: false,
                    width: "100%",
                    allowClear: false,
                    placeholder: "Seleccione un Colegio",
                    ajax: {
                        url: "/colegios/v2/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                type: $('input[name="SecondaryEducationType"]:checked').val(),
                                departmentId: $("#SecondaryEducationDepartmentId").val(),
                                provinceId: $("#SecondaryEducationProvinceId").val(),
                                page: params.page,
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

                if ($("#SecondaryEducationSchoolIdDefault").val() !== _app.constants.guid.empty && $("#SecondaryEducationSchoolIdDefault").val() !== "") {
                    var $option = $('<option selected></option>').val($("#SecondaryEducationSchoolIdDefault").val()).text($("#SecondaryEducationName").val());
                    $("#SecondaryEducationSchoolId").append($option).trigger('change');

                    //$("#SecondaryEducationSchoolId").val($("#SecondaryEducationSchoolIdDefault").val());
                    $("#SecondaryEducationSchoolIdDefault").val(_app.constants.guid.empty).trigger("change");
                }
            }
        },
        channels: {
            init: function () {

                $.ajax({
                    url: "/canales/get".proto().parseURL()
                }).done(function (result) {

                    $(".select2-channel").select2({
                        placeholder: "Seleccione un Canal",
                        data: result.items
                    });

                    if (result.items.length) {
                        $(".select2-channel").prop("disabled", false);
                    }

                    if ($("#ChannelIdDefault").val() != null && $("#ChannelIdDefault").val() != '') {
                        $(".select2-channel").val($("#ChannelIdDefault").val()).trigger("change");
                    }
                });

            }
        },
    };

    //function formatCountry(state) {
    //    if (!state.id) {
    //        return state.text;
    //    }
    //    var baseUrl = "http://www.geonames.org/flags/s";
    //    var $state = $(
    //        "<span><img src='" + baseUrl + "/" + state.element.value.toLowerCase() + ".png' class='img-flag' /> " + state.text + "</span>"
    //    );
    //    return $state;
    //}

    function formatCountry(state) {
        if (!state.flag) {
            return state.text;
        }
        var baseUrl = "http://www.geonames.org/flags/s";
        var $state = $(
            "<span><img src='" + baseUrl + "/" + state.flag.toLowerCase() + ".png' class='img-flag' /> " + state.text + "</span>"
        );
        return $state;
    }

    var radio = {
        init: function () {
            //$("input[name=Sex][value=" + _app.constants.sex.male.value + "]").prop("checked", true);
            this.representative.init();
            this.finishedSecondaryEducation.init();
            this.secondaryEducationType.init();
            this.broadcastMedium.init();
        },
        representative: {
            init: function () {
                $("input[name=Representative]").on("change",
                    function () {
                        if ($(this).val() == _app.constants.representativeType.none.value) {
                            $("#RepresentativeName").prop("disabled", true);
                            $("#RepresentativeRelation").prop("disabled", true);
                            $("#RepresentativeOccupation").prop("disabled", true);
                            $("#RepresentativeBusiness").prop("disabled", true);
                            $("#RepresentativePhone").prop("disabled", true);
                            $("#RepresentativeEmail").prop("disabled", true);
                            $("#RepresentativeDocument").prop("disabled", true);
                            $("#RepresentativeCellphone").prop("disabled", true);
                            $("#RepresentativeAddress").prop("disabled", true);

                            $("#RepresentativeName").val(null);
                            $("#RepresentativeRelation").val(null);
                            $("#RepresentativeOccupation").val(null);
                            $("#RepresentativeBusiness").val(null);
                            $("#RepresentativePhone").val(null);
                            $("#RepresentativeEmail").val(null);
                            $("#RepresentativeDocument").val(null);
                            $("#RepresentativeCellphone").val(null);
                            $("#RepresentativeAddress").val(null);
                        } else {
                            $("#RepresentativeName").prop("disabled", false);
                            $("#RepresentativeRelation").prop("disabled", false);
                            $("#RepresentativeOccupation").prop("disabled", false);
                            $("#RepresentativeBusiness").prop("disabled", false);
                            $("#RepresentativePhone").prop("disabled", false);
                            $("#RepresentativeEmail").prop("disabled", false);
                            $("#RepresentativeDocument").prop("disabled", false);
                            $("#RepresentativeCellphone").prop("disabled", false);
                            $("#RepresentativeAddress").prop("disabled", false);
                        }
                        if ($(this).val() == _app.constants.representativeType.father.value) {
                            $("#RepresentativeRelation").val(_app.constants.representativeType.father.text);
                            $("#RepresentativeRelation").prop("disabled", true);
                        } else if ($(this).val() == _app.constants.representativeType.mother.value) {
                            $("#RepresentativeRelation").val(_app.constants.representativeType.mother.text);
                            $("#RepresentativeRelation").prop("disabled", true);
                        } else if ($(this).val() == _app.constants.representativeType.other.value) {
                            $("#RepresentativeRelation").val(null);
                            $("#RepresentativeRelation").prop("disabled", false);
                        }
                    });
            }
        },
        finishedSecondaryEducation: {
            init: function () {
                $("input[name=SecondaryEducationFinished]").on("change",
                    function () {
                        if ($(this).val() == _app.constants.finishedSecondaryEducation.anotherCase.value) {
                            $("#SecondaryEducationFinishedOther").prop("disabled", false);
                        } else {
                            $("#SecondaryEducationFinishedOther").prop("disabled", true);
                            $("#SecondaryEducationFinishedOther").val(null);
                        }
                        if ($(this).val() == _app.constants.finishedSecondaryEducation.notYet.value) {
                            $("#SecondaryEducationEnds").val("Actualidad");
                            $("#SecondaryEducationEnds").prop("disabled", true);
                        } else {
                            $("#SecondaryEducationEnds").val(null);
                            $("#SecondaryEducationEnds").prop("disabled", false);
                        }
                    });
            }
        },
        secondaryEducationType: {
            init: function () {
                $("input[name=SecondaryEducationType]").on("change",
                    function () {
                        if ($(this).val() == _app.constants.secondaryEducationType.other.value) {
                            $("#SecondaryEducationTypeOther").prop("disabled", false);
                        } else {
                            $("#SecondaryEducationTypeOther").prop("disabled", true);
                            $("#SecondaryEducationTypeOther").val(null);
                        }
                    });
            }
        },
        broadcastMedium: {
            init: function () {
                $("input[name=BroadcastMedium]").on("change",
                    function () {
                        if ($(this).val() == _app.constants.broadcastMedium.other.value) {
                            $("#BroadcastMediumOther").prop("disabled", false);
                        } else {
                            $("#BroadcastMediumOther").prop("disabled", true);
                            $("#BroadcastMediumOther").val(null);
                        }
                    });
            }
        }
    };


    var datepicker = {
        init: function () {
            this.birthdate.init();
            this.secondaryEducationRange.init();
            this.superiorEducation1.init();
            this.superiorEducation2.init();

            $("#PaymentDate").datepicker({
                format: _app.constants.formats.datepicker
            });
        },
        birthdate: {
            init: function () {
                $(".datepicker-birthdate").datepicker({
                    format: _app.constants.formats.datepicker
                });
                $(".datepicker-birthdate").change(function () {
                    var date = moment($(this).val(), _app.constants.formats.momentJsDate);
                    var currentDate = moment();
                    $("#Age").val(currentDate.diff(date, "year"));
                });

                $(".datepicker-birthdate").datepicker("setEndDate", moment().format(_app.constants.formats.datepickerJsMoment));
            }
        },
        secondaryEducationRange: {
            init: function () {
                $("#SecondaryEducationStarts").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years",
                    endDate: '+0d'
                }).on("changeDate", function () {
                    $("#SecondaryEducationEnds").datepicker("setStartDate", e.date);
                });
                $("#SecondaryEducationEnds").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years",
                    endDate: '+0d'
                }).on("changeDate", function () {
                    $("#SecondaryEducationStarts").datepicker("setEndDate", e.date);
                });
            }
        },
        superiorEducation1: {
            init: function () {
                $("#SuperiorEducationStarts1").datepicker({
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function () {
                    $("#SuperiorEducationEnds1").datepicker("setStartDate", e.date);
                });
                $("#SuperiorEducationEnds1").datepicker({
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function () {
                    $("#SuperiorEducationStarts1").datepicker("setEndDate", e.date);
                });
            }
        },
        superiorEducation2: {
            init: function () {
                $("#SuperiorEducationStarts2").datepicker({
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function () {
                    $("#SuperiorEducationEnds2").datepicker("setStartDate", e.date);
                });;
                $("#SuperiorEducationEnds2").datepicker({
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function () {
                    $("#SuperiorEducationStarts2").datepicker("setEndDate", e.date);
                });
            }
        }
    }

    var checkbox = {
        init: function () {
            this.occupation.init();
            this.finishedEducation1.init();
            this.finishedEducation2.init();
            this.hasTwoSuperiorEducations.init();
            this.hasOtherSuperiorEducation.init();
        },
        occupation: {
            init: function () {
                $("#WorkingCurrently").change(function () {
                    if ($(this).is(":checked")) {
                        $("#Occupation").prop("disabled", false);
                        $("#EmploymentStatus").prop("disabled", false);
                        $("#Business").prop("disabled", false);
                    }
                    else {
                        $("#Occupation").prop("disabled", true);
                        $("#EmploymentStatus").prop("disabled", true);
                        $("#Business").prop("disabled", true);
                        $("#Occupation").val(null);
                        $("#EmploymentStatus").val(null);
                        $("#Business").val(null);
                    }
                });
            }
        },
        hasOtherSuperiorEducation: {
            init: function () {
                $("#HasOtherSuperiorEducation").change(function () {
                    if ($(this).is(":checked")) {
                        $("#SuperiorEducationInstitution1").prop("disabled", false);
                        $("#SuperiorEducationCareer1").prop("disabled", false);
                        $("#SuperiorEducationFinished1").prop("disabled", false);
                        $("#SuperiorEducationObtainedDegree1").prop("disabled", false);
                        $("#SuperiorEducationStarts1").prop("disabled", false);
                        $("#SuperiorEducationEnds1").prop("disabled", false);
                        $("#HasTwoSuperiorEducations").prop("disabled", false);
                    }
                    else {

                        $("#HasTwoSuperiorEducations").prop("checked", false).trigger("change");

                        $("#SuperiorEducationInstitution1").prop("disabled", true);
                        $("#SuperiorEducationCareer1").prop("disabled", true);
                        $("#SuperiorEducationFinished1").prop("checked", true).trigger("change");
                        $("#SuperiorEducationFinished1").prop("disabled", true);
                        $("#SuperiorEducationObtainedDegree1").prop("disabled", true);
                        $("#SuperiorEducationStarts1").prop("disabled", true);
                        $("#SuperiorEducationEnds1").prop("disabled", true);
                        $("#HasTwoSuperiorEducations").prop("disabled", true);

                        $("#SuperiorEducationInstitution1").val(null);
                        $("#SuperiorEducationCareer1").val(null);
                        $("#SuperiorEducationObtainedDegree1").val(null);
                        $("#SuperiorEducationStarts1").val(null);
                        $("#SuperiorEducationEnds1").val(null);
                    }
                });
            }
        },
        hasTwoSuperiorEducations: {
            init: function () {
                $("#HasTwoSuperiorEducations").change(function () {
                    if ($(this).is(":checked")) {
                        $("#SuperiorEducationInstitution2").prop("disabled", false);
                        $("#SuperiorEducationCareer2").prop("disabled", false);
                        $("#SuperiorEducationFinished2").prop("disabled", false);
                        $("#SuperiorEducationObtainedDegree2").prop("disabled", false);
                        $("#SuperiorEducationStarts2").prop("disabled", false);
                        $("#SuperiorEducationEnds2").prop("disabled", false);
                    }
                    else {
                        $("#SuperiorEducationInstitution2").prop("disabled", true);
                        $("#SuperiorEducationCareer2").prop("disabled", true);
                        $("#SuperiorEducationFinished2").prop("disabled", true);
                        $("#SuperiorEducationFinished2").prop("checked", true).trigger("change");
                        $("#SuperiorEducationFinished2").prop("disabled", true);
                        $("#SuperiorEducationObtainedDegree2").prop("disabled", true);
                        $("#SuperiorEducationStarts2").prop("disabled", true);
                        $("#SuperiorEducationEnds2").prop("disabled", true);
                        $("#SuperiorEducationInstitution2").val(null);
                        $("#SuperiorEducationCareer2").val(null);
                        $("#SuperiorEducationObtainedDegree2").val(null);
                        $("#SuperiorEducationStarts2").val(null);
                        $("#SuperiorEducationEnds2").val(null);
                    }
                });
            }
        },
        finishedEducation1: {
            init: function () {
                $("#SuperiorEducationFinished1").change(function () {
                    if ($(this).is(":checked")) {
                        $("#SuperiorEducationEnds1").val(null);
                        $("#SuperiorEducationEnds1").prop("disabled", false);
                    }
                    else {
                        $("#SuperiorEducationEnds1").val("Actualidad");
                        $("#SuperiorEducationEnds1").prop("disabled", true);
                        $("#SuperiorEducationStarts1").datepicker("setEndDate", null);
                    }
                });
            }
        },
        finishedEducation2: {
            init: function () {
                $("#SuperiorEducationFinished2").change(function () {
                    if ($(this).is(":checked")) {
                        $("#SuperiorEducationEnds2").val(null);
                        $("#SuperiorEducationEnds2").prop("disabled", false);
                    }
                    else {
                        $("#SuperiorEducationEnds2").val("Actualidad");
                        $("#SuperiorEducationEnds2").prop("disabled", true);
                        $("#SuperiorEducationStarts2").datepicker("setEndDate", null);
                    }
                });
            }
        }
    }

    var fileInput = {
        init: function () {
            this.picture.init();
        },
        picture: {
            init: function () {
                $("#Picture").on("change",
                    function (e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;
                        // FileReader support
                        if (FileReader && files && files.length) {
                            var fr = new FileReader();
                            fr.onload = function () {
                                $("#current-picture").attr("src", fr.result);
                            }
                            fr.readAsDataURL(files[0]);
                        }
                        // Not supported
                        else {
                            console.log("Lector de archivo no soportado.");
                        }
                    });
            }
        }
    }

    return {
        init: function () {
            init();
        }
    }
}();

$(function () {
    EditPostulant.init();
});