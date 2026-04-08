var InitApp = function () {
    var studentId = $("#StudentId").val();
    var curriculumVitaeId = $("#CurriculumVitaeId").val();

    var datePickers = {
        init: function () {
            $("#academic-formation-form input[Name=CertificateDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });

            $("#complementary-study-form input[Name=ComplementaryStudyStartDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });

            $("#complementary-study-form input[Name=ComplementaryStudyEndDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });


            $("#speciality-certificate-form input[Name=SpecialityCertificateStartDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });

            $("#speciality-certificate-form input[Name=SpecialityCertificateEndDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });


            $("#student-experience-form input[Name=StudentExperienceStartDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });

            $("#student-experience-form input[Name=StudentExperienceEndDate]").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });
        }
    }

    var curriculumForms = {
        studentExperience: {
            load: function () {
                $.ajax({
                    url: `/estudiante/curriculum/experiencia-laboral/${studentId}/obtener`,
                    type: "GET"
                }).done(function (data) {
                    $("#student-experience-container").html(data);
                });
            },
            reset: function () {
                $("#student-experience-form").validate().resetForm();
                $("#student-experience-form select[name=StudentExperienceType]").val(0).trigger("change");
                $("#student-experience-form select[name=StudentExperienceTerminationReason]").val(0).trigger("change");
                $("#student-experience-form select[name=StudentExperienceLevel]").val(0).trigger("change");
                $("#student-experience-form select[name=StudentExperienceContractType]").val(0).trigger("change");
                $("#student-experience-form input[name=StudentExperienceDocumentFile]").next('.custom-file-label').html("Seleccione archivo");
            },
            events: function () {
                $("#student-experience-form").validate({
                    submitHandler: function (form, e) {
                        $("#btnStudentExperienceSave").addLoader();
                        e.preventDefault();
                        let formData = new FormData(form);
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnStudentExperienceSave").removeLoader();
                            curriculumForms.studentExperience.reset();
                            curriculumForms.studentExperience.load();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnStudentExperienceSave").removeLoader();
                        }).always(function () {

                        });
                    }

                });
            },
            init: function () {
                this.events();
            }
        },
        abilityLanguage: {
            load: function () {
                $.ajax({
                    url: `/estudiante/curriculum/ofimatica-idioma/${studentId}/obtener`,
                    type: "GET"
                }).done(function (data) {
                    $("#ability-language-container").html(data);
                });
            },
            reset: function () {
                $("#ability-language-form").validate().resetForm();
                $("#ability-language-form select[name=AbilityLanguageType]").val(0).trigger("change");
                $("#ability-language-form select[name=AbilityLanguageLevel]").val(1).trigger("change");
                $("#ability-language-form input[name=AbilityLanguageDocumentFile]").next('.custom-file-label').html("Seleccione archivo");
            },
            events: function () {
                $("#ability-language-form").validate({
                    submitHandler: function (form, e) {
                        $("#btnAbilityLanguageSave").addLoader();
                        e.preventDefault();
                        let formData = new FormData(form);
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnAbilityLanguageSave").removeLoader();
                            curriculumForms.abilityLanguage.reset();
                            curriculumForms.abilityLanguage.load();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnAbilityLanguageSave").removeLoader();
                        }).always(function () {

                        });
                    }

                });
            },
            init: function () {
                this.events();
            }
        },
        specialityCertificate: {
            load: function () {
                $.ajax({
                    url: `/estudiante/curriculum/certificaciones-especialidad/${studentId}/obtener`,
                    type: "GET"
                }).done(function (data) {
                    $("#speciality-certificate-container").html(data);
                });                
            },
            reset: function () {
                $("#speciality-certificate-form").validate().resetForm();
                $("#speciality-certificate-form input[name=SpecialityCertificateFile]").next('.custom-file-label').html("Seleccione archivo");
            },
            events: function () {
                $("#speciality-certificate-form").validate({
                    submitHandler: function (form, e) {
                        $("#btnSpecialityCertificateSave").addLoader();
                        e.preventDefault();
                        let formData = new FormData(form);
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnSpecialityCertificateSave").removeLoader();
                            curriculumForms.specialityCertificate.reset();
                            curriculumForms.specialityCertificate.load();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnSpecialityCertificateSave").removeLoader();
                        }).always(function () {

                        });
                    }

                });
            },
            init: function () {
                this.events();
            }
        },
        complementaryStudy: {
            load: function () {
                $.ajax({
                    url: `/estudiante/curriculum/estudios-complementarios/${studentId}/obtener`,
                    type: "GET"
                }).done(function (data) {
                    $("#complementary-study-container").html(data);
                });
            },
            reset: function () {
                $("#complementary-study-form").validate().resetForm();
                $("#complementary-study-form select[name=ComplementaryStudyType]").val(0).trigger("change");
                $("#complementary-study-form input[name=ComplementaryStudyCertificateFile]").next('.custom-file-label').html("Seleccione archivo");
            },
            events: function () {
                $("#complementary-study-form").validate({
                    submitHandler: function (form, e) {
                        $("#btnComplementaryStudySave").addLoader();
                        e.preventDefault();
                        let formData = new FormData(form);
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnComplementaryStudySave").removeLoader();
                            curriculumForms.complementaryStudy.reset();
                            curriculumForms.complementaryStudy.load();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnComplementaryStudySave").removeLoader();
                        }).always(function () {

                        });
                    }

                });
            },
            init: function () {
                this.events();
            }
        },
        academicFormation: {
            load: function () {
                $.ajax({
                    url: `/estudiante/curriculum/formacion-academica/${studentId}/obtener`,
                    type: "GET"
                }).done(function (data) {
                    $("#academic-formation-container").html(data);
                });
            },
            reset: function () {
                $("#academic-formation-form").validate().resetForm();
                $("#academic-formation-form select[name=StudentCertificateLevel]").val(0).trigger("change");
                $("#academic-formation-form select[name=StudentCertificateType]").val(0).trigger("change");
                $("#academic-formation-form select[name=StudentCertificateMerit]").val(0).trigger("change");
                $("#academic-formation-form input[name=MeritFile]").next('.custom-file-label').html("Seleccione archivo");
                $("#academic-formation-form input[name=CertificateFile]").next('.custom-file-label').html("Seleccione archivo");
            },
            events: function () {
                $("#academic-formation-form").validate({
                    submitHandler: function (form, e) {
                        $("#btnAcademicFormationSave").addLoader();
                        e.preventDefault();
                        let formData = new FormData(form);
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnAcademicFormationSave").removeLoader();
                            curriculumForms.academicFormation.reset();
                            curriculumForms.academicFormation.load();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnAcademicFormationSave").removeLoader();
                        }).always(function () {

                        });
                    }

                });
            },
            init: function () {
                this.events();
            }
        },
        generalInformation: {
            load: function () {
                $.ajax({
                    url: `/estudiante/curriculum/datos-generales/${curriculumVitaeId}/obtener`,
                    type: "GET"
                }).done(function (data) {
                    $("#general-information-container").html(data);
                });
            },
            events: function () {
                $("#general-information-form").validate({
                    submitHandler: function (form, e) {
                        $("#btnGeneralInformationSave").addLoader();
                        e.preventDefault();
                        let formData = new FormData(form);
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnGeneralInformationSave").removeLoader();
                            curriculumForms.generalInformation.load();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnGeneralInformationSave").removeLoader();
                        }).always(function () {

                        });
                    }

                });
            },
            init: function () {
                this.load();
                this.events();
            }
        },
        init: function () {
            this.generalInformation.init();
            this.academicFormation.init();
            this.complementaryStudy.init();
            this.specialityCertificate.init();
            this.abilityLanguage.init();
            this.studentExperience.init();
        }
    };
    var select = {
        init: function () {
            this.tiutionStatus.init();
            this.studentCertificateLevel.init();
            this.studentCertificateType.init();
            this.studentCertificateMerit.init();
            this.complementaryStudyType.init();
            this.abilityLanguageLevel.init();
            this.abilityLanguageType.init();
            this.ability.init();
            this.language.init();
            this.studentExperienceType.init();
            this.studentExperienceLevel.init();
            this.studentExperienceContractType.init();
            this.studentExperienceTerminationReason.init();
        },
        tiutionStatus: {
            init: function () {
                $("#TiutionStatus").select2();
            }
        },
        studentCertificateLevel: {
            init: function () {
                $("#academic-formation-form select[name=StudentCertificateLevel]").select2();
            }
        },
        studentCertificateType: {
            init: function () {
                $("#academic-formation-form select[name=StudentCertificateType]").select2();
            }
        },
        studentCertificateMerit: {
            init: function () {
                $("#academic-formation-form select[name=StudentCertificateMerit]").select2();
            }
        },
        complementaryStudyType: {
            init: function () {
                $("#complementary-study-form select[name=ComplementaryStudyType]").select2();
            }
        },
        abilityLanguageType: {
            init: function () {
                $("#ability-language-form select[name=AbilityLanguageType]").select2();
                this.events();
            },
            events: function () {
                $("#ability-language-form select[name=AbilityLanguageType]").on("change", function () {
                    var option = $(this).val();
                    if (option == 1) { //Si seleccionamos idioma
                        $("#ability-language-form select[name=AbilityId]").val(0).trigger("change");
                        $("#ability-select-container").css("display", "none");
                        $("#language-select-container").css("display", "block");
                    } else if (option == 0) { //Si seleccionamos software
                        $("#ability-language-form select[name=LanguageId]").val(0).trigger("change");
                        $("#ability-select-container").css("display", "block");
                        $("#language-select-container").css("display", "none");
                    }
                });
            }
        },
        abilityLanguageLevel: {
            init: function () {
                $("#ability-language-form select[name=AbilityLanguageLevel]").select2();
            }
        },
        ability: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/habilidades/get`.proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#ability-language-form select[name=AbilityId]").select2({
                        data: result.items
                    });
                });
            }
        },
        language: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/lenguajes/get`.proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#ability-language-form select[name=LanguageId]").select2({
                        data: result.items
                    });
                });
            }
        },
        studentExperienceType: {
            init: function () {
                $("#student-experience-form select[name=StudentExperienceType]").select2();
            }
        },
        studentExperienceTerminationReason: {
            init: function () {
                $("#student-experience-form select[name=StudentExperienceTerminationReason]").select2();
            }
        },
        studentExperienceLevel: {
            init: function () {
                $("#student-experience-form select[name=StudentExperienceLevel]").select2();
            }
        },
        studentExperienceContractType: {
            init: function () {
                $("#student-experience-form select[name=StudentExperienceContractType]").select2();
            }
        }
        
    };

    var wizard = {
        object: null,
        load: function () {
            this.object = new mWizard('m_wizard', {
                startStep: 1
            });
        },
        events: {
            onChange: function () {
                $(".m-wizard__step-number").on("click", function () {
                    var step = $(this).data("step");
                    switch (step) {
                        case 1:
                            curriculumForms.generalInformation.load();
                            break;
                        case 2:
                            curriculumForms.academicFormation.reset();
                            curriculumForms.academicFormation.load();
                            break;
                        case 3:
                            curriculumForms.complementaryStudy.reset();
                            curriculumForms.complementaryStudy.load();
                            break;
                        case 4:
                            curriculumForms.specialityCertificate.reset();
                            curriculumForms.specialityCertificate.load();
                            break;
                        case 5:
                            curriculumForms.abilityLanguage.reset();
                            curriculumForms.abilityLanguage.load();
                            break;
                        case 6:
                            curriculumForms.studentExperience.reset();
                            curriculumForms.studentExperience.load();
                            break;
                        default:
                    }
                    wizard.object.goTo(step);

                });
            },
            init: function () {
                this.onChange();
            }
        },
        init: function () {
            this.events.init();
            this.load();
        }
    };

    return {
        init: function () {
            wizard.init();
            select.init();
            curriculumForms.init();
            datePickers.init();
        }
    };
}();

$(function () {
    InitApp.init();
});