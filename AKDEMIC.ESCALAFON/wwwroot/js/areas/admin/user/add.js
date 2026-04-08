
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
        academicDepartments:{
            init: function(){
                this.load();
            },
            load: function (){
                $.ajax({
                    url: ("/departamento-academico/get").proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#AcademicDepartmentId").select2({
                        data: result
                    });
                });
            }
        },       
        dependencies: {
            init: function () {
                this.load();
            },
            clean: function () {
                $("#Dependencies option:selected").prop("selected", false).trigger("change");
            },
            load: function () {
                $.ajax({
                    url: (`/dependencias/v2/get`).proto().parseURL(),
                    type: "GET",
                }).done(function (result) {
                    $("#Dependencies").select2({
                        placeholder: "Dependencias",
                        data: result
                    });
                });
            }
        },
        roles: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                showPageLoaderForLoading();
                $.ajax({
                    url: ("/roles/get/v2").proto().parseURL()
                }).always(function () {
                    hidePageLoader();
                }).done(function (result) {
                    $(".select2-roles").select2({
                        placeholder: _app.sharedLocalizer.other.roles,
                        minimumInputLength: 0,
                        data: result.items
                    });
                });
            },
            events: function () {
                $(".select2-roles").on("change", function () {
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
                    function(e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;
                        // FileReader support
                        if (FileReader && files && files.length) {
                            var fr = new FileReader();
                            fr.onload = function() {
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
                }).one("show", function () {
                    $(this).val("01/01/1990").datepicker("update").trigger("change");
                });
            }
        }
    }

    var form = {
        lock: function () {
            $("#add-form input").attr("disabled", true);
            $("#add-form select").attr("disabled", true);
            $("#btnSave").attr("disabled", true);
            showPageLoaderForSaving();
        },
        unlock: function () {
            $("#add-form input").attr("disabled", false);
            $("#userName").attr("disabled", true);
            $("#add-form select").attr("disabled", false);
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
                var id = result.id;
                location.href = `/admin/usuarios/${id}/detalle`.proto().parseURL();
            })
            .fail(function (e) {
                form.unlock();
                showToastrFail(e.responseText);
            });           
        }
    }

   
    var validate = {
        init: function() {
            $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };


    var searchDni = {
        init: function () {
            this.search.init();
        },
        search: {
            init: function () {
                this.events();
            },
            events: function () {
                $(".search-dni").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    var dni = $("#dnitosearch").val();
                    if (dni.length == 0) {
                        toastr.error("Ingrese un DNI en la caja de busqueda", _app.constants.toastr.title.error);
                        $btn.removeLoader();
                        return;
                    }
                        
                    $.ajax({
                        url: `/admin/usuarios/${dni}/buscar`.proto().parseURL(),
                        type: "GET"
                    }).done(function (result, responseText, jqXHR) {
                        if (jqXHR.status == 204) {
                            toastr.error("No se encontró contenido", _app.constants.toastr.title.error);
                            return;
                        }

                        if (result != undefined) {
                            $("#add-form input[name=Name]").val(result.name);
                            $("#current-picture").attr("src", 'data:image/png;base64,' + result.picture);
                            $("#add-form input[name=PaternalSurname]").val(result.paternalSurname);
                            $("#add-form input[name=MaternalSurname]").val(result.maternalSurname);
                            $("#add-form input[name=Dni]").val(dni);
                            $("#add-form input[name=PictureBase64Pide]").val(result.picture);
                        }


                        $btn.removeLoader();
                    }).fail(function (error) {
                        var errorMessage = _app.constants.toastr.message.error.task;
                        if (error.responseText != null && error.responseText != 'undefined' && error.responseText != '') {
                            errorMessage = error.responseText;
                        }
                        toastr.error(errorMessage, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                        $btn.removeLoader();
                    }).always(function () {
                        $btn.removeLoader();
                    });
                });
            }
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
            searchDni.init();
        }
    }

}();


$(function() {
    userForm.init();
});
