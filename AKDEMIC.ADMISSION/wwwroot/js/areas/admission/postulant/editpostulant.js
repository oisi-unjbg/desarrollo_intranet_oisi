var EditPostulant = function () {
    var init = function () {
        modal.init();
        select2.init();
        radio.init();
        datepicker.init();
        checkbox.init();
        fileInput.init();
        $(".btn-inscription").on("click", function () {
            var admitedId = $(this).data("id");
            var $btn = $(this);
            $btn.addLoader();
            $.fileDownload(`/admision/admitidos/${admitedId}/ficha`.proto().parseURL())
                .always(function () {
                    $btn.removeLoader();
                }).done(function () {
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    datatable.postulants.reload();
                }).fail(function () {
                    toastr.error("No se pudo descargar el archivo", "Error");
                });
        });


        //$(".m-form__group-sub label").addClass("text-primary");

        $("#btnSave").on("click", function () {
            //console.log("dddddddddddddddd");
            $("#inscription-form").submit();
        });

        $("#inscription-form").validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                $('#error-alert').addClass('m--hide');

                var data = $(form).serialize();
                var formData = new FormData($(form)[0]);

                $('.select-original-languages').each(function (index, element) {
                    var _element = $(element);
                    var count_element = _element.data("count");
                    formData.append(`LanguageOrigins[${index}].LanguageOriginKey`, _element.val() == '' ? 0 : _element.val());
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

                //$(form).find("input").prop("disabled", true);
                //$(form).find("select").prop("disabled", true);
                $(form).find("#btnSave").addLoader();
                mApp.block("#inscription-form");

                //var id = $(form).find("Id");
                //var url = `/admision/poestulantes/${id.val()}/editar`
                $.ajax({
                    url: $(form).attr("action"),
                    method: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        setTimeout(function () {
                            window.location.reload();
                        },
                            1000);
                    })
                    .fail(function (e) {
                        toastr.error('Por favor, revise la información ingresada', _app.constants.toastr.title.error);

                        var errorText = '<ul>';

                        $.each(e.responseJSON, function (index, value) {
                            errorText += `<li>${value[0]}</li>`;
                        });
                        errorText += '</ul>'
                        $('#error-alert-text').html(errorText);
                        $('#error-alert').removeClass('m--hide');
                        $(window).scrollTop(0);

                        //$(form).find("input").prop("disabled", false);
                        //$(form).find("select").prop("disabled", false);
                        $(form).find("#btnSave").removeLoader();
                        mApp.unblock("#inscription-form");
                    });
            },
            invalidHandler: function (e, validator) {
                //validator.errorList contains an array of objects, where each object has properties "element" and "message".  element is the actual HTML Input.
                for (var i = 0; i < validator.errorList.length; i++) {
                    console.log(validator.errorList[i]);
                }

                //validator.errorMap is an object mapping input names -> error messages
                for (var i in validator.errorMap) {
                    console.log(i, ":", validator.errorMap[i]);
                }
            }
        });
    };

    var modal = {
        reinscription: {
            create: function () {
                $.ajax({
                    type: "POST",
                    url: "/admision/postulantes/reinscripcion",
                    data: {
                        PostulantId: $("#inscription-form input[name=Id]").val(),
                        ApplicationTermId: $("#reinscription-form .applicationTerm-select").val(),
                        AdmissionTypeId: $("#reinscription-form .admissionType-select").val()
                    }
                }).always(function () {
                    $("#reinscriptionModal").modal("hide");
                }).done(function () {
                    $("#reinscriptionModal").modal("hide");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    window.location.replace("/admision/postulantes");
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                });
            },
            show: function () {
                $("#reinscriptionModal").modal("show");
            },
            events: function () {
                $("#modalBtnSave").on('click', function () {
                    modal.reinscription.create();
                });

                $(".btn-reinscription").on('click', function () {
                    var id = $(this).data("id");
                    //Actualizar los select ?
                    modal.reinscription.show();
                });
            },
            init: function () {
                this.events();
            }
        },
        init: function () {
            this.reinscription.init();
        }
    };

    var select2 = {
        init: function () {
            this.modalSelects.init();
            this.universitypreparation.init();
            this.country.init();
            this.country.initEvents();
            this.departments.init();
            this.departments.initEvents();

            this.provinces.init();
            this.provinces.initEvents();

            this.schools.init();

            this.districts.init();

            this.country.fill();

            this.departments.fill("DepartmentId", null, false);
            this.departments.fill("SecondaryEducationDepartmentId", null, false);

            this.admissionType.init();
            this.maritalStatus.init();
            this.nationality.init();
            this.examcampus.init();
            this.internalAcademicPrograms.init();
            this.terms.init();

            this.languages_origins.init();
            this.languages_origins.render();

            this.channelcareers.init();
            this.channels.init();

            this.academicprograms.init();
            this.careers.init();
            this.campus.init();

            this.racialIndentity.init();
        },
        modalSelects: {
            admissionTerms: {
                load: function (postulantId) {
                    $.ajax({
                        url: (`/periodos-admission/activos/no-inscrito/${postulantId}/get`).proto().parseURL(),
                        type: "GET"
                    }).done(function (result) {
                        $("#reinscription-form .applicationTerm-select").select2({
                            data: result
                        });
                    });
                },
                events: function () {
                    $("#reinscription-form .applicationTerm-select").on("change", function () {
                        var applicationTermId = $(this).val();
                        select2.modalSelects.admissionTypes.load(applicationTermId);
                    });
                },
                init: function () {
                    var postulantId = $("#inscription-form input[name=Id]").val();
                    this.load(postulantId);
                    this.events();
                }
            },
            admissionTypes: {
                load: function (applicationTermId) {
                    $.ajax({
                        url: (`/periodo-admision/${applicationTermId}/modalidades/get`).proto().parseURL(),
                        type: "GET"
                    }).done(function (result) {
                        $("#reinscription-form .admissionType-select").empty();
                        $("#reinscription-form .admissionType-select").html(`<option value="0" disabled selected>Seleccione un Tipo de Postulación</option>`);

                        $("#reinscription-form .admissionType-select").select2({
                            data: result.items
                        });
                    });
                },
                init: function () {
                    $("#reinscription-form .admissionType-select").select2();
                }
            },
            init: function () {
                this.admissionTerms.init();
                this.admissionTypes.init();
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
                    placeholder: "Lengua originaria",
                    minimumResultsForSearch: -1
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
                            if ($("#" + id + "Default").val() !== "") {
                                $("#" + id).val($("#" + id + "Default").val());
                                $("#" + id + "Default").val("").trigger("change");
                            }
                            else if (allowClear) {
                                $("#" + id).val(null);
                            }
                        }
                        $("#" + id).trigger("change");
                        //var departmentIdDefault = $("#BirthDepartmentIdDefault").val();
                        //if departmentIdDefault != )
                        //$("#BirthDepartmentId").val(departmentIdDefault).trigger("change");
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
                            $("#" + id).val($("#" + id + "Default").val()).trigger("change");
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
                var applicationTermId = $("#ApplicationTermIdDefault").val();
                $.ajax({
                    url: `/sedes-examen/${applicationTermId}/get`.proto().parseURL()
                }).done(function (result) {
                    $("#ExamCampusId").select2({
                        data: result.items
                    });
                    if (result.items.length) {
                        if ($("#ExamCampusIdDefault").val() !== _app.constants.guid.empty && $("#ExamCampusIdDefault").val() !== "") {
                            $("#ExamCampusId").val($("#ExamCampusIdDefault").val()).trigger("change");
                        }
                    }

                    $("#ExamCampusId").on("change", function () {
                        console.log('cambio');
                        $(this).valid();
                    });
                });
            }
        },

        careers: {
            init: function () {
                var applicationTermId = $("#ApplicationTermIdDefault").val();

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
                        if ($("#CareerIdDefault").val() !== _app.constants.guid.empty && $("#CareerIdDefault").val() !== "") {
                            $(".select2-careers").val($("#CareerIdDefault").val());
                        }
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
                var applicationTermId = $("#ApplicationTermIdDefault").val();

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
                        if ($("#AcademicProgramIdDefault").val() !== _app.constants.guid.empty && $("#AcademicProgramIdDefault").val() !== "") {
                            $(".select2-academicprograms").val($("#AcademicProgramIdDefault").val());
                        }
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
                var applicationTermId = $("#ApplicationTermIdDefault").val();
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
                        if ($("#CampusIdDefault").val() !== _app.constants.guid.empty && $("#CampusIdDefault").val() !== "") {
                            $(".select2-campus").val($("#CampusIdDefault").val());
                        }
                        $(".select2-campus").trigger("change");
                    }

                    $("#CampusId").on("change", function () {
                        $(this).valid();
                    });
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

                var applicationTermId = $("#ApplicationTermIdDefault").val();
                $.ajax({
                    type: 'GET',
                    url: `/inscripcion/obtener-modalidades-admision/v2/${applicationTermId}`.proto().parseURL(),
                }).done(function (data) {
                    console.log(data);
                    var array = [];
                    data.forEach(element => array.push({ id: element.id, text: element.name }));

                    $(".select2-admissiontype").select2({
                        data: array,
                        minimumResultsForSearch: -1
                    });
                    if ($("#PostulationTypeIdDefault").val() !== "") {
                        $(".select2-admissiontype").val($("#PostulationTypeIdDefault").val()).trigger("change");
                    }
                    $(".select2-admissiontype").prop("disabled", false);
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
        channels: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/canales/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-channels").select2({
                        data: result.items
                    });

                    select2.channels.events();

                    if (result.items.length) {
                        if ($("#ChannelIdDefault").val() !== _app.constants.guid.empty && $("#ChannelIdDefault").val() !== "") {
                            $(".select2-channels").val($("#ChannelIdDefault").val());
                        }
                    }

                    $(".select2-channels").trigger("change");
                });
            },
            events: function () {
                $(".select2-channels").on("change", function () {
                    var channelId = $(this).val();
                    console.log("entro");
                    select2.channelcareers.load(channelId);
                });
            },
        },
        channelcareers: {
            init: function () {
                $(".select2-channelcareers").select2();
                $(".select2-channelcareers").prop("disabled", true);
            },
            clear: function () {
                $(".select2-channelcareers").empty();
                $(".select2-channelcareers").html(`<option value="@(Guid.Empty)" disabled selected>Seleccione una Escuela Profesional</option>`);
            },
            load: function (channelId) {
                var applicationTermId = $("#ApplicationTermIdDefault").val();

                var admissionTypeId = $(".select2-admissiontype").val();
                if (admissionTypeId == "" || admissionTypeId == null) {
                    admissionTypeId = $("#PostulationTypeIdDefault").val();
                }

                $.ajax({
                    url: `/canales/${channelId}/carreras/get/${applicationTermId}/${admissionTypeId}`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-channelcareers").prop("disabled", false);

                    select2.channelcareers.clear();

                    $(".select2-channelcareers").select2({
                        data: result.items
                    });

                    if ($("#CareerIdDefault").val() !== _app.constants.guid.empty && $("#CareerIdDefault").val() !== "") {
                        $(".select2-channelcareers").val($("#CareerIdDefault").val()).trigger("change");
                    }
                });
            },
        },
        schools: {
            init: function () {
                $("#SecondaryEducationSchoolId").select2({
                    placeholder: "Seleccione un colegio",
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
                    placeholder: "Seleccione un colegio",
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
        racialIndentity: {
            init: function () {
                $(".select2-racial-identity").select2({
                    placeholder: "Indentidad racial"
                });
            },
        },
    }
    var countOriginalLanguage = parseInt(originalLanguagesCount);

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
            this.hasDiscapacity.init();
            this.racialIndentity.init();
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
                            $("#RepresentativeName").val(null);
                            $("#RepresentativeRelation").val(null);
                            $("#RepresentativeOccupation").val(null);
                            $("#RepresentativeBusiness").val(null);
                            $("#RepresentativePhone").val(null);
                            $("#RepresentativeEmail").val(null);
                        } else {
                            $("#RepresentativeName").prop("disabled", false);
                            $("#RepresentativeRelation").prop("disabled", false);
                            $("#RepresentativeOccupation").prop("disabled", false);
                            $("#RepresentativeBusiness").prop("disabled", false);
                            $("#RepresentativePhone").prop("disabled", false);
                            $("#RepresentativeEmail").prop("disabled", false);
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
                            $("#SecondaryEducationFinishedOther").prop("required", true);
                        } else {
                            $("#SecondaryEducationFinishedOther").prop("required", false);
                            $("#SecondaryEducationFinishedOther").valid();
                            $("#SecondaryEducationFinishedOther").prop("disabled", true);
                            $("#SecondaryEducationFinishedOther").val(null);
                        }
                        if ($(this).val() == _app.constants.finishedSecondaryEducation.notYet.value) {
                            $("#SecondaryEducationEnds").val("Actualidad");
                            $("#SecondaryEducationEnds").prop("disabled", true);
                            $("#SecondaryEducationStarts").datepicker("setEndDate", '+0d');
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
                            $("#BroadcastMediumOther").prop("required", true);
                        } else {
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
                }).on("changeDate", function (e) {
                    $("#SecondaryEducationEnds").datepicker("setStartDate", e.date);
                });
                $("#SecondaryEducationEnds").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years",
                    endDate: '+0d'
                }).on("changeDate", function (e) {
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
                }).on("changeDate", function () {
                    $("#SuperiorEducationEnds1").datepicker("setStartDate", e.date);
                });
                $("#SuperiorEducationEnds1").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years"
                }).on("changeDate", function () {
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
                }).on("changeDate", function () {
                    $("#SuperiorEducationEnds2").datepicker("setStartDate", e.date);
                });;
                $("#SuperiorEducationEnds2").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years"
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

    var form = {
        validate: {
            object: $("#validate-form").validate({
                submitHandler: function (e) {
                    mApp.block("#validate-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        $("#btn-validate").remove();
                        //$("#validate-modal").remove();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#validate-form-alert-txt").html(error.responseText);
                        else $("#validate-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#validate-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#validate-modal .modal-content");
                    });
                }
            }),
            init: function () {
                $("input[type=radio][name=Validated]").change(function () {
                    if (this.value == "false") $("#obs-group").removeClass("m--hide");
                    else $("#obs-group").addClass("m--hide");
                });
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

                reader.readAsDataURL(this.files[0]);
            });

            $('#btnCropSave').on('click', function () {
                if (upload.cropper == null) {
                    return false;
                }

                $("#btnCropSave").addLoader();

                var croppedimage = upload.cropper.getCroppedCanvas({ width: imageWidth, height: imageHeight }).toDataURL("image/png");

                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                $("#image-modal").modal("hide");

                $("#imageFile").prop('required', false);
                $("#img-offi-preview").attr("src", croppedimage);
                $("#urlCropImg").val(croppedimage);
                //$("#urlCropImg").valid();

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


    return {
        init: function () {
            init();
            upload.init();
            form.validate.init();
        }
    };
}();

$(function () {
    EditPostulant.init();
});