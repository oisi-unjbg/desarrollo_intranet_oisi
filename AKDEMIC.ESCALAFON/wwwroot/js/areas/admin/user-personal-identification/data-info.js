var userForm = function () {

    var switchInput = {
        init: function () {
            this.hasConcytec.init();
            this.hasRenacyt.init();
        },
        hasRenacyt: {
            init: function () {
                this.events();
            },
            events: function () {
                $('#HasRenacyt').change(function () {
                    if ($(this).is(':checked')) {
                        $("#RenacytContainer").css("display", "block");
                    } else {
                        $("#RenacytContainer").css("display", "none");
                    }
                });
            }
        },
        hasConcytec: {
            init: function () {
                this.events();
            },
            events: function () {
                $('#HasConcytec').change(function () {
                    if ($(this).is(':checked')) {
                        $("#ConcytecContainer").css("display", "block");
                    } else {
                        $("#ConcytecContainer").css("display", "none");
                    }
                });
            }
        }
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

    var modal = {
        init : function(){
            this.afp.events();
            this.retirementSystem.init();
        },
        afp: {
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
                            modal.afp.create.clear();
                            modal.afp.create.update(parseInt($("#Type").val()));

                            modal.retirementSystem.object.modal("toggle");

                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                        });
                    }
                }),
                show: function (type) {

                    modal.retirementSystem.object.modal("hide");

                    $("#btnSave").removeLoader();
                    switch (type) {
                        case 1:
                            $("#exampleModalLabel").text("Agregar Afiliadora");
                            $("#labelName").text("Nombre de Afiliadora: ");
                            break;
                    }
                    $("#Type").val(type);
                    $("#addModal").modal("toggle");
                },
                update: function (type) {
                    switch (type) {
                        case 1:
                            $("#PrivateManagementPensionFundId").empty();
                            $("#PrivateManagementPensionFundId").html(`<option value="0" selected disabled>Seleccione una Afiliadora</option>`);
                            select2.privateManagementPensionFund.load();
                            break;
                    }
                },
                clear: function () {
                    modal.afp.create.object.resetForm();
                }
            },
            events: function () {
                $("#btnPrivateManagementPensionFundAdd").on("click", function () {
                    modal.afp.create.show(1);
                });

                $("#btn_cancel_managementtype").on("click", function () {
                    modal.retirementSystem.object.modal("show");
                })
            }
        },
        bank: {
            create: {
                object: $("#add-bank-form-modal").validate({
                    submitHandler: function (form, e) {
                        $("#btnSaveBank").addLoader();
                        e.preventDefault();
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: $(form).serialize()
                        }).done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            modal.bank.create.clear();
                            modal.bank.create.update();
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                        });
                    }
                }),
                show: function () {
                    $("#btnSaveBank").removeLoader();
                    $("#bankModal").modal("toggle");
                },
                update: function () {
                    $(".select2-bankAccounts").empty();
                    $(".select2-bankAccounts").html(`<option value="0" selected disabled>Seleccione un Banco</option>`);
                    select2.banks.load();
                },
                clear: function () {
                    modal.bank.create.object.resetForm();
                }
            },
            events: function () {
                $(".add-bank").on("click", function () {
                    modal.bank.create.show();
                });
            }
        },
        retirementSystem: {
            object: $("#modal_retirement_system"),
            form: {
                object: $("#form_retirement_system").validate({
                    rules: {
                        RetirementSystem: {
                            required: true
                        },
                        JoiningDate: {
                            required :true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        modal.retirementSystem.object.find("button[type='submit']").addLoader();
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: $(form).serialize()
                        }).done(function () {
                            modal.retirementSystem.object.modal("hide");
                            modal.retirementSystem.clear();
                            toastr.success(_app.constants.toastr.message.success, _app.constants.toastr.title.success);
                            datatable.retirementSystemHistory.reload();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }).always(function () {
                            modal.retirementSystem.object.find("button[type='submit']").removeLoader();
                        });
                    }
                }),
            },
            create: {
                show: function () {
                    modal.retirementSystem.clear();
                    modal.retirementSystem.object.find(".modal-title").text("Agregar Sistema de Pensiones");
                    var urlAction = `/admin/usuarios/identificacion-personal/ficha-datos/${$(Id).val()}/sistema-retiro/agregar`;
                    $("#form_retirement_system").attr("action", urlAction);
                    $("#retirementSystemStatusContainer").css("display", "none");
                    modal.retirementSystem.object.modal("show");
                },
            },
            edit: {
                show: function (id) {
                    modal.retirementSystem.object.find(".modal-title").text("Editar Sistema de Pensiones");
                    var urlAction = `/admin/usuarios/identificacion-personal/ficha-datos/${$(Id).val()}/sistema-retiro/actualizar`;
                    $("#form_retirement_system").attr("action", urlAction);
                    modal.retirementSystem.edit.getData(id);
                    modal.retirementSystem.object.modal("show");
                },
                getData: function (id) {
                    modal.retirementSystem.object.find(":input").attr("disabled", true);
                    $.ajax({
                        url: `/admin/usuarios/identificacion-personal/ficha-datos/${$(Id).val()}/sistema-retiro/get/${id}`,
                        type:"GET"
                    })
                        .done(function (e) {
                            modal.retirementSystem.object.find("[name='Id']").val(e.id);
                            modal.retirementSystem.object.find("[name='RetirementSystem']").val(e.retirementSystem).trigger("change");
                            modal.retirementSystem.object.find("[name='JoiningDate']").val(e.joiningDate);
                            modal.retirementSystem.object.find("[name='LeavingDate']").val(e.leavingDate);
                            modal.retirementSystem.object.find("[name='PrivateManagementPensionFundId']").val(e.privateManagementPensionFundId).trigger("change");
                            modal.retirementSystem.object.find("[name='AfpUserCode']").val(e.afpUserCode);
                            $("#retirementSystemStatusContainer").css("display", "block");
                            modal.retirementSystem.object.find("[name='Active']").val(e.active.toString()).trigger("change");
                            modal.retirementSystem.object.find(":input").attr("disabled", false);
                        })
                        .fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        })
                }
            },
            clear: function () {
                modal.retirementSystem.object.find("[name='RetirementSystem']").prop("selectedIndex", 0).trigger("change");
                modal.retirementSystem.form.object.resetForm();
            },
            events: function () {
                $("#add_retirement_system").on("click", function () {
                    modal.retirementSystem.create.show();
                });
            },
            init: function () {
                $("#form_retirement_system").find("[name='UserId']").val($("#Id").val());
                modal.retirementSystem.events();
            }
        }
    };

    var beforeStartDate = "";
    var beforeEndDate = "";

    var LaborInformationId = $("#laborInformationViewId").val();

    var banksData = {};

    var select2 = {
        init: function () {
            this.country.init();
            this.departments.init();
            this.provinces.init();
            this.districts.init();
            this.bloodType.init();
            this.drivingLicenseCategory.init();
            this.discapacityCarnetType.init();
            this.residenceType.init();
            this.dependencies.init();
            this.retirementSystem.init();
            this.privateManagementPensionFund.init();
            this.laborRegime.init();
            this.laborCondition.init();
            this.laborCategory.init();
            this.teacherDedication.init();
            this.faculties.init();
            this.careers.init();
            this.laborType.init();
            this.academicDepartment.init();
            this.positionClassification.init();
            this.capPosition.init();
            this.managementPosition.init();
            this.campus.init();
            this.building.init();
            this.civilStatus.init();
            this.banks.init();
        },
        banks: {
            init: function () {
                this.getData();
                //No se inicializa
            },
            load: function () {
                $.ajax({
                    url: ("/bancos/get").proto().parseURL()
                }).done(function (result) {
                    $(".select2-bankAccounts").select2({
                        data: result
                    });
                });
            },
            getData: function () {
                $.ajax({
                    url: ("/bancos/get").proto().parseURL()
                }).done(function (result) {                    
                    banksData = result;
                });
            }
        },
        country: {
            init: function () {
                this.events();
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/paises/get").proto().parseURL()
                }).done(function (result) {
                    $("#BirthCountryCode").select2({
                        data: result.items,
                        templateResult: formatCountry,
                        templateSelection: formatCountry
                    });
                    $("#ResidenceCountryCode").select2({
                        data: result.items,
                        templateResult: formatCountry,
                        templateSelection: formatCountry
                    });
                    //Si le hemos enviado un pais por defecto trigger el select2
                    if ($("#BirthCountryCodeDefault").val() !== "" && $("#BirthCountryCodeDefault").val() !== _app.constants.guid.empty) {
                        $("#BirthCountryCode").val($("#BirthCountryCodeDefault").val()).trigger("change",[true]);
                    }
                    //Si le hemos enviado un pais por defecto trigger el select2
                    if ($("#ResidenceCountryCodeDefault").val() !== "" && $("#ResidenceCountryCodeDefault").val() !== _app.constants.guid.empty) {
                        $("#ResidenceCountryCode").val($("#ResidenceCountryCodeDefault").val()).trigger("change", [true]);
                    }

                });
            },
            events: function () {
                $("#BirthCountryCode").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por codigo , estamos inicializando
                    if (typeof state != 'undefined' && state) {
                        select2.departments.birth.load(state);
                        return false;
                    }
                    //Si estado es falso , cambio por UI
                    select2.departments.birth.load(state);
                });

                $("#ResidenceCountryCode").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por codigo
                    if (typeof state != 'undefined' && state) {
                        select2.departments.residence.load(state);
                        return false;
                    }
                    //Si estado es falso , cambio por UI
                    select2.departments.residence.load(state);
                });

            }
        },
        departments: {
            init: function () {
                this.birth.init();               
                this.residence.init();
            },
            birth: {
                init: function () {
                    $("#BirthDepartmentId").select2();
                    $("#BirthDepartmentId").prop("disabled", true);
                    this.events();
                },
                reset: function(){
                    $("#BirthDepartmentId").empty();
                    $("#BirthDepartmentId").html(`<option value="0" selected disabled>Seleccione un Departamento</option>`);
                    $("#BirthDepartmentId").prop("disabled", true);
                    select2.provinces.birth.reset();
                },
                load: function (state) {
                    this.reset();
                    $.ajax({
                        url: ("/departamentos/get").proto().parseURL(),
                        data: {
                            countryCode: $("#BirthCountryCode").val()
                        }
                    }).done(function (result) {
                        $("#BirthDepartmentId").select2({
                            data: result.items
                        });

                        if (state) {
                            //Si le hemos enviado un departameto por defecto trigger el select2
                            if ($("#BirthDepartmentIdDefault").val() !== "" && $("#BirthDepartmentIdDefault").val() !== _app.constants.guid.empty) {
                                $("#BirthDepartmentId").val($("#BirthDepartmentIdDefault").val()).trigger("change", [true]);
                            }
                        }

                        $("#BirthDepartmentId").prop("disabled", false);
                    });
                },
                events: function () {
                    $("#BirthDepartmentId").on("change", function (e, state) {
                        //Si estado es True , estamos haciendo el cambio por codigo
                        if (typeof state != 'undefined' && state) {
                            select2.provinces.birth.load(state);
                            return false;
                        }
                        //Si estado es falso , cambio por UI
                        select2.provinces.birth.load(state);
                    });
                }
            },
            residence: {
                init: function () {
                    $("#ResidenceDepartmentId").select2();
                    $("#ResidenceDepartmentId").prop("disabled", true);
                    this.events();
                },
                reset: function () {
                    $("#ResidenceDepartmentId").empty();
                    $("#ResidenceDepartmentId").html(`<option value="0" selected disabled>Seleccione un Departamento</option>`);
                    $("#ResidenceDepartmentId").prop("disabled", true);
                    select2.provinces.residence.reset();
                },
                load: function (state) {
                    this.reset();
                    $.ajax({
                        url: ("/departamentos/get").proto().parseURL(),
                        data: {
                            countryCode: $("#ResidenceCountryCode").val()
                        }
                    }).done(function (result) {
                        $("#ResidenceDepartmentId").select2({
                            data: result.items
                        });
                        if (state) {
                            //Si le hemos enviado un departameto por defecto trigger el select2
                            if ($("#ResidenceDepartmentIdDefault").val() !== "" && $("#ResidenceDepartmentIdDefault").val() !== _app.constants.guid.empty) {
                                $("#ResidenceDepartmentId").val($("#ResidenceDepartmentIdDefault").val()).trigger("change", [true]);
                            }
                        }


                        $("#ResidenceDepartmentId").prop("disabled", false);
                    });
                },
                events: function () {
                    $("#ResidenceDepartmentId").on("change", function (e, state) {
                        //Si estado es True , estamos haciendo el cambio por codigo
                        if (typeof state != 'undefined' && state) {
                            select2.provinces.residence.load(state);
                            return false;
                        }
                        //Si estado es falso , cambio por UI
                        select2.provinces.residence.load(state);
                    });
                }
            },         
        },
        provinces: {
            init: function () {
                this.birth.init();
                this.residence.init();
            },
            birth: {
                init: function () {
                    $("#BirthProvinceId").select2();
                    $("#BirthProvinceId").prop("disabled", true);
                    this.events();
                },
                reset: function () {
                    $("#BirthProvinceId").empty();
                    $("#BirthProvinceId").html(`<option value="0" selected disabled>Seleccione una Provincia</option>`);
                    $("#BirthProvinceId").prop("disabled", true);
                    select2.districts.birth.reset();
                },
                load: function (state) {
                    this.reset();
                    $.ajax({
                        url: (`/departamentos/${$("#BirthDepartmentId").val()}/provincias/get`).proto().parseURL()
                    }).done(function (result) {
                        $("#BirthProvinceId").select2({
                            data: result.items
                        });

                        if (state) {
                            //Si le hemos enviado una provincia por defecto trigger el select2
                            if ($("#BirthProvinceIdDefault").val() !== "" && $("#BirthProvinceIdDefault").val() !== _app.constants.guid.empty) {
                                $("#BirthProvinceId").val($("#BirthProvinceIdDefault").val()).trigger("change", [true]);
                            }
                        }

                        $("#BirthProvinceId").prop("disabled", false);
                    });
                },
                events: function () {
                    $("#BirthProvinceId").on("change", function (e, state) {
                        //Si estado es True , estamos haciendo el cambio por codigo
                        if (typeof state != 'undefined' && state) {
                            select2.districts.birth.load(state);
                            return false;
                        }
                        //Si estado es falso , cambio por UI
                        select2.districts.birth.load(state);
                    });
                }
            },
            residence: {
                init: function () {
                    $("#ResidenceProvinceId").select2();
                    $("#ResidenceProvinceId").prop("disabled", true);
                    this.events();
                },
                reset: function () {
                    $("#ResidenceProvinceId").empty();
                    $("#ResidenceProvinceId").html(`<option value="0" selected disabled>Seleccione una Provincia</option>`);
                    $("#ResidenceProvinceId").prop("disabled", true);
                    select2.districts.residence.reset();
                },
                load: function (state) {
                    this.reset();
                    $.ajax({
                        url: (`/departamentos/${$("#ResidenceDepartmentId").val()}/provincias/get`).proto().parseURL()
                    }).done(function (result) {
                        $("#ResidenceProvinceId").select2({
                            data: result.items
                        });
                        if (state) {
                            //Si le hemos enviado una provincia por defecto trigger el select2
                            if ($("#ResidenceProvinceIdDefault").val() !== "" && $("#ResidenceProvinceIdDefault").val() !== _app.constants.guid.empty) {
                                $("#ResidenceProvinceId").val($("#ResidenceProvinceIdDefault").val()).trigger("change", [true]);
                            }
                        }

                        $("#ResidenceProvinceId").prop("disabled", false);
                    });
                },
                events: function () {
                    $("#ResidenceProvinceId").on("change", function (e, state) {
                        //Si estado es True , estamos haciendo el cambio por codigo
                        if (typeof state != 'undefined' && state) {
                            select2.districts.residence.load(state);
                            return false;
                        }
                        //Si estado es falso , cambio por UI
                        select2.districts.residence.load(state);
                    });
                }
            }
        },
        districts: {
            init: function () {
                this.birth.init();
                this.residence.init();
            },
            birth: {
                init: function () {
                    $("#BirthDistrictId").select2();
                    $("#BirthDistrictId").prop("disabled", true);
                },
                reset: function () {
                    $("#BirthDistrictId").empty();
                    $("#BirthDistrictId").html(`<option value="0" selected disabled>Seleccione un Distrito</option>`);
                    $("#BirthDistrictId").prop("disabled", true);
                },
                load: function (state) {
                    this.reset();
                    $.ajax({
                        url: (`/departamentos/${$("#BirthDepartmentId").val()}/provincias/${$("#BirthProvinceId").val()}/distritos/get`).proto().parseURL()
                    }).done(function (result) {
                        $("#BirthDistrictId").select2({
                            data: result.items
                        });
                        if (state) {
                            //Si le hemos enviado una distrito por defecto trigger el select2
                            if ($("#BirthDistrictIdDefault").val() !== "" && $("#BirthDistrictIdDefault").val() !== _app.constants.guid.empty) {
                                $("#BirthDistrictId").val($("#BirthDistrictIdDefault").val()).trigger("change");
                            }
                        }

                        $("#BirthDistrictId").prop("disabled", false);
                    });
                }
            },
            residence: {
                init: function () {
                    $("#ResidenceDistrictId").select2();
                    $("#ResidenceDistrictId").prop("disabled", true);
                },
                reset: function () {
                    $("#ResidenceDistrictId").empty();
                    $("#ResidenceDistrictId").html(`<option value="0" selected disabled>Seleccione un Distrito</option>`);
                    $("#ResidenceDistrictId").prop("disabled", true);
                },
                load: function (state) {
                    this.reset();
                    $.ajax({
                        url: (`/departamentos/${$("#ResidenceDepartmentId").val()}/provincias/${$("#ResidenceProvinceId").val()}/distritos/get`).proto().parseURL()
                    }).done(function (result) {
                        $("#ResidenceDistrictId").select2({
                            data: result.items
                        });

                        if (state) {
                            //Si le hemos enviado un distrito por defecto trigger el select2
                            if ($("#ResidenceDistrictIdDefault").val() !== "" && $("#ResidenceDistrictIdDefault").val() !== _app.constants.guid.empty) {
                                $("#ResidenceDistrictId").val($("#ResidenceDistrictIdDefault").val()).trigger("change");
                            }
                        }


                        $("#ResidenceDistrictId").prop("disabled", false);

                    });
                }
            }
        },
        bloodType: {
            init: function () {
                $("#BloodType").select2();
            }
        },
        drivingLicenseCategory: {
            init: function () {
                $("#DrivingLicenseCategory").select2();
            }
        },
        discapacityCarnetType: {
            init: function () {
                $("#DiscapacityCarnetType").select2();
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
        residenceType: {
            init: function () {
                $("#ResidenceType").select2();
            }
        },
        dependencies: {
            init: function () {
                this.load();
            },
            load: function(){
                $.ajax({
                    url: ("/dependencias/get").proto().parseURL()
                }).done(function (result) {
                    $(".select2-dependencies").select2({
                        placeholder: _app.sharedLocalizer.general.selectPlaceholder,
                        minimumInputLength: 0,
                        data: result
                    });

                    var selectedDefault = $("#SelectedDependenciesDefault").val().split(',');

                    if ($("#SelectedDependenciesDefault").val() != "") {
                        $("#SelectedDependencies").val(selectedDefault).trigger("change");
                    }
                });
            },           
        },
        retirementSystem: {
            init: function () {
                $("#RetirementSystem").select2({
                    minimumResultsForSearch: -1
                });

                $("#RetirementSystemStatus").select2();

                //if ($("#RetirementSystem").val() == 1) {
                //    $("#AfpContainer").css("display", "block");
                //}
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
                        data: result,
                        dropdownParent: $('#modal_retirement_system')
                    });
                    if ($("#afpSelected").val() != null && $("#afpSelected").val() != _app.constants.guid.empty && $("#afpSelected").val() != "") {
                        $("#PrivateManagementPensionFundId").val($("#afpSelected").val()).trigger("change");
                    }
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
                    if ($("#LaborRegimeDefault").val() !== "" && $("#LaborRegimeDefault").val() != _app.constants.guid.empty && $("#LaborRegimeDefault").val() != "") {
                        $("#LaborRegime").val($("#LaborRegimeDefault").val()).trigger("change");
                    }
                    $("#LaborRegime").prop("disabled", false);
                });
            },
            events: function () {
                $("#LaborRegime").on("change", function () {
                    select2.laborCondition.load();
                    select2.laborCategory.load();
                    select2.teacherDedication.load();
                });
            }
        },
        laborCondition: {
            init: function () {
                $("#LaborCondition").select2();
                $("#LaborCondition").prop("disabled", true);
            },
            reset: function(){
                $("#LaborCondition").empty();
                $('#LaborCondition').html("<option value='0' disabled selected>Seleccione una Condicion Laboral</option>");
            },
            load: function () {
                this.reset();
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
                    $("#LaborCondition").prop("disabled", false);
                });
            }
        },
        laborCategory: {
            init: function () {
                $("#LaborCategory").select2();
                $("#LaborCategory").prop("disabled", true);
            },
            reset: function(){
                $("#LaborCategory").empty();
                $('#LaborCategory').html("<option value='0' disabled selected>Seleccione una Categoria Laboral</option>");
            },
            load: function () {
                this.reset();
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
                    $("#LaborCategory").prop("disabled", false);
                });
            }
        },
        teacherDedication: {
            init: function () {
                $("#Dedication").select2();
                $("#Dedication").prop("disabled", true);
            },
            reset: function () {
                $("#Dedication").empty();
                $('#Dedication').html(`<option value="0" disabled selected>Seleccione una Dedicación</option>`);
            },
            load: function () {
                this.reset();
                $.ajax({
                    url: ("/dedicacion/get").proto().parseURL(),
                    type: "GET",
                    data: {
                        laborRegimenId: $("#LaborRegime").val()
                    }
                }).done(function (result) {
                    $("#Dedication").select2({
                        data: result
                    });
                    if ($("#DedicationDefault").val() !== "") {
                        $("#Dedication").val($("#DedicationDefault").val()).trigger("change");
                    }
                    $("#Dedication").prop("disabled", false);
                });
            },

        },
        faculties:{
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/facultades/v2/get").proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#Faculty").select2({
                        data: result
                    });
                    if ($("#FacultyDefault").val() !== "") {
                        $("#Faculty").val($("#FacultyDefault").val()).trigger("change",[true]);
                    }
                });
            },
            events: function () {
                $("#Faculty").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por codigo
                    if (typeof state != 'undefined' && state) {
                        select2.careers.load(state);
                        return false;
                    }
                    //Si estado es falso , cambio por UI
                    select2.careers.load(state);
                });
            }
        },
        careers: {
            init: function () {
                $("#Career").prop("disabled", true);
            },
            reset: function(){
                $("#Career").empty();
                $('#Career').html(`<option value="0" disabled selected>Seleccione una Carrera</option>`);
            },
            load: function (state) {
                this.reset();
                $.ajax({
                    url: (`/carreras/${$("#Faculty").val()}/get`).proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#Career").select2({
                        data: result
                    });

                    if (state) {
                        if ($("#CareerDefault").val() !== "") {
                            $("#Career").val($("#CareerDefault").val()).trigger("change");
                        }
                    }


                    $("#Career").prop("disabled", false);
                });
            }
        },
        laborType: {
            init: function () {
                $("#LaborType").select2();
            }
        },
        academicDepartment: {
            init: function () {
                $("#AcademicDepartment").select2();
                $("#AcademicDepartment").prop("disabled", true);
                this.load();
            },
            load: function () {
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
                    $("#AcademicDepartment").prop("disabled", false);
                });
            }
        },
        positionClassification: {
            init: function () {
                $("#PositionClassification").select2();
                $("#PositionClassification").prop("disabled", true);
                this.load();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/clasificacion-cargos/get").proto().parseURL()
                }).done(function (result) {
                    $("#PositionClassification").select2({
                        data: result
                    });
                    if ($("#PositionClassificationDefault").val() !== "") {
                        $("#PositionClassification").val($("#PositionClassificationDefault").val()).trigger("change");
                    }
                    $("#PositionClassification").prop("disabled", false);
                });
            }
        },
        capPosition: {
            init: function () {
                $("#CapPosition").select2();
                $("#CapPosition").prop("disabled", true);
                this.load();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/cargos-cap/get").proto().parseURL()
                }).done(function (result) {
                    $("#CapPosition").select2({
                        data: result
                    });
                    if ($("#CapPositionDefault").val() !== "") {
                        $("#CapPosition").val($("#CapPositionDefault").val()).trigger("change");
                    }
                    $("#CapPosition").prop("disabled", false);
                });
            }
        },
        managementPosition: {
            init: function () {
                $("#ManagementPosition").select2();
                $("#ManagementPosition").prop("disabled", true);
                this.load();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: ("/cargos-directivos/get").proto().parseURL()
                }).done(function (result) {
                    $("#ManagementPosition").select2({
                        data: result
                    });
                    if ($("#ManagementPositionDefault").val() !== "") {
                        $("#ManagementPosition").val($("#ManagementPositionDefault").val()).trigger("change");
                    }
                    $("#ManagementPosition").prop("disabled", false);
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
                    $("#Campus").prop("disabled", false);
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
            reset: function(){
                $("#Building").empty();
                $('#Building').html("<option value='0' disabled selected>Seleccione un Pabellon</option>");
            },
            load: function () {
                this.reset();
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
                    $("#Building").prop("disabled", false);
                });
            }
        },
        civilStatus: {
            init: function () {
                $("#CivilStatus").select2();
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
        }
    };

    var datepicker = {
        init: function() {
            this.birthDate.init();
            this.allDates.init();
            this.afpDates.init();
        },
        allDates:{
            init: function(){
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
            //BankAccount information
            var bankAccountsTotal = document.getElementsByClassName("bankAccountsTotal");

            for (var j = 0; j < bankAccountsTotal.length; j++) {
                var accountNumber = $(bankAccountsTotal[j]).find("input.ba-accountNumber").val();  
                var cci = $(bankAccountsTotal[j]).find("input.ba-cci").val();  
                var bank = $(bankAccountsTotal[j]).find("select.select2-bankAccounts").val();  

                formData.append(`BankAccountInformations[${j}].CCI`, cci);
                formData.append(`BankAccountInformations[${j}].AccountNumber`, accountNumber);
                formData.append(`BankAccountInformations[${j}].BankId`, bank);
            }

            //Children information
            var familyInformations = document.getElementsByClassName("familyMember-container");

            for (var i = 0; i < familyInformations.length; i++) {
                var name = $(familyInformations[i]).find(`input[name="Name"]`).val();
                var paternalName = $(familyInformations[i]).find(`input[name="PaternalName"]`).val();
                var maternalName = $(familyInformations[i]).find(`input[name="MaternalName"]`).val();
                var sex = $(familyInformations[i]).find(`select[name="Sex"]`).val();
                var relationship = $(familyInformations[i]).find(`select[name="Relationship"]`).val();
                var birthDate = $(familyInformations[i]).find(`input[name="BirthDate"]`).val();
                var hasDiscapacity = $(familyInformations[i]).find(`input[name="HasDiscapacity"]`).is(":checked");
                var isAlive = $(familyInformations[i]).find(`input[name="IsAlive"]`).is(":checked");
                var dniOtherDoc = $(familyInformations[i]).find(`input[name="DniOtherDoc"]`).val();

                formData.append(`Family[${i}].Name`, name);
                formData.append(`Family[${i}].PaternalName`, paternalName);
                formData.append(`Family[${i}].MaternalName`, maternalName);
                formData.append(`Family[${i}].Sex`, sex);
                formData.append(`Family[${i}].Relationship`, relationship);
                formData.append(`Family[${i}].BirthDate`, birthDate);
                formData.append(`Family[${i}].HasDiscapacity`, hasDiscapacity);
                formData.append(`Family[${i}].IsAlive`, isAlive);
                formData.append(`Family[${i}].DniOtherDoc`, dniOtherDoc);
            }

            showPageLoaderForSaving();


            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
            .always(function() {
                
                hidePageLoader();
            })
            .done(function(result) {
                showToastrSuccess();
                if ($("#RetirementSystem").val() == 2) { //Es ONP
                    $("#PrivateManagementPensionFundId").val(0).trigger("change");
                    $("#AfpUserCode").val("");
                    $("#AfpJoiningDate").datepicker("update","");
                    $("#AfpLeavingDate").datepicker("update", "");
                }

            })
            .fail(function (e) {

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

    var bankAccountsSection = {
        createSection: function () {
            var template = ``;
            //Delete
            template += `<div style="margin-top:18px;padding-right:22px;padding-left:22px" class="bankAccountsTotal">`;
            template += `   <label> Cuenta Bancaria : </label>`;
            template += `   <button style="height:38px; width:40px" class="form-control m-input btn btn-danger btn-sm m-btn--icon delete-bankAccounts" type="button" onclick="this.parentNode.outerHTML = '';">`;
            template += `       <span><i class="la la-trash"></i></span>`;
            template += `   </button>`;
            //Data Section
            template += `   <div class="form-group m-form__group row">`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Banco</label>`;
            template += `          <div class="input-group" style="flex-wrap:initial">`;
            template += `              <select class="form-control m-select2 m-select2-general select2-hidden-accessible select2-bankAccounts">`;
            template += `                  <option value="0" disabled selected>Seleccione una Banco</option>`;
            template += `              </select>`;
            template += `              <div class="input-group-append">`;
            template += `                  <button class="btn btn-primary add-bank" type="button">+</button>`;
            template += `              </div>`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Numero de Cuenta</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input class="form-control m-input ba-accountNumber" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">CCI</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input class="form-control m-input ba-cci" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `   </div>`;
            return template;
        },
        load: function (id) {
            $.ajax({
                type: "GET",
                url: `/admin/usuarios/identificacion-personal/ficha-de-datos/${id}/informacionBancaria`
            }).done(function (result) {
                for (var i = 0; i < result.length; i++) {
                    var template = ``;
                    //Delete
                    template += `<div style="margin-top:18px;padding-right:22px;padding-left:22px" class="bankAccountsTotal">`;
                    template += `   <label> Cuenta Bancaria : </label>`;
                    template += `   <button style="height:38px; width:40px" class="form-control m-input btn btn-danger btn-sm m-btn--icon delete-bankAccounts" type="button" onclick="this.parentNode.outerHTML = '';">`;
                    template += `       <span><i class="la la-trash"></i></span>`;
                    template += `   </button>`;
                    //Data Section
                    template += `   <div class="form-group m-form__group row">`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Banco</label>`;
                    template += `          <div class="input-group" style="flex-wrap:initial">`;
                    template += `              <select class="form-control m-select2 m-select2-general select2-hidden-accessible select2-bankAccounts">`;
                    template += `                  <option value="0" disabled selected>Seleccione una Banco</option>`;
                    template += `              </select>`;
                    template += `              <div class="input-group-append">`;
                    template += `                  <button class="btn btn-primary add-bank" type="button">+</button>`;
                    template += `              </div>`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Numero de Cuenta</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input class="form-control m-input ba-accountNumber" value="${result[i].accountNumber}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">CCI</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input class="form-control m-input ba-cci" value="${result[i].cci}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `   </div>`;
                    

                    $("#bankAccountContainer").append(template);
                    $(".select2-bankAccounts:last").select2({
                        data: banksData
                    });
                    $(".select2-bankAccounts:last").val(result[i].bankId).trigger("change");
                    modal.bank.events();
                }
            }).fail(function (e) {

            });
        },
        events: function () {
            $("#btn-add-bankAccount").on('click', function () {
                var newSectionhtml = bankAccountsSection.createSection();
                $("#bankAccountContainer").append(newSectionhtml);
                select2.banks.load();
                modal.bank.events();
            });
        },
        init: function () {
            this.load(LaborInformationId);
            this.events();
        }
    };

    var familyMemberSection = {
        createSection: function(){
            var template = ``;
            //Delete
            template += `<div style="margin-top:18px;padding-right:22px;padding-left:22px" class="familyMember-container">`;
            template += `   <label> Información del Pariente : </label>`;
            template += `   <button style="height:38px; width:40px" class="form-control m-input btn btn-danger btn-sm m-btn--icon delete-familyMember" type="button" onclick="this.parentNode.outerHTML = '';">`;
            template += `       <span><i class="la la-trash"></i></span>`;
            template += `   </button>`;
            //Names Section
            template += `   <div class="form-group m-form__group row">`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Nombre</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input name="Name" class="form-control m-input" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Apellido Paterno</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input name="PaternalName"  class="form-control m-input " />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Apellido Materno</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input name="MaternalName" class="form-control m-input" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `   </div>`;

            //Names Section
            template += `   <div class="form-group m-form__group row">`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Sexo</label>`;
            template += `          <select name="Sex" class="form-control m-input select2-sex">`;
            template += `              <option value="0" disabled selected>Sexo</option>`;
            template += `              <option value="1">M</option>`;
            template += `              <option value="2">F</option>`;
            template += `          </select>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Doc.DNI</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input name="DniOtherDoc" class="form-control m-input" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <label style="display:block">¿Esta vivo?</label>`;
            template += `              <label class="m-checkbox m-checkbox--bold m-checkbox--state-brand" style="margin-bottom:8px ; margin-top:8px">`;
            template += `                  <input name="IsAlive"  type="checkbox" > Si`;
            template += `                  <span style="margin-bottom:8px ; margin-top:2px"></span>`;
            template += `              </label>`;
            template += `          </div>`;
            template += `      </div>`;
            template += `   </div>`;

            //Info Section
            template += `   <div class="form-group m-form__group row">`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Parentesco</label>`;
            template += `          <select name="Relationship" class="form-control m-input select2-relationship">`;
            template += `              <option value="0" disabled selected>Parentesco</option>`;
            template += `              <option value="1">Padre</option>`;
            template += `              <option value="2">Madre</option>`;
            template += `              <option value="3">Hijo</option>`;
            template += `              <option value="4">Apoderado</option>`;
            template += `              <option value="5">Otros</option>`;
            template += `          </select>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-4">`;
            template += `          <label class="form-control-label">Fecha de Nacimiento</label>`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <input name="BirthDate"  class="form-control m-input" />`;
            template += `          </div>`;
            template += `      </div>`;
            template += `      <div class="m-form__group-sub col-lg-2">`;
            template += `          <div class="m-input-icon m-input-icon--right">`;
            template += `              <label style="display:block">Tiene Discapacidad</label>`;
            template += `              <label class="m-checkbox m-checkbox--bold m-checkbox--state-brand" style="margin-bottom:8px ; margin-top:8px">`;
            template += `                  <input name="HasDiscapacity"  type="checkbox" > Si`;
            template += `                  <span style="margin-bottom:8px ; margin-top:2px"></span>`;
            template += `              </label>`;
            template += `          </div>`;
            template += `      </div>`;
            template += `   </div>`;
            template += `</div>`;
            return template;
        },
        load: function(id){
            $.ajax({
                type: "GET",
                url: `/admin/usuarios/identificacion-personal/ficha-de-datos/${id}/familia`
            }).done(function (result) {
                for (var i = 0; i < result.length; i++) {
                    var template = ``;
                    template += `<div style="margin-top:18px;padding-right:22px;padding-left:22px" class="familyMember-container">`;
                    template += `   <label> Información del Pariente : </label>`;
                    template += `   <button style="height:38px; width:40px" class="form-control m-input btn btn-danger btn-sm m-btn--icon delete-children" type="button" onclick="this.parentNode.outerHTML = '';">`;
                    template += `       <span><i class="la la-trash"></i></span>`;
                    template += `   </button>`;
                    //Names Section
                    template += `   <div class="form-group m-form__group row">`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Nombre</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input name="Name" class="form-control m-input" value="${result[i].name}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Apellido Paterno</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input name="PaternalName" class="form-control m-input" value="${result[i].paternalName}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Apellido Materno</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input name="MaternalName" class="form-control m-input"  value="${result[i].maternalName}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `   </div>`;


                    //Names Section
                    template += `   <div class="form-group m-form__group row">`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Sexo</label>`;
                    template += `          <select name="Sex" class="form-control m-input select2-sex">`;
                    template += `              <option value="0" disabled selected>Sexo</option>`;
                    template += `              <option value="1">M</option>`;
                    template += `              <option value="2">F</option>`;
                    template += `          </select>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Doc.DNI</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input name="DniOtherDoc" class="form-control m-input" value="${result[i].dniOtherDoc}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <label style="display:block">¿Esta vivo?</label>`;
                    template += `              <label class="m-checkbox m-checkbox--bold m-checkbox--state-brand" style="margin-bottom:8px ; margin-top:8px">`;
                    template += `                  <input name="IsAlive"  type="checkbox" > Si`;
                    template += `                  <span style="margin-bottom:8px ; margin-top:2px"></span>`;
                    template += `              </label>`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `   </div>`;

                    //Info Section
                    template += `   <div class="form-group m-form__group row">`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Parentesco</label>`;
                    template += `          <select name="Relationship" class="form-control m-input select2-relationship">`;
                    template += `              <option value="0" disabled selected>Parentesco</option>`;
                    template += `              <option value="1">Padre</option>`;
                    template += `              <option value="2">Madre</option>`;
                    template += `              <option value="3">Hijo</option>`;
                    template += `              <option value="4">Apoderado</option>`;
                    template += `              <option value="5">Otros</option>`;
                    template += `          </select>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-4">`;
                    template += `          <label class="form-control-label">Fecha de Nacimiento</label>`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <input name="BirthDate"  class="form-control m-input" value="${result[i].birthDate}" />`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `      <div class="m-form__group-sub col-lg-2">`;
                    template += `          <div class="m-input-icon m-input-icon--right">`;
                    template += `              <label style="display:block">Tiene Discapacidad</label>`;
                    template += `              <label class="m-checkbox m-checkbox--bold m-checkbox--state-brand" style="margin-bottom:8px ; margin-top:8px">`;
                    template += `                  <input name="HasDiscapacity"  type="checkbox" > Si`;
                    template += `                  <span style="margin-bottom:8px ; margin-top:2px"></span>`;
                    template += `              </label>`;
                    template += `          </div>`;
                    template += `      </div>`;
                    template += `   </div>`;
                    template += `</div>`;
                    
                    $("#familyContainer").append(template);
                    $(`.familyMember-container select[name="Sex"]:last`).val(result[i].sex).trigger("change");
                    $(`.familyMember-container select[name="Relationship"]:last`).val(result[i].relationship).trigger("change");
                    $(`.familyMember-container input[name="BirthDate"]:last`).datepicker({
                        clearBtn: true,
                        orientation: "bottom",
                        format: _app.constants.formats.datepicker
                    });
                    $(`.familyMember-container input[name="HasDiscapacity"]:last`).prop('checked', result[i].hasDiscapacity);
                    $(`.familyMember-container input[name="IsAlive"]:last`).prop('checked', result[i].isAlive);
                }

                $(`.familyMember-container select[name="Sex"]`).select2();
                $(`.familyMember-container select[name="Relationship"]`).select2();
            }).fail(function (e) {

            });
        },
        events: function(){
            $("#btn-add-family-member").on('click', function () {
                var newSectionhtml = familyMemberSection.createSection();
                $("#familyContainer").append(newSectionhtml);

                $(`.familyMember-container input[name="BirthDate"]`).datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $(`.familyMember-container select[name="Sex"]`).select2();

                $(`.familyMember-container select[name="Relationship"]`).select2();


                $(`.familyMember-container input[name="BirthDate"]`).datepicker("setEndDate", moment().toDate());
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
                    url: `/admin/usuarios/identificacion-personal/ficha-datos/${$(Id).val()}/sistema-retiro/historial`,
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
                    },
                    {
                        title : "Opcines",
                        data: null,
                        render: function (row) {
                            var tpm = `<button type='button' data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><i class="la la-edit"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#retirement_system_history_datatable").on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        modal.retirementSystem.edit.show(id);
                    })
                },
                init: function () {
                    this.onEdit();
                }
            },
            reload: function () {
                datatable.retirementSystemHistory.object.ajax.reload();
            },
            init: function () {
                datatable.retirementSystemHistory.options.order = [6, "desc"]
                datatable.retirementSystemHistory.object = $("#retirement_system_history_datatable").DataTable(datatable.retirementSystemHistory.options);
                this.events.init();
            }
        },
        init: function() {
            this.retirementSystemHistory.init();
        }
    }

    return {
        init: function () {
            modal.init();
            datepicker.init();
            validate.init();
            select2.init();
            bankAccountsSection.init();
            familyMemberSection.init();
            datatable.init();
            switchInput.init();
        }
    };

}();

$(function () {
    userForm.init();
});
