var InitApp = function () { 
    var switchInput = {
        init: function () {
            this.currentWork.init();
            this.hasWorkingExperience.init();
        },
        currentWork: {
            init: function () {
                $("#CurrentWork").bootstrapSwitch({
                    onText: "Sí",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        hasWorkingExperience: {
            init: function () {
                $("#HasWorkingExperience").bootstrapSwitch({
                    onText: "Sí",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
                this.events();
            },
            events: function () {
                $('#HasWorkingExperience').on('switchChange.bootstrapSwitch', function (e) {
                    if ($(this).is(':checked')) {
                        $("#HasWorkingExperienceContainer").css("display", "block");
                    } else {
                        $("#HasWorkingExperienceContainer").css("display", "none");
                    }
                });
            }
        }
    };
    var select = {
        init: function () {
            this.employmentSituation.init();
            this.department.init();
            this.province.init();
            this.district.init();
            this.companyType.init();
            this.companySize.init();
            this.economicActivitySection.init();
            this.economicActivityDivision.init();
            this.economicActivity.init();
        },
        economicActivitySection: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/actividades-economicas-por-seccion/get`.proto().parseURL(),
                    type: "GET",
                }).then(function (result) {
                    $(`#EconomicActivitySectionId`).select2({
                        data: result,
                    });
                });
            },
            events: function () {
                $(`#EconomicActivitySectionId`).on("change", function () {
                    let economicActivitySectionId = $(this).val();
                    select.economicActivityDivision.load(economicActivitySectionId);
                    select.economicActivity.clear();
                });
            }
        },
        economicActivityDivision: {
            init: function () {
                $(`#EconomicActivityDivisionId`).select2();
                this.events();
            },
            clear: function () {
                $(`#EconomicActivityDivisionId`).empty();
                $(`#EconomicActivityDivisionId`).html(`<option value="0" selected disabled>Seleccione una actividad económica por división</option>`);
            },
            load: function (id) {
                this.clear();
                $.ajax({
                    url: `/actividades-economicas-por-division/get`.proto().parseURL(),
                    type: "GET",
                    data: {
                        economicActivitySectionId: id
                    }
                }).then(function (result) {
                    $(`#EconomicActivityDivisionId`).select2({
                        data: result,
                    });
                });
            },
            events: function () {
                $(`#EconomicActivityDivisionId`).on("change", function () {
                    let economicActivityDivisionId = $(this).val();
                    select.economicActivity.load(economicActivityDivisionId);
                });
            }
        },
        economicActivity: {
            init: function () {
                $(`#EconomicActivityId`).select2();
            },
            clear: function () {
                $(`#EconomicActivityId`).empty();
                $(`#EconomicActivityId`).html(`<option value="0" selected disabled>Seleccione una actividad económica</option>`);
            },
            load: function (id) {
                this.clear();
                $.ajax({
                    url: `/actividades-economicas-por-clase/get`.proto().parseURL(),
                    type: "GET",
                    data: {
                        economicActivityDivisionId: id
                    }
                }).then(function (result) {
                    $(`#EconomicActivityId`).select2({
                        data: result,
                    });
                });
            }
        },
        companyType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/listar-tipos-empresas`.proto().parseURL(),
                    type: "GET",
                }).then(function (result) {
                    $("#CompanyTypeId").select2({
                        data: result
                    });
                });
            }
        },
        companySize: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/listar-tamano-empresas`.proto().parseURL(),
                    type: "GET",
                }).then(function (result) {
                    $("#CompanySizeId").select2({
                        data: result
                    });
                });
            }
        },
        employmentSituation: {
            init: function () {
                $("#EmploymentSituation").select2();
            }
        },
        department: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/departamentos/get`.proto().parseURL(),
                    type: "GET",
                }).then(function (result) {
                    $("#DepartmentId").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#DepartmentId").on("change", function () {
                    let departmentId = $(this).val();
                    select.province.load(departmentId);
                    select.district.clear();
                });
            }
        },
        province: {
            init: function () {
                $("#ProvinceId").select2();
                this.events();
            },
            clear: function () {
                $("#ProvinceId").empty();
                $("#ProvinceId").html(`<option value="0" selected disabled>Seleccione una Provincia</option>`);
            },
            load: function (id) {
                this.clear();
                $.ajax({
                    url: `/departamentos/${id}/provincias/get`.proto().parseURL(),
                    type: "GET",
                }).then(function (result) {
                    $("#ProvinceId").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#ProvinceId").on("change", function () {
                    let provinceId = $(this).val();
                    select.district.load(provinceId);
                });
            }
        },
        district: {
            init: function () {
                $("#DistrictId").select2();
            },
            clear: function () {
                $("#DistrictId").empty();
                $("#DistrictId").html(`<option value="0" selected disabled>Seleccione un Distrito</option>`);
            },
            load: function (id) {
                this.clear();
                $.ajax({
                    url: `/departamentos/provincias/${id}/distritos/get`.proto().parseURL(),
                    type: "GET",
                }).then(function (result) {
                    $("#DistrictId").select2({
                        data: result
                    });
                });
            }
        }
    };
    var datePickers = {
        init: function () {
            $("#WorkerStartDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#WorkerEndDate").datepicker("setStartDate", moment(e.date).add(1, 'd').toDate());
            });

            $("#WorkerEndDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#WorkerStartDate").datepicker("setEndDate", e.date);
            });

        }
    };
    //== Base elements
    var wizardEl = $('#m_wizard');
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
                wizardObj.stop();  // don't go to the next step
            }
        })

        //== Change event
        wizard.on('change', function (wizard) {
            mUtil.scrollTop();
        });
    };
    var initValidation = function () {
        validator = $('#m_form').validate({
            //== Validate only visible fields
            ignore: ":hidden",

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
                    "confirmButtonClass": "btn btn-primary m-btn m-btn--wide"
                });
            },

            //== Submit valid form
            submitHandler: function (form, e) {
                $("#btnSave").addLoader();
                e.preventDefault();
                $.ajax({
                    url: $(form).attr("action"),
                    method: "POST",
                    data: $(form).serialize()
                }).done(function (data) {
                    $("#btnSave").removeLoader();
                    swal({
                        "title": "",
                        "text": "Tarea realizada correctamente",
                        "type": "success",
                        "confirmButtonClass": "btn btn-primary m-btn m-btn--wide"
                    });

                    window.location.href = `/encuesta-laboral-egresados/${data}/constancia`;
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $("#btnSave").removeLoader();
                }).always(function () {

                });
            }
        });
    };

    var events = {
        onSearchRuc: function () {
            $("#btn_search_ruc").on("click", function () {
                var $btn = $(this);


                var ruc = $("[name='CompanyRuc']").val();

                if (ruc == null || ruc == "" || ruc.length != 11) {
                    toastr.info("Debe ingresar un RUC válido.", "Información");
                    return;
                }
                $btn.addLoader();

                $.ajax({
                    url: `/api/obtener-empresa?ruc=${ruc}`,
                    type: "GET"
                })
                .done(function (e) {
                    $("[name='CompanyName']").val(e.ddp_nombre);
                })
                .fail(function (e) {
                    toastr.info("No se pudo obtener los datos de la empresa", "Información");
                })
                .always(function (e) {
                    $btn.removeLoader();
                })
            })
        },
        init: function () {
            this.onSearchRuc();
        }
    }


    return {
        init: function () {
            datePickers.init();
            initWizard();
            initValidation();
            events.onSearchRuc();
            switchInput.init();
            select.init();
        }
    };

}();

$(function () {
    InitApp.init();
})