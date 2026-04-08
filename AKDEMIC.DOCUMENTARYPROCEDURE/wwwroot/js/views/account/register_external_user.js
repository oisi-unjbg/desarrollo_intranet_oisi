var index = function () {

    var wizard = {
        object: null,
        validate : false,
        init: function () {
            wizard.object = new mWizard('m_wizard', {
                startStep: 1
            });

            wizard.object.on('beforeNext', function (wizardObj) {
                var step = wizardObj.getStep();
                if (!$("#m_form").valid()) {
                    wizardObj.stop();
                    mUtil.scrollTop();
                    return;
                }

                if (step == 1 && !wizard.validate) {
                    wizardObj.stop();
                    mUtil.scrollTop();

                    mApp.block("#m_form", {
                        message: "Validando datos de usuario...."
                    });

                    $.ajax({
                        url: `/validar-externo-dni-correo?email=${$("#Email").val()}&dni=${$("#Document").val()}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            wizard.validate = true;
                            wizardObj.goNext();
                        })
                        .fail(function (e) {
                            swal({
                                type: "info",
                                title: "Validar datos",
                                text: e.responseText,
                                confirmButtonText: "Aceptar",
                                closeOnClickOutside: false
                            });
                        })
                        .always(function () {
                            mApp.unblock("#m_form");
                        })
                } else {
                    wizard.validate = false;
                }
            })

            $("#m_form").find('[data-wizard-action="submit"]').on("click", function () {
                $("#m_form").submit();
            })
        }
    };

    var form = {
        object: $("#m_form").validate({
            ignore: ":hidden",
            rules: {
                ConfirmPassword: {
                    equalTo: "#Password"
                }
            },
            submitHandler: function (formElements, e) {
                e.preventDefault();
                var formData = new FormData($(formElements)[0]);

                $(".btn-send").addClass("disabled").addLoader();
                $(`#m_form input`).attr("disabled", true);
                mApp.block("#m_form", {
                    message: "Enviando formulario...."
                });

                wizard.object.stop();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    mApp.unblock("#m_form");
                    $(`#m_form input`).attr("disabled", false);
                    $(".btn-send").removeClass("disabled").removeLoader();
                }).done(function () {
                    swal({
                        type: "success",
                        title: "Datos registrados correctamente",
                        text: "Para poder ingresar al sistema es necesario la confirmación del correo electrónico.",
                        confirmButtonText: "Aceptar",
                        closeOnClickOutside: false
                    }).then(function (isConfirm) {
                        if (isConfirm.value) {
                            window.location.href = `/login`;
                        }
                    });
                }).fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error al registrar la información",
                        text: e.responseText,
                        confirmButtonText: "Aceptar",
                        closeOnClickOutside: false
                    });
                });
            }
        })
    }

    var datepicker = {
        init: function () {
            $(".datepicker-input").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: "dd/mm/yyyy",
                endDate: "0d"
            })
        }
    };

    var select = {
        department: {
            load: function () {
                $.ajax({
                    url: `/departamentos/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#DepartmentId").select2({
                            data: e.items,
                            placeholder: "Selecione departamento"
                        });

                        $("#DepartmentId").val(null).trigger("change");
                        select.department.events.onChange();

                    })
            },
            events: {
                onChange: function () {
                    $("#DepartmentId").on("change", function () {
                        var id = $(this).val();
                        select.province.load(id);
                    })
                }
            },
            init: function () {
                select.department.load();
            }
        },
        province: {
            load: function (departmentId) {
                $.ajax({
                    url: `/departamentos/${departmentId}/provincias/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#ProvinceId").empty();

                        $("#ProvinceId").select2({
                            data: e.items,
                            placeholder: "Selecione provincia",
                            disabled: false
                        });

                        $("#ProvinceId").val(null).trigger("change");
                    })
            },
            events: {
                onChange: function () {
                    $("#ProvinceId").on("change", function () {
                        var id = $(this).val();
                        select.district.load(id);
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                select.province.events.init();
            }
        },
        district: {
            load: function (provinceId) {
                $.ajax({
                    url: `/departamentos/{did}/provincias/${provinceId}/distritos/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#DistrictId").empty();

                        $("#DistrictId").select2({
                            data: e.items,
                            placeholder: "Selecione distrito",
                            disabled: false
                        });

                        $("#DistrictId").val(null).trigger("change");
                    })
            }
        },
        sex: {
            init: function () {
                $("#Sex").select2({
                    placeholder: "Seleccione una opción..."
                });

                $("#Sex").val(null).trigger("change");
            }
        },
        documentType: {
            init: function () {
                $("#DocumentType").select2({
                    placeholder: "Seleccione tipo de documento"
                });

                $("#DocumentType").val(2).trigger("change");

                $("#DocumentType").on("change", function () {
                    var value = $(this).val();

                    if (value == 2) {
                        $("#Document").attr("maxlength", 8);
                    }
                    else if (value == 10) {
                        $("#Document").attr("maxlength", 10);
                    }
                });

            }
        },
        init: function () {
            select.sex.init();
            select.documentType.init();
            select.department.init();
            select.province.init();
        }
    }

    var events = {
        onChangeDocumentNumber: function () {
            $('#Document').keyup(function () {
                var value = $(this).val();
                $("#UserName").val(value);
            });
        },
        onInputUppercase: function () {
            $('.input-uppercase').keyup(function () {
                this.value = this.value.toLocaleUpperCase();
            });
        },
        init: function () {
            this.onChangeDocumentNumber();
            this.onInputUppercase();  
        }
    }

    return {
        init: function () {
            datepicker.init();
            wizard.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});