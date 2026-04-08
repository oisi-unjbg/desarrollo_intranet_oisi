var student_information = (function () {

    var IdStudentInformation = $("#Id").val();
    var UserNameParameter = $("#UserNameParameter").val();
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/ficha-socioeconomica/studentfamily/${UserNameParameter}`
                }
            }
        },
        columns: [
            {
                field: 'name',
                title: 'Nombre',
                width: 200
            },
            {
                field: 'paternalname',
                title: 'Apellido Paterno',
                width: 180
            },
            {
                field: 'maternalname',
                title: 'Apellido Materno',
                width: 180
            },
            {
                field: 'birthday',
                title: 'F.Nacimiento',
                width: 100
            },
            {
                field: 'relationship',
                title: 'Parentesco',
                width: 100
            },
            {
                field: 'civilstatus',
                title: 'Estado Civil',
                width: 100
            },
            {
                field: 'degreeinstruction',
                title: 'Grado de instrucción',
                width: 150
            },
            {
                field: 'certificated',
                title: 'Titulado/Maestria',
                width: 150
            },
            {
                field: 'occupation',
                title: 'Ocupación',
                width: 150
            },
            {
                field: 'workcenter',
                title: 'Centro Laboral Y/o estudios',
                width: 150
            },
            {
                field: 'location',
                title: 'Localidad',
                width: 150
            }
            ,
            {
                field: "options",
                title: "Opciones",
                width: 250,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var tmp = '';
                    tmp += `<button data-id="${row.id}" type="button"  class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit"<span><i class="la la-edit"> </i> </span> Editar </span></span></button>`;
                    tmp += `   <button data-id="${row.id}" type="button" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete"<span><i class="la la-trash"> </i> </span> Eliminar </span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var loadDatatable = function () {

        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }

        datatable = $(".m-datatable").mDatatable(options);

        datatable.on('click', '.btn-delete', function (e) {
            e.preventDefault();
            var Id = $(this).data("id");
            swal({
                title: "¿Está seguro?",
                text: "El familiar del alumno será eliminado permanentemente",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Si, eliminarlo",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/ficha-socioeconomica/eliminar/studentFamily/${Id}`,
                        type: "POST",
                        success: function () {
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                            datatable.reload();
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        }
                    });
                }
            });
        });
        datatable.on('click', '.btn-edit', function (e) {
            e.preventDefault();
            var Id = $(this).data("id");
            $.ajax({
                type: 'GET',
                url: `/ficha-socioeconomica/studentfamily/get/${Id}`,
                success: function (data) {
                    $("#edit_student_family input[name='Name']").val(data.name);
                    $("#edit_student_family input[name='PaternalName']").val(data.paternalname);
                    $("#edit_student_family input[name='MaternalName']").val(data.maternalname);
                    $("#edit_student_family input[name='Birthday']").val(data.birthday);
                    $("#edit_student_family select[name='RelationshipInt']").val(data.relationship).trigger('change');
                    $("#edit_student_family select[name='CivilStatusInt']").val(data.civilstatus).trigger('change');
                    $("#edit_student_family select[name='DegreeInstructionInt']").val(data.degreeinstruction).trigger('change');
                    $("#edit_student_family input[name='Certificated']").val(data.certificated);
                    $("#edit_student_family input[name='Occupation']").val(data.occupation);
                    $("#edit_student_family input[name='WorkCenter']").val(data.workcenter);
                    $("#edit_student_family input[name='Location']").val(data.location);
                    $("#edit_student_family select[id='EditStudentFamilityDepartmentId']").val(data.departmentId).trigger('change');
                    $("#edit_student_family select[id='EditStudentFamilityProvinceId']").val(data.provinceId).trigger('change');
                    $("#edit_student_family select[id='EditStudentFamilityDistrictId']").val(data.districtId);
                    $("#edit_student_family input[name='Community']").val(data.community);
                    $("#edit_student_family input[name='Partiality']").val(data.partiality);
                    $("#edit_student_family input[name='PopulatedCenter']").val(data.populatedCenter);
                    $("#edit_student_family input[name='SecondOccupation']").val(data.secondOccupation);
                    if (data.livingRuralArea) {
                        $("#edit_student_family input[id='EditLivingRuralArea']").attr('checked', true);

                    } else {
                        $("#edit_student_family input[id='EditLivingRuralArea']").attr('checked', false);
                    }


                }
            });
            $("#model_edit_studentfamily").modal('show');



        });



    };

    var modal = function myfunction() {
        $("#btn-view-studentfamily-modal").on('click', function () {
            $("#model_add_studentfamily").modal('show');
            document.getElementById("create_student_family").reset();

        });

    };
    var addStudentFamily = function () {
        $("#create_student_family").validate({
            submitHandler: function (form, event) {
                event.preventDefault();
                $.ajax({
                    type: 'POST',
                    url: ("/ficha-socioeconomica/agregar/studentFamily"),
                    data: $(form).serialize(),
                    success: function () {
                        $("#model_add_studentfamily").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        datatable.reload();
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                    }
                });
            }

        });

    };

    var editStudentFamily = function () {
        $("#edit_student_family").validate({
            submitHandler: function (form, event) {
                event.preventDefault();
                $.ajax({
                    type: 'POST',
                    url: ("/ficha-socioeconomica/editar/studentFamily"),
                    data: $(form).serialize(),
                    success: function (data) {
                        $("#model_edit_studentfamily").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        datatable.reload();
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                    }
                });
            }

        });
    };

    var editStudentFamilyHealth = function () {
        $("#edit_student_family_health").validate({
            submitHandler: function (form, event) {
                event.preventDefault();
                $.ajax({
                    type: 'POST',
                    url: ("/ficha-socioeconomica/editar/studentFamilyHealth"),
                    data: $(form).serialize(),
                    success: function (data) {
                        $("#model_edit_studentfamily_health").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        datatableStudentInformationHealth.reload();
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                    }
                });
            }

        });
    };

    var getDeparmentsOrigin = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get')
        }).done(function (data) {
            $("#originDepartmentId").select2({
                data: data.items
            });
            if (originDepartmentId !== null) {
                $("#originDepartmentId").val(originDepartmentId).trigger('change');
                originDepartmentId = null;
            }
        });
    };
    var getProvincesOrigin = function () {
        $("#originDepartmentId").on('change', function () {

            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get')
            }).done(function (data) {
                $("#originProvinceId").empty();
                $("#originProvinceId").select2({
                    data: data.items
                });
                if (originProvinceId !== null) {
                    $("#originProvinceId").val(originProvinceId).trigger('change');
                    originProvinceId = null;
                } else {
                    $("#originProvinceId").val($("#originProvinceId").val()).trigger('change');
                }
                $('#m_form').valid();
            });

        });
    };
    var getDistrictsOrigin = function () {
        $("#originProvinceId").on('change', function () {

            var Id = $(this).val();
            var IdDepartamentOrigin = $("#originDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + IdDepartamentOrigin + '/provincias/' + Id + '/distritos/get')
            }).done(function (data) {
                $("#originDistrictId").empty();
                $("#originDistrictId").select2({
                    data: data.items
                });
                if (originDistrictId !== null) {
                    $("#originDistrictId").val(originDistrictId).trigger('change');
                    originDistrictId = null;
                }
                $('#m_form').valid();
            });
        });
    };

    var getDeparmentsCurrent = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get')
        }).done(function (data) {
            $("#currentDepartmentId").select2({
                data: data.items
            });
            if (currentDepartmentId !== null) {
                $("#currentDepartmentId").val(currentDepartmentId).trigger('change');
                currentDepartmentId = null;
            }
        });

    };
    var getProvincesCurrent = function () {
        $("#currentDepartmentId").on('change', function () {

            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get')
            }).done(function (data) {
                $("#currentProvinceId").empty();
                $("#currentProvinceId").select2({
                    data: data.items
                });
                if (currentProvinceId !== null) {
                    $("#currentProvinceId").val(currentProvinceId).trigger('change');
                    currentProvinceId = null;
                }
                else {
                    $("#currentProvinceId").val($("#currentProvinceId").val()).trigger('change');
                }
                $('#m_form').valid();
            });
        });
    };
    var getDistrictsCurrent = function () {
        $("#currentProvinceId").on('change', function () {

            var Id = $(this).val();
            var IdDepartamentoCurrent = $("#currentDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + IdDepartamentoCurrent + '/provincias/' + Id + '/distritos/get')
            }).done(function (data) {
                $("#currentDistrictId").empty();
                $("#currentDistrictId").select2({
                    data: data.items
                });
                if (currentDistrictId !== null) {
                    $("#currentDistrictId").val(currentDistrictId).trigger('change');
                    currentDistrictId = null;
                }
                $('#m_form').valid();
            });

        });
    };


    var getPlaceOriginDeparments = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get')
        }).done(function (data) {
            $("#placeOriginDepartmentId").select2({
                data: data.items
            });
            if (placeOriginDepartmentId !== null) {
                $("#placeOriginDepartmentId").val(placeOriginDepartmentId).trigger('change');
                placeOriginDepartmentId = null;
            }
        });

    };
    var getPlaceOriginProvinces = function () {
        $("#placeOriginDepartmentId").on('change', function () {

            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get')
            }).done(function (data) {
                $("#placeOriginProvinceId").empty();
                $("#placeOriginProvinceId").select2({
                    data: data.items
                });
                if (placeOriginProvinceId !== null) {
                    $("#placeOriginProvinceId").val(placeOriginProvinceId).trigger('change');
                    placeOriginProvinceId = null;
                }
                else {
                    $("#placeOriginProvinceId").val($("#placeOriginProvinceId").val()).trigger('change');
                }
                $('#m_form').valid();
            });
        });
    };
    var getPlaceOriginDistricts = function () {
        $("#placeOriginProvinceId").on('change', function () {

            var Id = $(this).val();
            var placeOriginDepartmentId = $("#placeOriginDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + placeOriginDepartmentId + '/provincias/' + Id + '/distritos/get')
            }).done(function (data) {
                $("#placeOriginDistrictId").empty();
                $("#placeOriginDistrictId").select2({
                    data: data.items
                });
                if (placeOriginDistrictId !== null) {
                    $("#placeOriginDistrictId").val(placeOriginDistrictId).trigger('change');
                    placeOriginDistrictId = null;
                }
                $('#m_form').valid();
            });

        });
    };


    var getStudentFamilyDeparments = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get')
        }).done(function (data) {
            $("#AddStudentFamilityDepartmentId").select2({
                data: data.items
            });

        });
        $("#AddStudentFamilityDepartmentId").val($("#AddStudentFamilityDepartmentId").val()).trigger('change');

    };
    var getStudentFamilyProvinces = function () {
        $("#AddStudentFamilityDepartmentId").on('change', function () {

            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get')
            }).done(function (data) {
                $("#AddStudentFamilityProvinceId").empty();
                $("#AddStudentFamilityProvinceId").select2({
                    data: data.items
                });
                //if (placeOriginProvinceId !== null) {
                //    $("#placeOriginProvinceId").val(placeOriginProvinceId).trigger('change');
                //    placeOriginProvinceId = null;
                //}
                //else {
                //    $("#placeOriginProvinceId").val($("#placeOriginProvinceId").val()).trigger('change');
                //}
                //$('#m_form').valid();
                $("#AddStudentFamilityProvinceId").val($("#AddStudentFamilityProvinceId").val()).trigger('change');
            });

        });
    };
    var getStudentFamilyDistricts = function () {
        $("#AddStudentFamilityProvinceId").on('change', function () {

            var Id = $(this).val();
            var studyFamilyDepartmentId = $("#AddStudentFamilityDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + studyFamilyDepartmentId + '/provincias/' + Id + '/distritos/get')
            }).done(function (data) {
                $("#AddStudentFamilityDistrictId").empty();
                $("#AddStudentFamilityDistrictId").select2({
                    data: data.items
                });
                //if (placeOriginDistrictId !== null) {
                //    $("#placeOriginDistrictId").val(placeOriginDistrictId).trigger('change');
                //    placeOriginDistrictId = null;
                //}
                //$('#m_form').valid();
            });

        });
    };


    var getStudentFamilyEditDeparments = function () {
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get')
        }).done(function (data) {
            $("#EditStudentFamilityDepartmentId").select2({
                data: data.items
            });

        });
        $("#EditStudentFamilityDepartmentId").val($("#EditStudentFamilityDepartmentId").val()).trigger('change');

    };
    var getStudentFamilyEditProvinces = function () {
        $("#EditStudentFamilityDepartmentId").on('change', function () {

            var Id = $(this).val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + Id + '/provincias/get')
            }).done(function (data) {
                $("#EditStudentFamilityProvinceId").empty();
                $("#EditStudentFamilityProvinceId").select2({
                    data: data.items
                });
                //if (placeOriginProvinceId !== null) {
                //    $("#placeOriginProvinceId").val(placeOriginProvinceId).trigger('change');
                //    placeOriginProvinceId = null;
                //}
                //else {
                //    $("#placeOriginProvinceId").val($("#placeOriginProvinceId").val()).trigger('change');
                //}
                //$('#m_form').valid();
                $("#EditStudentFamilityProvinceId").val($("#EditStudentFamilityProvinceId").val()).trigger('change');
            });

        });
    };
    var getStudentFamilyEditDistricts = function () {
        $("#EditStudentFamilityProvinceId").on('change', function () {

            var Id = $(this).val();
            var studyFamilyDepartmentId = $("#EditStudentFamilityDepartmentId").val();
            $.ajax({
                type: 'GET',
                url: ('/departamentos/' + studyFamilyDepartmentId + '/provincias/' + Id + '/distritos/get')
            }).done(function (data) {
                $("#EditStudentFamilityDistrictId").empty();
                $("#EditStudentFamilityDistrictId").select2({
                    data: data.items
                });
                //if (placeOriginDistrictId !== null) {
                //    $("#placeOriginDistrictId").val(placeOriginDistrictId).trigger('change');
                //    placeOriginDistrictId = null;
                //}
                //$('#m_form').valid();
            });

        });
    };



    var InitSelect2Origin = function () {
        $.when(getDeparmentsOrigin()).done(function () {
            getProvincesOrigin();
            getDistrictsOrigin();
        });
    };

    var InitSelect2Current = function () {
        $.when(getDeparmentsCurrent()).done(function () {
            getProvincesCurrent();
            getDistrictsCurrent();
        });
    };

    var InitSelect2PlaceOrigin = function () {
        $.when(getPlaceOriginDeparments()).done(function () {
            getPlaceOriginProvinces();
            getPlaceOriginDistricts();
        });
    };

    var InitSelect2StudentFamily = function () {
        getStudentFamilyDeparments();
        getStudentFamilyProvinces();
        getStudentFamilyDistricts();

    };

    var InitSelect2EditStudentFamily = function () {
        getStudentFamilyEditDeparments();
        getStudentFamilyEditProvinces();
        getStudentFamilyEditDistricts();

    };

    var Disables = function () {


        $("#IsSick").on('change', function () {
            if (parseInt($(this).val(), 10) === 0) {
                $("#TypeParentIllness").prop("disabled", true);
            }
            else {
                $("#TypeParentIllness").prop("disabled", false);
            }

        });

        $("#HaveInsurance").on('change', function () {
            if (parseInt($(this).val(), 10) === 0) {
                $("#InsuranceDescription ").prop("disabled", true);
            }
            else {
                $("#InsuranceDescription ").prop("disabled", false);
            }

        });

        $("#TypeInsurance").on('change', function () {
            if ($(this).val() === 4) {
                $("#OtherInsurance").prop("disabled", false);

            }
            else {
                $("#OtherInsurance").prop("disabled", true);
            }
        });


    };
    var datepicker = function () {
        $(".Birthday").datepicker({
            format: _app.constants.formats.datepicker
        });
    };

    var extensions = function () {
        $("#form_datos_personales input[name='PhoneNumber']").keypress(function (event) {
            if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                event.preventDefault();
            }
        }).on('paste', function (event) {
            event.preventDefault();
        });
        $("#form_datos_personales input[name='PhoneNumber']").attr("maxlength", "9");

        $("#Birthdate").datepicker().on("change", function () {
            var currentDate = new Date().getUTCFullYear();
            var birthday = $("#Birthdate").val();
            var birthdayYear = parseInt(birthday.substr(birthday.length - 4), 10);
            if (!isNaN(currentDate - birthdayYear)) {
                $("#Age").val((currentDate - birthdayYear).toString());
            } else {
                $("#Age").val("");
            }
        });

        $("#Birthdate").doneTyping(function () {
            var currentDate = new Date().getUTCFullYear();
            var birthday = $("#Birthdate").val();
            var birthdayYear = parseInt(birthday.substr(birthday.length - 4), 10);
            if (!isNaN(currentDate - birthdayYear)) {
                $("#Age").val((currentDate - birthdayYear).toString());
            } else {
                $("#Age").val("");
            }

        });

        $("#btn-duplicate").on('click', function () {
            $("#tenencia2").val($("#tenencia").val()).trigger('change');
            $("#zona2").val($("#zona").val()).trigger('change');
            $("#tipovivienda2").val($("#tipovivienda").val()).trigger('change');
            $("#estructura2").val($("#estructura").val()).trigger('change');
            $("#otravivienda2").val($("#otravivienda").val());
            $("#NumberFloors2").val($("#NumberFloors").val());
            $("#NumberRooms2").val($("#NumberRooms").val());
            $("#NumberKitchen2").val($("#NumberKitchen").val());
            $("#NumberBathroom2").val($("#NumberBathroom").val());
            $("#NumberLivingRoom2").val($("#NumberLivingRoom").val());
            $("#NumberDinningRoom2").val($("#NumberDinningRoom").val());
            if ($("#sagua").is(':checked')) {
                $("#sagua2").attr('checked', true);
            } else {
                $("#sagua2").attr('checked', false);
            }
            if ($("#sdesague").is(':checked')) {
                $("#sdesague2").attr('checked', true);
            } else {
                $("#sdesague2").attr('checked', false);
            }
            if ($("#stelefono").is(':checked')) {
                $("#stelefono2").attr('checked', true);
            } else {
                $("#stelefono2").attr('checked', false);
            }

            if ($("#light").is(':checked')) {
                $("#light2").attr('checked', true);
            } else {
                $("#light2").attr('checked', false);
            }

            if ($("#sinternet").is(':checked')) {
                $("#sinternet2").attr('checked', true);
            } else {
                $("#sinternet2").attr('checked', false);
            }


            if ($("#TV").is(':checked')) {
                $("#TV2").attr('checked', true);
            } else {
                $("#TV2").attr('checked', false);
            }

            if ($("#HasPhone").is(':checked')) {
                $("#HasPhone2").attr('checked', true);
            } else {
                $("#HasPhone2").attr('checked', false);
            }

            if ($("#Radio").is(':checked')) {
                $("#Radio2").attr('checked', true);
            } else {
                $("#Radio2").attr('checked', false);
            }


            if ($("#Stereo").is(':checked')) {
                $("#Stereo2").attr('checked', true);
            } else {
                $("#Stereo2").attr('checked', false);
            }

            if ($("#Iron").is(':checked')) {
                $("#Iron2").attr('checked', true);
            } else {
                $("#Iron2").attr('checked', false);
            }


            if ($("#EquipPhone").is(':checked')) {
                $("#EquipPhone2").attr('checked', true);
            } else {
                $("#EquipPhone2").attr('checked', false);
            }

            if ($("#Laptop").is(':checked')) {
                $("#Laptop2").attr('checked', true);
            } else {
                $("#Laptop2").attr('checked', false);
            }


            if ($("#Closet").is(':checked')) {
                $("#Closet2").attr('checked', true);
            } else {
                $("#Closet2").attr('checked', false);
            }

            if ($("#Fridge").is(':checked')) {
                $("#Fridge2").attr('checked', true);
            } else {
                $("#Fridge2").attr('checked', false);
            }

            if ($("#PersonalLibrary").is(':checked')) {
                $("#PersonalLibrary2").attr('checked', true);
            } else {
                $("#PersonalLibrary2").attr('checked', false);
            }

            if ($("#EquipComputer").is(':checked')) {
                $("#EquipComputer2").attr('checked', true);
            } else {
                $("#EquipComputer2").attr('checked', false);
            }



        });


        //$("#currentDepartmentId").on('change', function () {
        //    var current = $(this).val();
        //    if (current !== null || current !== undefined) {
        //        $(this).attr('aria-invalid', 'false');
        //        $(this).parentElement.removeClass("has-danger");
        //    }

        //});
        //$('#currentDistrictId').on('change', function () {
        //    $("#m_form").valid();
        //});

        //$('#originDistrictId').on('change', function () {
        //    $("#m_form").valid();
        //});        


        $("#PrincipalPerson").on('change', function () {
            var currentValue = $(this).val();
            currentValue = parseInt(currentValue, 10);
            if (currentValue === 0) {
                //$("#FatherMother").hide();
                $("#IsMother").show();
                $("#IsFather").show();
            } else if (currentValue === 1) {
                //$("#FatherMother").show();
                $("#IsMother").hide();
                $("#IsFather").show();
            } else if (currentValue === 2) {
                //$("#FatherMother").show();
                $("#IsFather").hide();
                $("#IsMother").show();
            } else {
                //$("#FatherMother").show();
                $("#IsMother").hide();
                $("#IsFather").show();
            }
        });

        $('.amt').keyup(function () {
            var importe_total = 0;
            $(".amt").each(
                function (index, value) {
                    if ($.isNumeric($(this).val())) {
                        importe_total = importe_total + eval($(this).val());
                    }
                }
            );
            $("#TotalRemuneration").val(importe_total);

        });

        $('input[id=AuthorizeCheck]').on('change', function () {
            var currentValue = $(this)[0].checked;
            if (currentValue === true) {
                $(".authorize").prop("disabled", false);
            } else {
                $(".authorize").prop("disabled", true);
            }
        });

        $("#DSectorFatherTutor").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#DWorkConditionFatherTutor").val(), 10) !== 0 || parseInt($("#DBusyFatherTutor").val(), 10) !== 0 || $("#DEspecificActivityFatherTutor").val() !== "") {
                $("#ISectorFatherTutor").prop("disabled", true);
                $("#IWorkConditionFatherTutor").prop("disabled", true);
                $("#IEspecificActivityFatherTutor").prop("disabled", true);
            } else {
                $("#ISectorFatherTutor").prop("disabled", false);
                $("#IWorkConditionFatherTutor").prop("disabled", false);
                $("#IEspecificActivityFatherTutor").prop("disabled", false);
            }

        });

        $("#DWorkConditionFatherTutor").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#DSectorFatherTutor").val(), 10) !== 0 || parseInt($("#DBusyFatherTutor").val(), 10) || 0 || $("#DEspecificActivityFatherTutor").val() !== "") {
                $("#ISectorFatherTutor").prop("disabled", true);
                $("#IWorkConditionFatherTutor").prop("disabled", true);
                $("#IEspecificActivityFatherTutor").prop("disabled", true);
            } else {
                $("#ISectorFatherTutor").prop("disabled", false);
                $("#IWorkConditionFatherTutor").prop("disabled", false);
                $("#IEspecificActivityFatherTutor").prop("disabled", false);
            }
        });

        $("#DBusyFatherTutor").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#DSectorFatherTutor").val(), 10) !== 0 && parseInt($("#DWorkConditionFatherTutor").val(), 10) !== 0 || $("#DEspecificActivityFatherTutor").val() !== "") {
                $("#ISectorFatherTutor").prop("disabled", true);
                $("#IWorkConditionFatherTutor").prop("disabled", true);
                $("#IEspecificActivityFatherTutor").prop("disabled", true);
            } else {
                $("#ISectorFatherTutor").prop("disabled", false);
                $("#IWorkConditionFatherTutor").prop("disabled", false);
                $("#IEspecificActivityFatherTutor").prop("disabled", false);
            }
        });

        $("#DEspecificActivityFatherTutor").on('keyup', function () {
            if ($(this).val() !== "" || parseInt($("#DSectorFatherTutor").val(), 10) !== 0 || parseInt($("#DWorkConditionFatherTutor").val(), 10) !== 0 || parseInt($("#DBusyFatherTutor").val(), 10) !== 0) {
                $("#ISectorFatherTutor").prop("disabled", true);
                $("#IWorkConditionFatherTutor").prop("disabled", true);
                $("#IEspecificActivityFatherTutor").prop("disabled", true);
            } else {
                $("#ISectorFatherTutor").prop("disabled", false);
                $("#IWorkConditionFatherTutor").prop("disabled", false);
                $("#IEspecificActivityFatherTutor").prop("disabled", false);
            }
        });

        $("#ISectorFatherTutor").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#IWorkConditionFatherTutor").val(), 10) !== 0 || $("#IEspecificActivityFatherTutor").val() !== "") {
                $("#DSectorFatherTutor").prop("disabled", true);
                $("#DWorkConditionFatherTutor").prop("disabled", true);
                $("#DBusyFatherTutor").prop("disabled", true);
                $("#DEspecificActivityFatherTutor").prop("disabled", true);

            } else {
                $("#DSectorFatherTutor").prop("disabled", false);
                $("#DWorkConditionFatherTutor").prop("disabled", false);
                $("#DBusyFatherTutor").prop("disabled", false);
                $("#DEspecificActivityFatherTutor").prop("disabled", false);
            }

        });


        $("#IWorkConditionFatherTutor").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#ISectorFatherTutor").val(), 10) !== 0 || $("#IEspecificActivityFatherTutor").val() !== "") {
                $("#DSectorFatherTutor").prop("disabled", true);
                $("#DWorkConditionFatherTutor").prop("disabled", true);
                $("#DBusyFatherTutor").prop("disabled", true);
                $("#DEspecificActivityFatherTutor").prop("disabled", true);

            } else {
                $("#DSectorFatherTutor").prop("disabled", false);
                $("#DWorkConditionFatherTutor").prop("disabled", false);
                $("#DBusyFatherTutor").prop("disabled", false);
                $("#DEspecificActivityFatherTutor").prop("disabled", false);
            }

        });

        $("#IEspecificActivityFatherTutor").on('keyup', function () {
            if ($(this).val() !== "" || parseInt($("#ISectorFatherTutor").val(), 10) !== 0 || parseInt($("#IWorkConditionFatherTutor").val(), 10) !== 0) {
                $("#DSectorFatherTutor").prop("disabled", true);
                $("#DWorkConditionFatherTutor").prop("disabled", true);
                $("#DBusyFatherTutor").prop("disabled", true);
                $("#DEspecificActivityFatherTutor").prop("disabled", true);
            } else {
                $("#DSectorFatherTutor").prop("disabled", true);
                $("#DWorkConditionFatherTutor").prop("disabled", true);
                $("#DBusyFatherTutor").prop("disabled", true);
                $("#DEspecificActivityFatherTutor").prop("disabled", true);
            }
        });






        $("#DSectorMother").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#DWorkConditionMother").val(), 10) !== 0 || parseInt($("#DBusyMother").val(), 10) !== 0 || $("#DEspecificActivityMother").val() !== "") {
                $("#ISectorMother").prop("disabled", true);
                $("#IWorkConditionMother").prop("disabled", true);
                $("#IEspecificActivityMother").prop("disabled", true);
            } else {
                $("#ISectorMother").prop("disabled", false);
                $("#IWorkConditionMother").prop("disabled", false);
                $("#IEspecificActivityMother").prop("disabled", false);
            }

        });

        $("#DWorkConditionMother").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#DSectorMother").val(), 10) !== 0 || parseInt($("#DBusyMother").val(), 10) || 0 || $("#DEspecificActivityMother").val() !== "") {
                $("#ISectorMother").prop("disabled", true);
                $("#IWorkConditionMother").prop("disabled", true);
                $("#IEspecificActivityMother").prop("disabled", true);
            } else {
                $("#ISectorMother").prop("disabled", false);
                $("#IWorkConditionMother").prop("disabled", false);
                $("#IEspecificActivityMother").prop("disabled", false);
            }
        });

        $("#DBusyMother").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#DSectorMother").val(), 10) !== 0 && parseInt($("#DWorkConditionMother").val(), 10) !== 0 || $("#DEspecificActivityMother").val() !== "") {
                $("#ISectorMother").prop("disabled", true);
                $("#IWorkConditionMother").prop("disabled", true);
                $("#IEspecificActivityMother").prop("disabled", true);
            } else {
                $("#ISectorMother").prop("disabled", false);
                $("#IWorkConditionMother").prop("disabled", false);
                $("#IEspecificActivityMother").prop("disabled", false);
            }
        });

        $("#DEspecificActivityMother").on('keyup', function () {
            if ($(this).val() !== "" || parseInt($("#DSectorMother").val(), 10) !== 0 || parseInt($("#DWorkConditionMother").val(), 10) !== 0 || parseInt($("#DBusyMother").val(), 10) !== 0) {
                $("#ISectorMother").prop("disabled", true);
                $("#IWorkConditionMother").prop("disabled", true);
                $("#IEspecificActivityMother").prop("disabled", true);
            } else {
                $("#ISectorMother").prop("disabled", false);
                $("#IWorkConditionMother").prop("disabled", false);
                $("#IEspecificActivityMother").prop("disabled", false);
            }
        });


        $("#ISectorMother").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#IWorkConditionMother").val(), 10) !== 0 || $("#IEspecificActivityMother").val() !== "") {
                $("#DSectorMother").prop("disabled", true);
                $("#DWorkConditionMother").prop("disabled", true);
                $("#DBusyMother").prop("disabled", true);
                $("#DEspecificActivityMother").prop("disabled", true);

            } else {
                $("#DSectorMother").prop("disabled", false);
                $("#DWorkConditionMother").prop("disabled", false);
                $("#DBusyMother").prop("disabled", false);
                $("#DEspecificActivityMother").prop("disabled", false);
            }

        });


        $("#IWorkConditionMother").on('change', function () {
            if (parseInt($(this).val(), 10) !== 0 || parseInt($("#ISectorMother").val(), 10) !== 0 || $("#IEspecificActivityMother").val() !== "") {
                $("#DSectorMother").prop("disabled", true);
                $("#DWorkConditionMother").prop("disabled", true);
                $("#DBusyMother").prop("disabled", true);
                $("#DEspecificActivityMother").prop("disabled", true);

            } else {
                $("#DSectorMother").prop("disabled", false);
                $("#DWorkConditionMother").prop("disabled", false);
                $("#DBusyMother").prop("disabled", false);
                $("#DEspecificActivityMother").prop("disabled", false);
            }

        });

        $("#IEspecificActivityMother").on('keyup', function () {
            if ($(this).val() !== "" || parseInt($("#ISectorMother").val(), 10) !== 0 || parseInt($("#IWorkConditionMother").val(), 10) !== 0) {
                $("#DSectorMother").prop("disabled", true);
                $("#DWorkConditionMother").prop("disabled", true);
                $("#DBusyMother").prop("disabled", true);
                $("#DEspecificActivityMother").prop("disabled", true);
            } else {
                $("#DSectorMother").prop("disabled", true);
                $("#DWorkConditionMother").prop("disabled", true);
                $("#DBusyMother").prop("disabled", true);
                $("#DEspecificActivityMother").prop("disabled", true);
            }
        });

        $("#btn-view-studentfamily-modal").on('click', function (e) {
            $("#model_add_studentfamily").modal('show');
        });



    };
    var select2initall = function () {
        $("#currentDistrictId").val(currentDistrictId2).trigger('change');
        $("#currentProvinceId").val(currentProvinceId2).trigger('change');
        $("#currentDepartmentId").val(currentDepartmentId2).trigger('change');

        $("#originDistrictId").val(originDistrictId2).trigger('change');
        $("#originProvinceId").val(originProvinceId2).trigger('change');
        $("#originDepartmentId").val(originDepartmentId2).trigger('change');

        $("#placeOriginDepartmentId").val(placeOriginDepartmentId2).trigger('change');
        $("#placeOriginProvinceId").val(placeOriginProvinceId2).trigger('change');
        $("#placeOriginDistrictId").val(placeOriginDistrictId2).trigger('change');
    };
    return {
        init: function () {

            InitSelect2Origin();
            InitSelect2Current();
            InitSelect2PlaceOrigin();
            InitSelect2StudentFamily();
            InitSelect2EditStudentFamily();
            Disables();
            datepicker();
            extensions();
            loadDatatable();
            modal();
            addStudentFamily();
            editStudentFamily();
            //loadDatatableStudentHealth();
            editStudentFamilyHealth();
            setTimeout(
                function () {
                    //do something special
                    select2initall();
                }, 2000);
        }
    };

})();

$(function () {
    student_information.init();
    //StudentFamilyTable.init();
    $("#IsSick").trigger('change');
    $("#HaveInsurance").trigger('change');
    $("#PrincipalPerson").trigger('change');
});