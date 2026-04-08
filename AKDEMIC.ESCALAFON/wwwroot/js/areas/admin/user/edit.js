
var userForm = function () {

    var select2 = {
        init: function () {
            this.roles.init();
            this.regimens.init();
            this.conditions.init();
            this.categories.init();
            this.dedications.init();
            this.academicDepartments.init();
            this.dependencies.init();
            this.userStates.init();
        },
        academicDepartments: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/departamento-academico/get").proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#AcademicDepartmentId").select2({
                        data: result
                    });

                    if ($("#AcademicDepartmentIdDefault").val() !== "") {
                        $("#AcademicDepartmentId").val($("#AcademicDepartmentIdDefault").val()).trigger("change");
                    }
                });
            }
        },  
        dependencies: {
            init: function () {
                this.loadData();
            },
            clean: function () {
                $("#Dependencies option:selected").prop("selected", false).trigger("change");
            },
            loadAjax: function () {
                $.ajax({
                    url: (`/dependencias/v2/get`).proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#Dependencies").select2({
                        placeholder: "Dependencias",
                        data: result
                    });
                });
            },
            loadData: function () {
                var id = $("#Id").val();
                showPageLoaderForLoading();
                $.ajax({
                    url: `/admin/usuarios/${id}/dependencias/get`.proto().parseURL()
                }).always(function () {
                    hidePageLoader();
                }).done(function (data) {
                    data.items.forEach(function (item) {
                        var opt = new Option(item.text, item.id, true, true);
                        $("#Dependencies").append(opt).trigger("change");
                    });
                    select2.dependencies.loadAjax();
                });
            },
        },
        roles: {
            init: function () {
                this.loadData();
                this.events();
            },
            loadAjax: function () {
                $.ajax({
                    url: ("/roles/get/v2").proto().parseURL()
                }).done(function (result) {
                    $(".select2-roles").select2({
                        placeholder: _app.sharedLocalizer.other.roles,
                        minimumInputLength: 0,
                        data: result.items
                    });
                });
            },
            loadData: function () {
                var id = $("#Id").val();
                showPageLoaderForLoading();
                $.ajax({
                    url: `/admin/usuarios/${id}/roles/get`.proto().parseURL()
                }).always(function () {
                    hidePageLoader();
                }).done(function (data) {
                    data.items.forEach(function (item) {
                        var opt = new Option(item.text, item.id, true, true);
                        $(".select2-roles").append(opt).trigger("change");
                    });
                    select2.roles.loadAjax();
                });
            },
            events: function () {
                $(".select2-roles").on("change", function () {
                    //Si estado es falso , cambio por UI
                    let children = $(this).children("option:selected");
                    let isTeacher = false;
                    for (var i = 0; i < children.length; i++) {
                        if (children[i].text == "Docentes") {
                            isTeacher = true;
                        }
                    }

                    if (isTeacher) {
                        $("#dedicationContainer").css("display", "block");
                        $("#teacherAcademicDepartmentContainer").css("display", "flex");
                        if (children.length > 1) {
                            $("#administrativeContainer").css("display", "block");
                        } else {
                            select2.dependencies.clean();
                            $("#administrativeContainer").css("display", "none");
                        }

                    } else {
                        $("#dedicationContainer").css("display", "none");
                        $("#teacherAcademicDepartmentContainer").css("display", "none");
                        if (children.length > 0) {
                            $("#administrativeContainer").css("display", "block");
                        } else {
                            select2.dependencies.clean();
                            $("#administrativeContainer").css("display", "none");
                        }
                    }
                });
            }
        },
        regimens: {
            init: function () {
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
                });
            },
            events: function () {
                $("#LaborRegime").on("change", function () {
                    select2.conditions.load();
                    select2.categories.load();
                    select2.dedications.load();
                });
            }
        },
        conditions: {
            init: function () {
                $("#LaborCondition").select2();
            },
            reset: function () {
                $("#LaborCondition").empty();
                $('#LaborCondition').html("<option value='0' disabled selected>Seleccione una Condición Laboral</option>");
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
                });
            }
        },
        categories: {
            init: function () {
                $("#LaborCategory").select2();
            },
            reset: function () {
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
                });
            }
        },
        dedications: {
            init: function () {
                $("#Dedication").select2();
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
                });
            }
        },
        userStates: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/usuario-estados/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#State").select2({
                        data: result
                    });

                    if ($("#StateDefault").val() !== "") {
                        $("#State").val($("#StateDefault").val()).trigger("change");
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
                    });
            }
        }
    }

    var datepicker = {
        init: function () {
            this.birthDate.init();
        },
        birthDate: {
            init: function () {
                $("#BirthDate").datepicker({
                    format: _app.constants.formats.datepicker
                });
            }
        }
    }   
    
    var form = {
        lock: function () {

            $("#edit-form input").attr("disabled", true);
            $("#edit-form select").attr("disabled", true);
            $("#btnSave").attr("disabled", true);
            showPageLoaderForSaving();
        },
        unlock: function () {
            $("#edit-form input").attr("disabled", false);
            $("#edit-form select").attr("disabled", false);
            $("#btnSave").attr("disabled", false);
            hidePageLoader();
        },
        submit: function (formElement) {
            var formData = new FormData($(formElement).get(0));
            form.lock();
            $.ajax({
                type: "POST",
                data: formData,
                contentType: false,
                processData: false,
                url: $(formElement).attr("action").proto().parseURL()
            })
            .done(function (result) {
                form.unlock();
                showToastrSuccess();
            })
            .fail(function (e) {
                form.unlock();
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
        },
        reset: function() {
            validate.form.resetForm();
        }
    };

    var events = {
        init: function () {
            $("#Dni").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });


            $("#PhoneNumber").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });
            $("#PhoneNumber2").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });

        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
            fileInput.init();
            datepicker.init();
            validate.init();
        }
    }
}();

$(function () {
    userForm.init();
});
