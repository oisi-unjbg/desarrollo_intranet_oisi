var userForm = function () {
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

    var beforeStartDate = "";
    var beforeEndDate = "";

    var LaborInformationId = $("#laborInformationViewId").val();
    var select2 = {
        init: function () {
            this.discapacityCarnetType.init();
            this.dependencies.init();
            this.civilStatus.init();
            this.retirementSystem.init();
            this.privateManagementPensionFund.init();
            this.building.init();

            this.laborRegime.init();
            this.capPosition.init();
            this.positionClassification.init();
            this.laborCondition.init();
            this.laborCategory.init();
            this.managementPosition.init();
            this.academicDepartment.init();
            this.campus.init();

            this.teacherDedication.init();

            this.laborInformation.init();

            this.country.init();
            this.country.initEvents();

            this.departments.init();
            this.departments.initEvents();

            this.provinces.init();
            this.provinces.initEvents();

            this.districts.init();

            this.country.fill("BirthCountryCode");
            this.country.fill("ResidenceCountryCode");

            this.departments.fill("BirthDepartmentId", null, false);
            this.departments.fill("ResidenceDepartmentId", null, false);

            this.provinces.fill("BirthProvinceId", null, false);
            this.provinces.fill("ResidenceProvinceId", null, false);

            this.districts.fill("BirthDistrictId", null, false);
            this.districts.fill("ResidenceDistrictId", null, false);
        },
        country: {
            init: function () {
                $(".select2-country").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
            },
            initEvents: function () {
                //$("#selectId")
                $(".select2-country").on("change", function () {
                    var id = $(this).prop("id");
                    var selectorId = id.replace("CountryCode", "DepartmentId");
                    select2.departments.fill(selectorId, $(this).val(), false);
                });
            },
            fill: function (id) {
                $("#" + id).prop("disabled", true);
                $.ajax({
                    url: ("/paises/get").proto().parseURL()
                }).done(function (result) {
                    $("#" + id).select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result.items,
                        templateResult: formatCountry,
                        templateSelection: formatCountry
                    });
                    if ($("#" + id + "Default").val() !== "") {
                        $("#" + id).val($("#" + id + "Default").val()).trigger("change");
                    }
                    else {
                        $("#" + id).val("PE").trigger("change");
                    }
                    $("#" + id).prop("disabled", true);
                });
            }
        },
        departments: {
            init: function (id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                }
                else {
                    $(".select2-departments").select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                }
            },
            initEvents: function () {
                $(".select2-departments").on("change", function () {
                    var id = $(this).prop("id");
                    var selectorId = id.replace("Department", "Province");
                    //var allowClear = (id === "SecondaryEducationDepartmentId");
                    select2.provinces.fill(selectorId, $(this).val(), false);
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
                    $(".select2-departments").prop("disabled", true);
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
                                $("#" + id).prop("disabled", true);
                                $("#" + id).val(null);
                            }
                            $("#" + id).val($(`#${id}Default`).val()).trigger("change");
                        }
                        else {
                            $(".select2-departments").select2({
                                data: result.items,
                                placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                                allowClear: true
                            });
                            if (result.items.length) {
                                $(".select2-departments").prop("disabled", true);
                            }
                            $(".select2-departments").trigger("change");
                        }
                    });
                }
            }
        },
        provinces: {
            init: function (id) {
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
            initEvents: function () {
                $(".select2-provinces").on("change", function () {
                    var id = $(this).prop("id");
                    var selectorId = id.replace("Province", "District");
                    var parentId = id.replace("District", "Department");
                    //var allowClear = (id === "SecondaryEducationProvinceId");
                    select2.districts.fill(selectorId, $(this).val(), $("#" + parentId).val(), false);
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
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        allowClear: allowClear
                    });
                    if (result.items.length) {
                        $("#" + id).prop("disabled", true);
                        $("#" + id).val(null);
                    }
                    $("#" + id).val($(`#${id}Default`).val()).trigger("change");
                });
            }
        },
        districts: {
            init: function (id) {
                if (id) {
                    $("#" + id).select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
                    });
                }
                else {
                    $(".select2-districts").select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder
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
                    url: ("/departamentos/" + departmentId + "/provincias/" + provinceId + "/distritos/get").proto().parseURL()
                }).done(function (result) {
                    select2.districts.clear(id);
                    $("#" + id).select2({
                        data: result.items,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        allowClear: allowClear
                    });
                    if (result.items.length) {
                        $("#" + id).prop("disabled", true);
                        $("#" + id).val(null);
                    }
                    $("#" + id).val($(`#${id}Default`).val()).trigger("change");
                });
            }
        },
        laborInformation: {
            init: function () {
                $("#LaborType").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
                $("#Dedication").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
                $("#CivilStatus").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
                $("#DiscapacityCarnetType").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
                $("#BloodType").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
                $("#DrivingLicenseCategory").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
                $("#RetirementSystem").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
                $("#ResidenceType").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
            }
        },
        laborRegime: {
            init: function () {
                $("#LaborRegime").select2();

                $("#LaborRegime").prop("disabled", true);
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/regimen/get").proto().parseURL()
                }).done(function (result) {
                    $("#LaborRegime").select2({
                        data: result
                    });
                    if ($("#LaborRegimeDefault").val() !== "") {
                        $("#LaborRegime").val($("#LaborRegimeDefault").val()).trigger("change");
                    }
                    $("#LaborRegime").prop("disabled", true);
                });
            },
            events: function () {
                $("#LaborRegime").on("change", function () {
                    select2.laborCondition.load();
                    select2.laborCategory.load();
                });
            }
        },
        capPosition: {
            init: function () {
                $("#CapPosition").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                $("#CapPosition").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/cargos-cap/get").proto().parseURL()
                }).done(function (result) {
                    $("#CapPosition").select2({
                        allowClear: true,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result
                    });
                    if ($("#CapPositionDefault").val() !== "") {
                        $("#CapPosition").val($("#CapPositionDefault").val()).trigger("change");
                    }
                    $("#CapPosition").prop("disabled", true);
                });
            }
        },
        positionClassification: {
            init: function () {
                $("#PositionClassification").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                $("#PositionClassification").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/clasificacion-cargos/get").proto().parseURL()
                }).done(function (result) {
                    $("#PositionClassification").select2({
                        allowClear: true,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result
                    });
                    if ($("#PositionClassificationDefault").val() !== "") {
                        $("#PositionClassification").val($("#PositionClassificationDefault").val()).trigger("change");
                    }
                    $("#PositionClassification").prop("disabled", true);
                });
            }
        },
        laborCondition: {
            init: function () {
                $("#LaborCondition").select2();

                $("#LaborCondition").prop("disabled", true);
            },
            load: function () {
                $("#LaborCondition").empty();
                $('#LaborCondition').html("<option value='0' disabled selected>Seleccione una Condicion Laboral</option>");
                $.ajax({
                    url: ("/condiciones-laborales/get").proto().parseURL(),
                    type: "GET",
                    data: {
                        laborRegimenId: $("#LaborRegime").val()
                    }
                }).done(function (result) {
                    $("#LaborCondition").select2({
                        data: result
                    });
                    if ($("#LaborConditionDefault").val() !== "") {
                        $("#LaborCondition").val($("#LaborConditionDefault").val()).trigger("change");
                    }
                    $("#LaborCondition").prop("disabled", true);
                });
            }
        },
        laborCategory: {
            init: function () {
                $("#LaborCategory").select2();
                $("#LaborCategory").prop("disabled", true);
            },
            load: function () {
                $("#LaborCategory").empty();
                $('#LaborCategory').html("<option value='0' disabled selected>Seleccione una Categoria Laboral</option>");
                $.ajax({
                    url: ("/categorias-laborales/get").proto().parseURL(),
                    type: "GET",
                    data: {
                        laborRegimenId: $("#LaborRegime").val()
                    }
                }).done(function (result) {
                    $("#LaborCategory").select2({
                        data: result
                    });
                    if ($("#LaborCategoryDefault").val() !== "") {
                        $("#LaborCategory").val($("#LaborCategoryDefault").val()).trigger("change");
                    }
                    $("#LaborCategory").prop("disabled", true);
                });
            }
        },
        teacherDedication: {
            init: function () {
                $("#Dedication").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                $("#Dedication").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/dedicacion/get").proto().parseURL()
                }).done(function (result) {
                    $("#Dedication").select2({
                        allowClear: true,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result
                    });
                    if ($("#DedicationDefault").val() !== "") {
                        $("#Dedication").val($("#DedicationDefault").val()).trigger("change");
                    }
                    $("#Dedication").prop("disabled", true);
                });
            }
        },
        managementPosition: {
            init: function () {
                $("#ManagementPosition").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                $("#ManagementPosition").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/cargos-directivos/get").proto().parseURL()
                }).done(function (result) {
                    $("#ManagementPosition").select2({
                        allowClear: true,
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        data: result
                    });
                    if ($("#ManagementPositionDefault").val() !== "") {
                        $("#ManagementPosition").val($("#ManagementPositionDefault").val()).trigger("change");
                    }
                    $("#ManagementPosition").prop("disabled", true);
                });
            }
        },
        academicDepartment: {
            init: function () {
                $("#AcademicDepartment").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                $("#AcademicDepartment").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/departamento-academico/get").proto().parseURL()
                }).done(function (result) {
                    $("#AcademicDepartment").select2({
                        data: result
                    });
                    if ($("#AcademicDepartmentDefault").val() !== "") {
                        $("#AcademicDepartment").val($("#AcademicDepartmentDefault").val()).trigger("change");
                    }
                    $("#AcademicDepartment").prop("disabled", true);
                });
            }
        },
        campus: {
            init: function () {
                $("#Campus").select2();
                $("#Campus").prop("disabled", true);
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/campus/get").proto().parseURL()
                }).done(function (result) {
                    $("#Campus").select2({
                        data: result
                    });
                    if ($("#CampusDefault").val() !== "") {
                        $("#Campus").val($("#CampusDefault").val()).trigger("change");
                    }
                    $("#Campus").prop("disabled", true);
                });
            },
            events: function () {
                $("#Campus").on("change", function () {
                    select2.building.load();
                });
            }
        },
        building: {
            init: function () {
                $("#Building").select2();
                $("#Building").prop("disabled", true);
            },
            load: function () {
                $("#Building").empty();
                $('#Building').html("<option value='0' disabled selected>Seleccione un Pabellon</option>");
                $.ajax({
                    url: ("/pabellon/get").proto().parseURL(),
                    type: "GET",
                    data: {
                        campusId: $("#Campus").val()
                    }
                }).done(function (result) {
                    $("#Building").select2({
                        data: result
                    });
                    if ($("#BuildingDefault").val() !== "") {
                        $("#Building").val($("#BuildingDefault").val()).trigger("change");
                    }
                    $("#Building").prop("disabled", true);
                });
            }
        },
        civilStatus: {
            init: function () {
                this.events();
                if ($("#CivilStatus").val() == 1 || $("#CivilStatus").val() == 3) {
                    $("#MarriageContainer").css("display", "block");
                }
            },
            events: function () {
                $("#CivilStatus").on('change', function () {
                    var value = $(this).val();
                    //Casado o Conviviente
                    if (value == 1 || value == 3) {
                        $("#MarriageContainer").css("display", "block");
                    } else {
                        $("#MarriageContainer").css("display", "none");
                    }
                });
            }
        },
        discapacityCarnetType: {
            init: function () {
                if ($('#HasDiscapacity').is(':checked')) {
                    $("#DiscapacityCarnetTypeContainer").css("display", "block");
                }
                this.events();
            },
            events: function () {
                $('#HasDiscapacity').change(function () {
                    if ($(this).is(':checked')) {
                        $("#DiscapacityCarnetTypeContainer").css("display", "block");
                    } else {
                        $("#DiscapacityCarnetTypeContainer").css("display", "none");
                    }
                });
            }
        },
        retirementSystem: {
            init: function () {
                if ($("#RetirementSystem").val() == 1) {
                    $("#AfpContainer").css("display", "block");
                }
                this.events();
            },
            events: function () {
                $("#RetirementSystem").on('change', function () {
                    var value = $(this).val();
                    //AFP
                    if (value == 1) {
                        $("#AfpContainer").css("display", "block");
                    } else {
                        $("#AfpContainer").css("display", "none");
                    }
                });
            }
        },
        privateManagementPensionFund: {
            init: function () {
                $("#PrivateManagementPensionFundId").select2();
                this.load();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/sistema-privado-de-pensiones/get").proto().parseURL()
                }).done(function (result) {
                    $("#PrivateManagementPensionFundId").select2({
                        data: result
                    });
                    if ($("#afpSelected").val() != null) {
                        $("#PrivateManagementPensionFundId").val($("#afpSelected").val()).trigger("change");
                    }
                });
            }
        },
        dependencies: {
            init: function () {
                select2.dependencies.loadData();
            },
            loadAjax: function () {
                $.ajax({
                    url: ("/dependencias/get").proto().parseURL()
                }).done(function (result) {
                    $(".select2-dependencies").select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        minimumInputLength: 0,
                        data: result
                    });
                });
            },
            loadData: function () {
                $(".select2-dependencies").select2({
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });

                var id = $("#Id").val();
                //showPageLoaderForLoading();
                $.ajax({
                    url: (`/user/usuarios/${id}/dependencias/get`).proto().parseURL()
                }).always(function () {
                    //hidePageLoader();
                }).done(function (result) {
                    result.forEach(function (item) {
                        var opt = new Option(item.text, item.id, true, true);
                        $(".select2-dependencies").append(opt).trigger("change");
                    });
                    select2.dependencies.loadAjax();
                });
            }
        }
    }

    var datepicker = {
        init: function () {
            this.birthDate.init();
            this.allDates.init();
            this.afpDates.init();
        },
        allDates: {
            init: function () {
                $(".alldate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });
            }
        },
        birthDate: {
            init: function () {
                $("#EntryDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $("#BirthDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $("#EntryDate, #BirthDate").datepicker("setEndDate", moment().toDate());
            }
        },
        afpDates: {
            init: function () {
                //onload
                if ($("#AfpJoiningDate").datepicker('getDate') != null) {
                    $("#AfpLeavingDate").datepicker("setStartDate", $("#AfpJoiningDate").datepicker('getDate'));
                }

                if ($("#AfpLeavingDate").datepicker('getDate') != null) {
                    $("#AfpJoiningDate").datepicker("setEndDate", $("#AfpLeavingDate").datepicker('getDate'));
                }

                $("#AfpJoiningDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $("#AfpJoiningDate").datepicker("setEndDate", moment().toDate());

                $("#AfpJoiningDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#AfpLeavingDate").datepicker("setStartDate", moment(e.date).toDate());
                    beforeStartDate = $("#AfpJoiningDate").val();
                });

                $("#AfpLeavingDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#AfpJoiningDate").datepicker("setEndDate", e.date);
                    beforeEndDate = $("#AfpLeavingDate").val();
                });

                $("#AfpJoiningDate").datepicker().on("hide", function () {
                    var actualDate = $("#AfpJoiningDate").val();

                    var testStart = $("#AfpJoiningDate").datepicker('getDate');

                    if (testStart == null) {
                        $("#AfpLeavingDate").datepicker("setStartDate", -Infinity);
                    }

                    if (actualDate != beforeStartDate) {
                        beforeStartDate = actualDate;
                    }

                });

                $("#AfpLeavingDate").datepicker().on("hide", function (e) {
                    var actualDate = $("#AfpLeavingDate").val();
                    var testEnd = $("#AfpLeavingDate").datepicker('getDate');

                    if (testEnd == null) {
                        $("#AfpJoiningDate").datepicker("setEndDate", Infinity);
                    }

                    if (actualDate != beforeEndDate) {
                        beforeEndDate = actualDate;
                    }
                });
            }
        }
    };

    var form = {
        submit: function (formElement) {
            var formData = new FormData($(formElement).get(0));

            var Children = [];
            var kidsTotal = document.getElementsByClassName("kidstotal");
            var kidName = document.getElementsByClassName("childName");
            var kidPaternalName = document.getElementsByClassName("childPaternalName");
            var kidMaternalName = document.getElementsByClassName("childMaternalName");
            var kidAge = document.getElementsByClassName("childAge");
            var kidSex = document.getElementsByClassName("childSex");
            var kidBirthDate = document.getElementsByClassName("childBirthDate");
            var kidHasDiscapacity = document.getElementsByClassName("ChildHasDiscapacity");
            var kidDniOtherDoc = document.getElementsByClassName("childDniOtherDoc");

            for (var i = 0; i < kidsTotal.length; i++) {
                var kidNameVal = $(kidsTotal[i]).find("input.childName").val();
                var kidPaternalNameVal = $(kidsTotal[i]).find("input.childPaternalName").val();
                var kidMaternalNameVal = $(kidsTotal[i]).find("input.childMaternalName").val();
                var kidAgeVal = $(kidsTotal[i]).find("input.childAge").val();
                var kidSexVal = $(kidsTotal[i]).find("select.childSex").val();
                var kidBirthDateVal = $(kidsTotal[i]).find("input.childBirthDate").val();
                var kidHasDiscapacityVal = $(kidsTotal[i]).find("input.childHasDiscapacity").is(":checked");
                var kidDniOtherDocVal = $(kidsTotal[i]).find("input.childDniOtherDoc").val();

                formData.append(`Children[${i}].ChildName`, kidNameVal);
                formData.append(`Children[${i}].ChildPaternalName`, kidPaternalNameVal);
                formData.append(`Children[${i}].ChildMaternalName`, kidMaternalNameVal);
                formData.append(`Children[${i}].ChildAge`, kidAgeVal);
                formData.append(`Children[${i}].ChildSex`, kidSexVal);
                formData.append(`Children[${i}].ChildBirthDate`, kidBirthDateVal);
                formData.append(`Children[${i}].ChildHasDiscapacity`, kidHasDiscapacityVal);
                formData.append(`Children[${i}].ChildDniOtherDoc`, kidDniOtherDocVal);
            }

            //$("#data-info-form input").attr("disabled", true);
            //$("#data-info-form select").attr("disabled", true);
            //$("#btn-save").attr("disabled", true);
            showPageLoaderForSaving();


            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
            .always(function () {

                hidePageLoader();
            })
            .done(function (result) {
                showToastrSuccess();
                if ($("#RetirementSystem").val() == 2) { //Es ONP
                    $("#PrivateManagementPensionFundId").val(0).trigger("change");
                    $("#AfpUserCode").val("");
                    $("#AfpJoiningDate").datepicker("update", "");
                    $("#AfpLeavingDate").datepicker("update", "");
                }

            })
            .fail(function (e) {
                //$("#data-info-form input").attr("disabled", true);
                //$("#data-info-form select").attr("disabled", true);
                //$("#btn-save").attr("disabled", true);
                showToastrFail(e.responseText);
            });
        }
    };

    var validate = {
        init: function () {
            $("#data-info-form").validate({
                ignore: [],
                invalidHandler: function (e, validator) {
                    if (validator.errorList.length) {
                        var tabId = jQuery(validator.errorList[0].element).closest(".tab-pane").attr("id");
                        $(`a[href="#${tabId}"]`).tab("show");
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        },
        reset: function () {
            validate.form.resetForm();
        }
    };

    var childrenSection = {
        createSection: function () {
            var template = ``;

            template += `<div style="margin-top:18px;padding-right:22px;padding-left:22px" class="kidstotal">`;
            template += `   <label> Información del Hijo : </label>`;
            template += `   <button style="height:38px; width:40px" class="form-control m-input btn btn-danger btn-sm m-btn--icon delete-children" type="button" onclick="this.parentNode.outerHTML = '';">`;
            template += `       <span><i class="la la-trash"></i></span>`;
            template += `   </button>`;
            //Names Section
            template += `   <div class="form-group m-form__group row">`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Nombre</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input class="form-control m-input childName" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Apellido Paterno</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input class="form-control m-input childPaternalName" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Apellido Materno</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input class="form-control m-input childMaternalName" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `   </div>`

            //Info Section
            template += `   <div class="form-group m-form__group row">`;
            template += `      <div class="m-form__group-sub col-lg-2">`;
            template += `          <label class="form-control-label">Edad</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input class="form-control m-input childAge" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-2">`;
            template += `          <label class="form-control-label">Sexo</label>`;
            template += `          <select class="form-control m-input select2-childsex childSex">`;
            template += `              <option value="0" disabled selected>Sexo</option>`;
            template += `              <option value="1">M</option>`;
            template += `              <option value="2">F</option>`;
            template += `          </select>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-2">`;
            template += `          <label class="form-control-label">Doc.DNI</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input  class="form-control m-input childDniOtherDoc" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Fecha de Nacimiento</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input class="form-control m-input childBirthDate" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-2">`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <label style="display:block">Tiene Discapacidad</label>`;
            template += `              <label class="m-checkbox m-checkbox--bold m-checkbox--state-brand" style="margin-bottom:8px ; margin-top:8px">`;
            template += `                  <input type="checkbox" class="childHasDiscapacity"> Si`;
            template += `                  <span style="margin-bottom:8px ; margin-top:2px"></span>`;
            template += `              </label>`;
            template += `          </div>`;
            template += `      </div>`;
            template += `   </div>`;
            template += `</div>`;
            return template;
        },
        load: function (id) {
            $.ajax({
                type: "GET",
                url: `/admin/usuarios/identificacion-personal/ficha-de-datos/${id}/hijos`
            }).done(function (result) {
                for (var i = 0; i < result.length; i++) {
                    var template = ``;
                    template += `<div style="margin-top:18px;padding-right:22px;padding-left:22px" class="kidstotal">`;
                    template += `   <label> Información del Hijo : </label>`;
                    template += `   <button style="height:38px; width:40px" class="form-control m-input btn btn-danger btn-sm m-btn--icon delete-children" type="button" onclick="this.parentNode.outerHTML = '';">`;
                    template += `       <span><i class="la la-trash"></i></span>`;
                    template += `   </button>`;
                    //Names Section
                    template += `   <div class="form-group m-form__group row">`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Nombre</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input class="form-control m-input childName" value="${result[i].name}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Apellido Paterno</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input class="form-control m-input childPaternalName" value="${result[i].paternalName}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Apellido Materno</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input class="form-control m-input childMaternalName"  value="${result[i].maternalName}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `   </div>`

                    //Info Section
                    template += `   <div class="form-group m-form__group row">`;
                    template += `      <div class="m-form__group-sub col-lg-2">`;
                    template += `          <label class="form-control-label">Edad</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input class="form-control m-input childAge"  value="${result[i].age}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-2">`;
                    template += `          <label class="form-control-label">Sexo</label>`;
                    template += `          <select class="form-control m-input select2-childsex childSex">`;
                    template += `              <option value="0" disabled selected>Sexo</option>`;
                    template += `              <option value="1">M</option>`;
                    template += `              <option value="2">F</option>`;
                    template += `          </select>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-2">`;
                    template += `          <label class="form-control-label">Doc.DNI</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input  class="form-control m-input childDniOtherDoc" value="${result[i].dniOtherDoc}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Fecha de Nacimiento</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input class="form-control m-input childBirthDate" value="${result[i].birthDate}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-2">`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <label style="display:block">Tiene Discapacidad</label>`;
                    template += `              <label class="m-checkbox m-checkbox--bold m-checkbox--state-brand" style="margin-bottom:8px ; margin-top:8px">`;
                    template += `                  <input type="checkbox" class="childHasDiscapacity"> Si`;
                    template += `                  <span style="margin-bottom:8px ; margin-top:2px"></span>`;
                    template += `              </label>`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `   </div>`;
                    template += `</div>`;

                    $("#childrenContainer").append(template);
                    $(".childSex:last").val(result[i].sex);
                    $(".childBirthDate:last").datepicker({
                        clearBtn: true,
                        orientation: "bottom",
                        format: _app.constants.formats.datepicker
                    });
                    $('.childHasDiscapacity:last').prop('checked', result[i].hasDiscapacity);
                }
            }).fail(function (e) {

            });
        },
        events: function () {
            $("#btn-add-child").on('click', function () {
                var newSectionhtml = childrenSection.createSection();
                $("#childrenContainer").append(newSectionhtml);

                $(`.childBirthDate`).datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $(`.childBirthDate`).datepicker("setEndDate", moment().toDate());
            });
        },
        init: function () {
            this.load(LaborInformationId);
            this.events();
        }
    };

    var datatable = {
        retirementSystemHistory: {
            object: null,
            options: {
                ajax: {
                    url: `/user/usuarios/identificacion-personal/ficha-datos/${$(Id).val()}/sistema-retiro/historial`,
                    type: "GET"
                },
                pageLength: 5,
                columns: [
                    {
                        title: "Sistema",
                        data: "retirementSystem"
                    },
                    {
                        title: "Fec. Entrada",
                        data: "joiningDate"
                    },
                    {
                        title: "Fec. Fin",
                        data: "levaingDate"
                    },
                    {
                        title: "Código AFP",
                        data: "afpUserCode"
                    },
                    {
                        title: "Entidad AFP",
                        data: "privateManagementPensionFund"
                    },
                    {
                        title: "Estado",
                        data: "status"
                    }
                ]
            },
            reload: function () {
                datatable.retirementSystemHistory.object.ajax.reload();
            },
            init: function () {
                datatable.retirementSystemHistory.options.order = [5, "desc"]
                datatable.retirementSystemHistory.object = $("#retirement_system_history_datatable").DataTable(datatable.retirementSystemHistory.options);
            }
        },
        init: function () {
            this.retirementSystemHistory.init();
        }
    }

    return {
        init: function () {
            datepicker.init();
            validate.init();
            select2.init();
            childrenSection.init();
            datatable.init();
        }
    };

}();
$(function () {
    userForm.init();
    $("input[type='number']").prop('disabled', true);
    $("input[type='text']").prop('disabled', true);
    $("input[type='file']").prop('disabled', true);
    $("select").attr('disabled', true);
});
