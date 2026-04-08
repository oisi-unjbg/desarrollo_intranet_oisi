var Inscription = function () {
    var init = function () {
        select2.init();
        radio.init();
        datepicker.init();
        checkbox.init();
        modalform.init();
        //$(".m-form__group-sub label").addClass("text-primary");
    };
    var modalform = {
        submit: function (form) {
            var formData = new FormData($(form).get(0));
            $("#add_payment_form input").attr("disabled", true);
            $("#add_payment_form select").attr("disabled", true);
            $(".btn-save-payment").addLoader();

            formData.append("SecondaryEducationType", $('input[name="SecondaryEducationType"]:checked').val());
            formData.append("AppTermAdmissionTypeId", $("#AppTermAdmissionTypeId").val());
            formData.append("Admissionfolder", $("#Admissionfolder").val());
            $.ajax({
                data: formData,
                type: "POST",
                contentType: false,
                processData: false,
                url: $(form).attr("action")
            })
                .always(function () {
                    $("#add_payment_form input").attr("disabled", false);
                    $("#add_payment_form select").attr("disabled", false);
                    $(".btn-save-payment").removeLoader();
                })
                .done(function (data) {
                    swal({
                        type: "success",
                        allowOutsideClick: false,
                        title: "Éxito",
                        text: "Pago guardado satisfactoriamente.",
                        confirmButtonText: "Aceptar"
                    }).then((result) => {
                        $("#PaidAmount").val("S/. " + data.amount);
                        $("#InvoiceId").val(data.id);
                        $("#PaymentType").val(data.paymentType)
                        $("#payment_modal").modal("hide");
                    });
                })
                .fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error al guardar pago.",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText,
                        confirmButtonText: "Aceptar"
                    });
                });
        },
        init: function () {
            $("#add_payment_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    modalform.submit(formElement);

                }
            });
        }
    };
    var select2 = {
        init: function () {
            this.universitypreparation.init();
            this.placepayment.init();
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
            this.documentType.init();
            this.maritalStatus.init();
            this.nationality.init();

            this.careers.init();
            this.academicprograms.init();
            this.campus.init();

            this.examcampus.init();

            this.channels.init();
            this.channelcareers.init();

            this.internalAcademicPrograms.init();
            this.terms.init();
            this.languages_origins.init();
            this.languages_origins.render();
            this.bachelorOrGraduated.init();

            this.schools.init();
            this.racialIndentity.init();
        },
        bachelorOrGraduated: {
            init: function () {
                $("#BachelorOrGraduate").select2({
                    placeholder: "Seleccionar...",
                    minimumResultsForSearch: -1
                });
            }
        },
        universitypreparation: {
            init: function () {
                $(".select-universitypreparation").select2({
                    placeholder: "Preparación universitaria",
                    minimumResultsForSearch: -1
                })
            }
        },
        languages_origins: {
            init: function () {
                $(".select-original-languages").select2({
                    placeholder: "Lengua originaria"
                })

                $(".select-original-languages-level").select2({
                    placeholder: "Dominio de lengua originaria",
                    minimumResultsForSearch: -1
                })
            },
            render: function () {
                $("#add_language_origin").on('click', function () {
                    $.ajax({
                        url: "/inscripcion/obtener-lenguas-originarias",
                        data: {
                            count: countOriginalLanguage
                        },
                        success: function (data) {
                            $("#initial_language_div").after(data);
                        }
                    }).done(function () {
                        $(".select-original-languages").select2({
                            placeholder: "Lengua originaria",
                            minimumResultsForSearch: -1
                        });

                        $(".select-original-languages-level").select2({
                            placeholder: "Dominio de lengua originaria",
                            minimumResultsForSearch: -1
                        });
                        countOriginalLanguage++;
                    });
                });
            }
        },
        placepayment: {
            init: function () {
                $(".select-place-payment").select2({
                    placeholder: "Lugar de pago",
                    minimumResultsForSearch: -1
                }).on("change", function () {
                    var type = $(this).val();
                    if (type == 1) {
                        $(".cash-section").hide();
                        $(".bank-section").show();
                        $("#add_payment_form #Serie").prop("required", false);
                        $("#add_payment_form #Receipt").prop("required", false);
                        $("#add_payment_form #Sequence").prop("required", true);
                    } else {
                        $(".cash-section").show();
                        $(".bank-section").hide();
                        $("#add_payment_form #Serie").prop("required", true);
                        $("#add_payment_form #Receipt").prop("required", true);
                        $("#add_payment_form #Sequence").prop("required", false);
                    }
                });
            }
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
                    //url: ("/departamentos/get?countryCode=" + code).proto().parseURL()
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

                        $("#" + id).on("change", function () {
                            $(this).valid();
                        });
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
                        $(".select2-departments").on("change", function () {
                            $(this).valid();
                        });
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
                    url: ("/departamentos/" + departmentId + "/provincias/" + provinceId + "/distritos/get").proto().parseURL()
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
        examcampus: {
            init: function () {
                this.load();
            },
            load: function () {
                var applicationTermId = $("#ApplicationTermId").val();
                $.ajax({
                    url: `/sedes-examen/${applicationTermId}/get`.proto().parseURL()
                }).done(function (result) {
                    $("#ExamCampusId").select2({
                        data: result.items
                    });

                    $("#ExamCampusId").on("change", function () {
                        $(this).valid();
                    });
                });
            }
        },
        careers: {
            init: function () {
                var applicationTermId = $("#ApplicationTermId").val();

                $(".select2-careers").prop("disabled", true);

                $.ajax({
                    url: `/vacantes/${applicationTermId}/carreras/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        placeholder: "Escuela Profesional",
                        data: result.items
                    });

                    $(".select2-careers").on("change", function () {
                        if ($('#AcademicProgramId').length) {
                            select2.academicprograms.fill($(this).val());
                        }
                        else {
                            select2.campus.fill();
                        }
                    });

                    if (result.items.length) {
                        $(".select2-careers").prop("disabled", false);
                        $(".select2-careers").trigger("change");
                    }
                });
            }
        },
        academicprograms: {
            init: function () {
                $(".select2-academicprograms").select2({
                    placeholder: "Programa Académico"
                });

                $(".select2-academicprograms").on("change", function () {                    
                    select2.campus.fill();
                });
            },
            fill: function (careerId) {
                var applicationTermId = $("#ApplicationTermId").val();

                $(".select2-academicprograms").prop("disabled", true);
                $(".select2-academicprograms").empty();

                $.ajax({
                    url: `/vacantes/${applicationTermId}/carreras/${careerId}/programas/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-academicprograms").select2({
                        data: result.items,
                        placeholder: "Programa Académico"
                    });

                    if (result.items.length) {
                        $(".select2-academicprograms").prop("disabled", false);
                        $(".select2-academicprograms").trigger("change");
                    }
                });
            }
        },
        campus: {
            init: function () {
                $(".select2-campus").select2({
                    placeholder: "Sede a postular"
                });
            },
            fill: function () {
                var applicationTermId = $("#ApplicationTermId").val();
                var careerId = $("#CareerId").val();
                var academicProgramId = $("#AcademicProgramId").val() ? $("#AcademicProgramId").val() : _app.constants.guid.empty;

                $(".select2-campus").prop("disabled", true);
                $(".select2-campus").empty();

                $.ajax({
                    url: `/vacantes/${applicationTermId}/carreras/${careerId}/programas/${academicProgramId}/sedes/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-campus").select2({
                        data: result.items,
                        placeholder: "Sede a postular"
                    });
                    if (result.items.length) {
                        $(".select2-campus").prop("disabled", false);
                        $(".select2-campus").trigger("change");
                    }
                });
            }
        },
        maritalStatus: {
            init: function () {
                $(".select2-maritalstatus").select2();
            }
        },
        documentType: {
            init: function () {
                $(".select2-documenttype").select2();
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
                        $(".select2-admissiontype").prop("disabled", false);
                    }
                })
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
            },
            fill: function () {
                $.ajax({
                    url: "/paises/get".proto().parseURL()
                }).done(function (result) {

                    $(".select2-country").select2({
                        data: result.items,
                        templateResult: formatCountry,
                        templateSelection: formatCountry
                    });

                    if (result.peru != null) {
                        $(".select2-country").val(result.peru).trigger("change");
                    }
                    //if ($("#BirthCountryIdDefault").val() !== "") {
                    //    $(".select2-country").val($("#BirthCountryIdDefault").val()).trigger("change");
                    //}
                    //else {
                    //    $(".select2-country").val("PE").trigger("change");
                    //}
                    //$(".select2-country").val("PE").trigger("change");

                })
                //    .always(function () {

                //    $(".select2-country").prop("disabled", false);
                //});

            }
        },
        channels: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/canales/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-channels").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $(".select2-channels").on("change", function () {
                    $(this).valid();
                    let channelId = $(this).val()
                    select2.channelcareers.load(channelId);
                });
            },
        },
        channelcareers: {
            init: function () {
                $(".select2-channelcareers").select2();
                $(".select2-channelcareers").prop("disabled", true);

                $(".select2-channelcareers").on("change", function () {
                    $(this).valid();
                    if ($('#AcademicProgramId').length) {
                        select2.academicprograms.fill($(this).val());
                    }
                });
            },
            clear: function () {
                var placeholder = $("#careerid_select_placeholder").val();
                $(".select2-channelcareers").empty();
                $(".select2-channelcareers").html(`<option value="@(Guid.Empty)" disabled selected>${placeholder}</option>`);
            },
            load: function (channelId) {
                $(".select2-channelcareers").prop("disabled", false);
                let applicationTermAdmissionTypeId = $("#AppTermAdmissionTypeId").val();
                $.ajax({
                    url: `/canales/${channelId}/carreras/get/${applicationTermAdmissionTypeId}`.proto().parseURL()
                }).done(function (result) {
                    select2.channelcareers.clear();
                    $(".select2-channelcareers").select2({
                        data: result.items
                    });                   

                    if ($("#CareerIdDefault").val() !== _app.constants.guid.empty && $("#CareerIdDefault").val() !== "")
                        $(".select2-channelcareers").val($("#CareerIdDefault").val());

                    if (result.items.length) {
                        $(".select2-channelcareers").prop("disabled", false);
                        $(".select2-channelcareers").trigger("change");
                    }
                });
            }
        },
        internalAcademicPrograms: {
            init: function () {
                if ($(".select2-internalAcademicPrograms") != null && $(".select2-internalAcademicPrograms") != undefined) {
                    $(".select2-internalAcademicPrograms").prop("disabled", true);
                    $.ajax({
                        url: "/programas-academicos/get".proto().parseURL()
                    }).done(function (result) {
                        $(".select2-internalAcademicPrograms").select2({
                            data: result
                        });
                        if (result.length) {
                            $(".select2-internalAcademicPrograms").prop("disabled", false);
                        }
                        $(".select2-internalAcademicPrograms").trigger("change");
                    });
                }
            }
        },
        terms: {
            init: function () {
                if ($(".select2-terms") != null && $(".select2-terms") != undefined) {
                    $(".select2-terms").prop("disabled", true);
                    $.ajax({
                        url: "/periodos/get".proto().parseURL()
                    }).done(function (result) {
                        $(".select2-terms").select2({
                            data: result.items,
                            selected: result.selected
                        });
                        if (result.items.length) {
                            $(".select2-terms").prop("disabled", false);
                        }
                        $(".select2-terms").trigger("change");
                    });
                }
            }
        },
        schools: {
            init: function () {
                $("#SecondaryEducationSchoolId").select2({
                    placeholder: "Seleccione un colegio",
                    disabled: true
                });
            },
            load: function () {
                $("#SecondaryEducationSchoolId").select2({
                    disabled: false,
                    width: "100%",
                    allowClear: false,
                    placeholder: "Buscar un colegio...",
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
            }
        },
        racialIndentity: {
            init: function () {
                $(".select2-racial-identity").select2({
                    placeholder: "Indentidad racial"
                });
            },
        },
    };
    var countOriginalLanguage = 2;

    function formatCountry(state) {
        if (!state.id) {
            console.log(state.text);
            return state.text;
        }
        var baseUrl = "http://www.geonames.org/flags/s";
        var $state = $(
            "<span><img src='" + baseUrl + "/" + state.element.value.toLowerCase() + ".png' class='img-flag' /> " + state.text + "</span>"
        );
        return $state;
    };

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
            this.hasDiscapacity.init();
            this.racialIndentity.init();
        },
        representative: {
            init: function () {
                $("input[name=Representative]").on("change", function () {
                    if ($(this).val() == _app.constants.representativeType.none.value) {
                        $("#RepresentativeName").prop("disabled", true);
                        $("#RepresentativeRelation").prop("disabled", true);
                        $("#RepresentativeOccupation").prop("disabled", true);
                        $("#RepresentativeBusiness").prop("disabled", true);
                        $("#RepresentativePhone").prop("disabled", true);
                        $("#RepresentativeEmail").prop("disabled", true);
                        $("#RepresentativeName").val(null);
                        $("#RepresentativeRelation").val(null);
                        $("#RepresentativeOccupation").val(null);
                        $("#RepresentativeBusiness").val(null);
                        $("#RepresentativePhone").val(null);
                        $("#RepresentativeEmail").val(null);

                        $("#RepresentativeName").prop("required", false);
                        $("#RepresentativeRelation").prop("required", false);
                        $("#RepresentativePhone").prop("required", false);
                        $("#RepresentativeEmail").prop("required", false);

                        $("#RepresentativeName").valid();
                        $("#RepresentativeRelation").valid();
                        $("#RepresentativePhone").valid();
                        $("#RepresentativeEmail").valid();
                    } else {
                        $("#RepresentativeName").prop("disabled", false);
                        $("#RepresentativeRelation").prop("disabled", false);
                        $("#RepresentativeOccupation").prop("disabled", false);
                        $("#RepresentativeBusiness").prop("disabled", false);
                        $("#RepresentativePhone").prop("disabled", false);
                        $("#RepresentativeEmail").prop("disabled", false);

                        $("#RepresentativeName").prop("required", true);
                        $("#RepresentativeRelation").prop("required", true);
                        $("#RepresentativePhone").prop("required", true);
                        $("#RepresentativeEmail").prop("required", false);
                    }
                    if ($(this).val() == _app.constants.representativeType.father.value) {
                        $("#RepresentativeRelation").val(_app.constants.representativeType.father.text);
                        $("#RepresentativeRelation").prop("disabled", true);
                        $("#RepresentativeRelation").prop("required", false);
                        $("#RepresentativeRelation").valid();
                    }
                    else if ($(this).val() == _app.constants.representativeType.mother.value) {
                        $("#RepresentativeRelation").val(_app.constants.representativeType.mother.text);
                        $("#RepresentativeRelation").prop("disabled", true);
                        $("#RepresentativeRelation").prop("required", false);
                        $("#RepresentativeRelation").valid();
                    }
                    else if ($(this).val() == _app.constants.representativeType.other.value) {
                        $("#RepresentativeRelation").val(null);
                        $("#RepresentativeRelation").prop("disabled", false);
                        $("#RepresentativeRelation").prop("required", true);
                        $("#RepresentativeRelation").valid();
                    }
                });
            }
        },
        finishedSecondaryEducation: {
            init: function () {
                $("input[name=SecondaryEducationFinished]").on("change", function () {
                    if ($(this).val() == _app.constants.finishedSecondaryEducation.anotherCase.value) {
                        $("#SecondaryEducationFinishedOther").prop("disabled", false);
                        $("#SecondaryEducationFinishedOther").prop("required", true);
                    }
                    else {
                        $("#SecondaryEducationFinishedOther").prop("required", false);
                        $("#SecondaryEducationFinishedOther").valid();
                        $("#SecondaryEducationFinishedOther").prop("disabled", true);
                        $("#SecondaryEducationFinishedOther").val(null);
                    }
                    if ($(this).val() == _app.constants.finishedSecondaryEducation.notYet.value) {
                        $("#SecondaryEducationEnds").val("Actualidad");
                        $("#SecondaryEducationEnds").prop("disabled", true);
                        $("#SecondaryEducationStarts").datepicker("setEndDate", '+0d');
                    }
                    else {
                        $("#SecondaryEducationEnds").val(null);
                        $("#SecondaryEducationEnds").prop("disabled", false);
                    }
                });
            }
        },
        secondaryEducationType: {
            init: function () {
                $("input[name=SecondaryEducationType]").on("change", function () {
                    if ($(this).val() == _app.constants.secondaryEducationType.other.value) {
                        $("#SecondaryEducationTypeOther").prop("disabled", false);
                    }
                    else {
                        $("#SecondaryEducationTypeOther").prop("disabled", true);
                        $("#SecondaryEducationTypeOther").val(null);
                    }
                });

                $('input[type=radio][name=SecondaryEducationType]').change(function () {
                    $("#SecondaryEducationSchoolId").val(null).trigger("change");

                    if (this.value == 5) {
                        $("#foreign-school-information").removeClass("m--hide");
                        $("#local-school-information").addClass("m--hide");

                        $("#SecondaryEducationName").rules("add", "required");
                        $("#SecondaryEducationSchoolId").rules("remove", "required");
                        $("#SecondaryEducationDepartmentId").rules("remove", "required");
                        $("#SecondaryEducationProvinceId").rules("remove", "required");
                    }
                    else {
                        $("#foreign-school-information").addClass("m--hide");
                        $("#local-school-information").removeClass("m--hide");

                        $("#SecondaryEducationName").rules("remove", "required");
                        $("#SecondaryEducationDepartmentId").rules("add", "required");
                        $("#SecondaryEducationProvinceId").rules("add", "required");
                        $("#SecondaryEducationSchoolId").rules("add", "required");
                    }
                });            
            }
        },
        broadcastMedium: {
            init: function () {
                $("input[name=BroadcastMedium]").on("change", function () {
                    if ($(this).val() == _app.constants.broadcastMedium.other.value) {
                        $("#BroadcastMediumOther").prop("disabled", false);
                        $("#BroadcastMediumOther").prop("required", true);
                    }
                    else {
                        $("#BroadcastMediumOther").prop("required", false);
                        $("#BroadcastMediumOther").valid();
                        $("#BroadcastMediumOther").prop("disabled", true);
                        $("#BroadcastMediumOther").val(null);
                    }
                });
            }
        },
        hasDiscapacity: {
            init: function () {
                $("input[name=HasDiscapacity]").on("change", function () {
                    if ($(this).val() == "true") {
                        $("#DiscapacityType").prop("disabled", false);
                        $("#DiscapacityType").prop("required", true);
                    }
                    else {
                        $("#DiscapacityType").prop("disabled", true);
                        $("#DiscapacityType").prop("required", false);
                        $("#DiscapacityType").val(null);
                        $("#DiscapacityType").validate();
                    }
                });
            }
        },
        racialIndentity: {
            init: function () {
                $("input[name=RacialIdentity]").on("change", function () {
                    if ($(this).val() == 1) {
                        $("#RacialIdentityCommunity").prop("disabled", false);
                    }
                    else {
                        $("#RacialIdentityCommunity").prop("disabled", true);
                        $("#RacialIdentityCommunity").val(null).trigger("change");
                        $("#RacialIdentityCommunity").validate();
                    }
                });
            }
        },
    };


    var datepicker = {
        init: function () {
            this.birthdate.init();
            this.secondaryEducationRange.init();
            this.superiorEducation1.init();
            this.superiorEducation2.init();
            this.paymentdate.init();
        },
        paymentdate: {
            init: function () {
                $(".datepicker-paymentdate").datepicker({
                    format: _app.constants.formats.datepicker
                });
            }
        },
        birthdate: {
            init: function () {
                $(".datepicker-birthdate").datepicker({
                    format: _app.constants.formats.datepicker,
                    endDate: '-1d'
                }).one("show", function () {
                    $(this).val("01/01/1990").datepicker("update").trigger("change");
                });
                $(".datepicker-birthdate").change(function () {
                    var date = moment($(this).val(), _app.constants.formats.momentJsDate);
                    var currentDate = moment();
                    $("#Age").val(currentDate.diff(date, "year"));
                });

                $(".datepicker-birthdate").on("change", function () {
                    var date = moment($(this).val(), _app.constants.formats.momentJsDate);
                    var currentDate = moment();
                    var age = currentDate.diff(date, "year");
                    //if (age < 18 && ValidateDownloadResultByAge) {
                    //    $("#modal_message_for_younger").modal("show");
                    //} 
                })


            }
        },
        secondaryEducationRange: {
            init: function () {
                $("#SecondaryEducationStarts").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years",
                    endDate: '+0d'
                }).on("changeDate", function (e) {
                    $(this).valid();
                    $("#SecondaryEducationEnds").datepicker("setStartDate", e.date);
                });
                $("#SecondaryEducationEnds").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years",
                    endDate: '+0d'
                }).on("changeDate", function (e) {
                    $(this).valid();
                    $("#SecondaryEducationStarts").datepicker("setEndDate", e.date);
                });
            }
        },
        superiorEducation1: {
            init: function () {
                $("#SuperiorEducationStarts1").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years"
                }).on("changeDate", function (e) {
                    $("#SuperiorEducationEnds1").datepicker("setStartDate", e.date);
                });
                $("#SuperiorEducationEnds1").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years"
                }).on("changeDate", function (e) {
                    $("#SuperiorEducationStarts1").datepicker("setEndDate", e.date);
                });
            }
        },
        superiorEducation2: {
            init: function () {
                $("#SuperiorEducationStarts2").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years"
                }).on("changeDate", function (e) {
                    $("#SuperiorEducationEnds2").datepicker("setStartDate", e.date);
                });;
                $("#SuperiorEducationEnds2").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years"
                }).on("changeDate", function (e) {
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

                        $("#Occupation").prop("required", true);
                        $("#EmploymentStatus").prop("required", true);
                        $("#Business").prop("required", true);
                    }
                    else {
                        $("#Occupation").prop("required", false);
                        $("#EmploymentStatus").prop("required", false);
                        $("#Business").prop("required", false);
                        $("#Occupation").valid();
                        $("#EmploymentStatus").valid();
                        $("#Business").valid();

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
                $("#SuperiorEducationInstitution1").prop("disabled", false);
                $("#SuperiorEducationCareer1").prop("disabled", false);
                $("#SuperiorEducationFinished1").prop("disabled", false);
                $("#SuperiorEducationObtainedDegree1").prop("disabled", false);
                $("#SuperiorEducationStarts1").prop("disabled", false);
                //$("#SuperiorEducationEnds1").prop("disabled", false);
                $("#HasTwoSuperiorEducations").prop("disabled", false);
                //$("#HasOtherSuperiorEducation").change(function () {
                //if ($(this).is(":checked")) {
                //}
                //else {

                //    $("#HasTwoSuperiorEducations").prop("checked", false).trigger("change");

                //    $("#SuperiorEducationInstitution1").prop("disabled", true);
                //    $("#SuperiorEducationCareer1").prop("disabled", true);
                //    $("#SuperiorEducationFinished1").prop("checked", true).trigger("change");
                //    $("#SuperiorEducationFinished1").prop("disabled", true);
                //    $("#SuperiorEducationObtainedDegree1").prop("disabled", true);
                //    $("#SuperiorEducationStarts1").prop("disabled", true);
                //    $("#SuperiorEducationEnds1").prop("disabled", true);
                //    $("#HasTwoSuperiorEducations").prop("disabled", true);

                //    $("#SuperiorEducationInstitution1").val(null);
                //    $("#SuperiorEducationCareer1").val(null);
                //    $("#SuperiorEducationObtainedDegree1").val(null);
                //    $("#SuperiorEducationStarts1").val(null);
                //    $("#SuperiorEducationEnds1").val(null);
                //}
                //});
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
    };


    var WizardDemo = function () {
        //== Base elements
        var wizardEl = $('#m_wizard');
        var formEl = $('#m_form');
        var validator;
        var wizard;

        //== Private functions
        var initWizard = function () {
            //== Initialize form wizard
            wizard = new mWizard('m_wizard', {
                startStep: 1
            });

            //== Validation before going to next page
            wizard.on('beforeNext', function (wizardObj) {
                if (validator.form() !== true) {
                    console.log("entro");
                    wizardObj.stop();  // don't go to the next step
                }
            });

            //== Change event
            wizard.on('change', function (wizard) {
                mUtil.scrollTop();
            });
        };

        var initValidation = function () {
            validator = formEl.validate({
                //== Validate only visible fields
                ignore: ":hidden",
                //ignore: [],
                //== Validation rules
                rules: {
                    //=== Client Information(step 1)
                    //== Client details       
                },

                //== Validation messages
                messages: {
                    'account_communication[]': {
                        required: 'You must select at least one communication option'
                    },
                    accept: {
                        required: "You must accept the Terms and Conditions agreement!"
                    }
                },

                //== Display error
                invalidHandler: function (event, validator) {
                    mUtil.scrollTop();
                    swal({
                        "title": "",
                        "text": "Por favor, completar los campos requeridos.",
                        "type": "error",
                        "confirmButtonClass": "btn btn-primary m-btn m-btcriptn--wide"
                    });
                },

                //== Submit valid form
                submitHandler: function (form) {
                    if ($("#InvoiceId").val() != undefined) {
                        if ($("#InvoiceId").val() == "") {
                            swal({
                                "title": "",
                                "text": "Por favor, completar los datos del pago.",
                                "type": "error",
                                "confirmButtonClass": "btn btn-primary m-btn m-btcriptn--wide"
                            });
                            return;
                        }
                    }

                    $("#btnSave").addLoader();
                    var formData = new FormData($(form)[0]);

                    $('.select-original-languages').each(function (index, element) {
                        var _element = $(element);
                        var count_element = _element.data("count");
                        formData.append(`LanguageOrigins[${index}].LanguageOriginKey`, _element.val());

                    });


                    $('.select-original-languages-level').each(function (index, element) {
                        var _element = $(element);
                        var count_element = _element.data("count");
                        var index_inside = 0;
                        var array = _element.val();

                        if (array != undefined && array != null) {
                            array.forEach(function (item) {
                                console.log(item);
                                formData.append(`LanguageOriginLevels[${index_inside}].LanguageOriginKey`, count_element);
                                formData.append(`LanguageOriginLevels[${index_inside}].LanguageOriginLevelKey`, item);
                                index_inside++;
                            });
                        }





                    });


                    $.ajax({
                        method: "POST",
                        url: `/inscripcion/guardar-datos`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function (data) {
                            if (data.vocationalResults !== null && data.vocationalResults !== undefined && data.vocationalResults !== "") {
                                var table = document.getElementById('results-table');
                                var sumScore = 0;
                                for (var j = 0; j < data.vocationalResults.length; j++) {
                                    sumScore += data.vocationalResults[j].score;
                                }

                                for (var i = 0; i < data.vocationalResults.length; i++) {
                                    var tr = document.createElement('tr');
                                    var td1 = document.createElement('td');
                                    var td2 = document.createElement('td');
                                    var td3 = document.createElement('td');
                                    var text1 = document.createTextNode(`${i + 1}`);
                                    var text2 = document.createTextNode(`${data.vocationalResults[i].career}`);
                                    var text3 = document.createTextNode(`${((data.vocationalResults[i].score / sumScore) * 100).toFixed(2)}%`);
                                    td1.appendChild(text1);
                                    td2.appendChild(text2);
                                    td3.appendChild(text3);
                                    tr.appendChild(td1);
                                    tr.appendChild(td2);
                                    tr.appendChild(td3);
                                    table.appendChild(tr);
                                }
                                $("#btn-modal-ok").attr("href", `/inscripcion/declaracion-jurada/${data.postulantid}`.proto().parseURL());

                                if (data.showPaymentPdf != null && data.showPaymentPdf == true) {
                                    //$("#btn-modal-payment-order").attr("href", `/inscripcion/orden-pago/${data.postulantid}`.proto().parseURL());
                                    $("#btn-modal-ok").attr("href", `/inscripcion/orden-pago/${data.postulantid}`.proto().parseURL());
                                    $("#btn-modal-ok").text("Descargar orden de pago");
                                }

                                $("#results-modal").modal('show');
                            } else {

                                //var html = "<div>Tarea realizada correctamente.</div>";

                                var url = `/inscripcion/declaracion-jurada/${data.postulantid}`.proto().parseURL();
                                var confirmText = "Aceptar y descargar declaración jurada";
                                if (data.showPaymentPdf != null && data.showPaymentPdf == true) {
                                    url = `/inscripcion/orden-pago/${data.postulantid}`.proto().parseURL();
                                    //html = html + `<br><a href="${url}" class="btn btn-info btn-block" target="_blank">Orden de pago</a>`;  
                                    confirmText = "Descargar orden de pago"
                                }

                                if (ValidateDownloadResultByAge) {
                                    var date = moment($(".datepicker-birthdate").val(), _app.constants.formats.momentJsDate);
                                    var currentDate = moment();
                                    var age = currentDate.diff(date, "year");

                                    if (age < 18) {
                                        url = ``;
                                        confirmText = "Aceptar";
                                    }
                                }

                                swal({
                                    "title": "",
                                    "text": "Su inscripción ha sido registrada correctamente",
                                    //"html": html,
                                    "type": "success",
                                    "confirmButtonClass": "btn btn-primary m-btn m-btn--wide",
                                    allowOutsideClick: false,
                                    //confirmButtonText: "Aceptar y descargar declaración jurada",
                                    confirmButtonText: confirmText,
                                }).then(function (isConfirm) {
                                    if (isConfirm.value) {
                                        if (url != "") { 
                                            window.open(url, "_blank");
                                        }
                                        //window.open(`/inscripcion/declaracion-jurada/${data.postulantid}`.proto().parseURL(), "_blank");
                                        //window.location.href = '/resultados-admision?p=' + data.postulantid;
                                    }
                                });
                            }
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            $("#btnSave").removeLoader();
                        }
                    });
                }
            });
        };

        var datepicker = {
            init: function () {
                $('#m_form').find('.m-input').keypress(function (e) {
                    if (e.which == 13) // Enter key = keycode 13
                    {
                        return false;
                    }
                });

                this.formationTime.init();
            },
            formationTime: {
                init: function () {
                    $("#formationTime").datepicker({
                        endDate: "0d"
                    });
                    $("#formationTime").val("01/01/1990").datepicker("update").trigger("change");
                }
            }
        };

        var upload = {
            cropper: null,
            init: function () {
                var imageHeight = $("#ImageHeight").val();
                var imageWidth = $("#ImageWidth").val();

                $(".btn-image").on("click",
                    function () {
                        $("#image-modal").modal("show");
                    });

                $('#Picture').on('change', function () {
                    var reader = new FileReader();
                    reader.onload = function (event) {

                        if (upload.cropper != null) {
                            upload.cropper.destroy();
                        }

                        var image = $('#img-offi')[0];

                        $('.preview').css({
                            width: '100%',
                            overflow: 'hidden',
                            height: imageHeight,
                            maxWidth: imageWidth,
                            maxHeight: imageHeight
                        });

                        $("#img-offi").attr("src", event.target.result);
                        $("#cropper-hide").attr("src", event.target.result);

                        upload.cropper = new Cropper(image, {
                            dragMode: 'move',
                            preview: '.preview',
                            background: false,
                            viewMode: 1,
                            aspectRatio: imageWidth / imageHeight,
                            responsive: true,
                            autoCrop: true,
                            ready: function () {
                                $('#crop_button').trigger('click');
                            },
                            data: {
                                width: imageWidth,
                                height: imageHeight
                            }
                        });
                    }
                    $("#Picture").next().html("Reemplazar imagen");
                    reader.readAsDataURL(this.files[0]);
                });


                $('#btnCropSave').on('click', function () {
                    if (upload.cropper == null) {
                        return false;
                    }
                    console.log(upload.cropper);

                    $("#btnCropSave").addLoader();
                    var croppedimage = upload.cropper.getCroppedCanvas({ width: imageWidth, height: imageHeight }).toDataURL("image/png");

                    $("#image-modal").modal("hide");

                    $("#imageFile").prop('required', false);
                    $("#imageFile").valid();

                    $("#img-offi-preview").attr("src", croppedimage);
                    $("#urlCropImg").val(croppedimage);
                    $("#urlCropImg").valid();

                    $("#btnCropSave").removeLoader();
                });

                $('#image-modal').on('hidden.bs.modal', function () {
                    if (upload.cropper != null) {
                        upload.cropper.destroy();
                        $("#img-offi").attr("src", "/images/demo/user.png");
                        $("#Picture").val(null);
                        $("#Picture").next().html("Reemplazar imagen");
                    }
                });
            }
        }

        var select = {
            init: function () {
                $(".select-survey").select2();
            }
        }

        return {
            // public functions
            init: function () {
                wizardEl = $('#m_wizard');
                formEl = $('#m_form');
                initWizard();
                initValidation();
                upload.init();
                datepicker.init();
                select.init();
            }
        };
    }();

    return {
        init: function () {
            init();
            WizardDemo.init();

            $('.input_readonly_admi').keypress(function (e) {
                e.preventDefault();
            });

            $('input:not([type="file"],[type="radio"],[type="number"],[type="checkbox"],[type="email"]),textarea').on("input", function () {

                let p = this.selectionStart;
                this.value = this.value.toUpperCase();
                this.setSelectionRange(p, p);
            });

            var type = $('input[name=SecondaryEducationType]:checked').val();

            if (type != null && type != '') {
                if (type == 5) {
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
            }

            $(".custom-file-input").on('change', function (event) {
                var name = $(this).attr("name");

                if (name.indexOf('ModalityRequirements') >= 0) {
                    $(this).valid();
                    $(this).next('.custom-file-label').html(event.target.files[0].name);
                }                
            });
        }
    };
}();

$(function () {
    Inscription.init();
});