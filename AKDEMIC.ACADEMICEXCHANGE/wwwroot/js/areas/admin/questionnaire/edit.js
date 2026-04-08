var add = function () {

    var form = {
        object: $("#edit_questionnaire"),
        events: {
            validate: function () {
                form.object.validate({
                    rules: {
                        Description: {
                            required: true,
                            maxlength: 200
                        }
                    },
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.events.submit(formElement);
                    }
                });
            },
            submit: function (formElement) {
                var formData = new FormData(formElement);
                form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                $("#Description").attr("disabled", true);
                $.ajax({
                    url: `/admin/formularios/editar`,
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        toastr.success("Datos generales actualizados.", "Hecho!");
                    })
                    .fail(function (jqXHR) {
                        toastr.error("Error al agregar la pregunta.", "Error!");
                    })
                    .always(function () {
                        form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        $("#Description").attr("disabled", false);
                    });
            },
            init: function () {
                this.validate();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var select2 = {
        typeOfQuestions: {
            events: {
                onChange: function () {
                    modals.newQuestion.form.find("[name='Type']").on("change", function () {
                        var value = $(this).val();
                        if (value === '1') {
                            modals.newQuestion.form.find(".div_with_answers").addClass("d-none");
                            modals.newQuestion.form.find(".description-div").removeClass("d-none");
                            modals.newQuestion.form.find(".type-description-div").removeClass("d-none");
                        } else if (value === '2') {
                            modals.newQuestion.form.find(".div_with_answers").removeClass("d-none");
                            modals.newQuestion.form.find(".description-div").removeClass("d-none");
                            modals.newQuestion.form.find(".type-description-div").addClass("d-none");
                        } else if (value === '3') {
                            modals.newQuestion.form.find(".div_with_answers").removeClass("d-none");
                            modals.newQuestion.form.find(".description-div").removeClass("d-none");
                            modals.newQuestion.form.find(".type-description-div").addClass("d-none");
                        } else if (value === '4') {
                            modals.newQuestion.form.find(".div_with_answers").addClass("d-none");
                            modals.newQuestion.form.find(".description-div").removeClass("d-none");
                            modals.newQuestion.form.find(".type-description-div").addClass("d-none");
                        } else {
                            modals.newQuestion.form.find(".description-div").addClass("d-none");
                            modals.newQuestion.form.find(".div_with_answers").addClass("d-none");
                            modals.newQuestion.form.find(".type-description-div").addClass("d-none");

                        }
                    });

                    modals.editQuestion.form.find("[name='Type']").on("change", function () {
                        var value = $(this).val();
                        if (value === '1') {
                            modals.editQuestion.form.find(".div_with_answers").addClass("d-none");
                            modals.editQuestion.form.find(".description-div").removeClass("d-none");
                            modals.editQuestion.form.find(".type-description-div").removeClass("d-none");
                        } else if (value === '2') {
                            modals.editQuestion.form.find(".div_with_answers").removeClass("d-none");
                            modals.editQuestion.form.find(".description-div").removeClass("d-none");
                            modals.editQuestion.form.find(".type-description-div").addClass("d-none");
                        } else if (value === '3') {
                            modals.editQuestion.form.find(".div_with_answers").removeClass("d-none");
                            modals.editQuestion.form.find(".description-div").removeClass("d-none");
                            modals.editQuestion.form.find(".type-description-div").addClass("d-none");
                        } else if (value === '4') {
                            modals.editQuestion.form.find(".div_with_answers").addClass("d-none");
                            modals.editQuestion.form.find(".description-div").removeClass("d-none");
                            modals.editQuestion.form.find(".type-description-div").addClass("d-none");
                        } else {
                            modals.editQuestion.form.find(".description-div").addClass("d-none");
                            modals.editQuestion.form.find(".div_with_answers").addClass("d-none");
                            modals.editQuestion.form.find(".type-description-div").addClass("d-none");
                        }
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function() {
                modals.newQuestion.form.find("[name='Type']").select2({
                    placeholder: "Seleccionar tipo de pregunta",
                    dropdownParent: modals.newQuestion.object,
                    minimumResultsForSearch: -1,
                    allowClear: true
                });

                modals.editQuestion.form.find("[name='Type']").select2({
                    placeholder: "Seleccionar tipo de pregunta",
                    dropdownParent: modals.editQuestion.object,
                    minimumResultsForSearch: -1,
                    allowClear: true
                });
                this.events.init();
            }
        },
        typeOfDescription: {
            events: {
                init: function () {
                    modals.newQuestion.form.find("[name='DescriptionType']").select2({
                        placeholder: "Seleccionar tipo de respuesta",
                        dropdownParent: modals.newQuestion.object,
                        minimumResultsForSearch: -1
                    });

                    modals.editQuestion.form.find("[name='DescriptionType']").select2({
                        placeholder: "Seleccionar tipo de respuesta",
                        dropdownParent: modals.editQuestion.object,
                        minimumResultsForSearch: -1
                    });
                }  
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.typeOfQuestions.init();
            this.typeOfDescription.init();
        }
    };

    var sections = {
        object: $("#section_container"),
        events: {
            getData: function () {
                $.ajax({
                    url: `/admin/formulario/get-secciones/${$("#Id").val()}/${$("#action").val()}`,
                    type: "GET"
                })
                    .done(function (data) {
                        sections.object.html(data);
                    })
                    .always(function () {
                        mApp.unblock(sections.object);
                    });

            },
            onDeleteSection: function () {
                sections.object.on("click", ".delete-section", function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará la sección seleccionada.",
                        text: "¿Seguro que desea eliminarla?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/formulario/eliminar-seccion?id=` + id,
                                })
                                    .done(function (data) {
                                        sections.events.getData();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Sección eliminada satisfactoriamente.",
                                            confirmButtonText: "Aceptar"
                                        });
                                    })
                                    .fail(function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    });

                            });
                        }
                    });
                });
            },
            onDeleteQuestion: function () {
                sections.object.on("click", ".delete-question", function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará la pregunta seleccionada.",
                        text: "¿Seguro que desea eliminarla?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/formulario/eliminar-pregunta?id=` + id,
                                })
                                    .done(function (data) {
                                        sections.events.getData();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Pregunta eliminada satisfactoriamente.",
                                            confirmButtonText: "Aceptar"
                                        });
                                    })
                                    .fail(function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    });
                            });
                        }
                    });
                });
            },
            init: function () {
                this.getData();
                this.onDeleteSection();
                this.onDeleteQuestion();
            }
        },
        init: function () {
            mApp.block(sections.object, {
                message: "Cargando Secciones...",
                size: "lg"
            });
            this.events.init();
        }
    };

    var modals = {
        newSection: {
            object: $("#new_section_modal"),
            form: $("#form_new_section"),
            events: {
                validate: function () {
                    modals.newSection.form.validate({
                        rules: {
                            Title: {
                                required: true,
                                maxlength: 30
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modals.newSection.events.submit(formElement);
                        }
                    });
                },
                onHidden: function () {
                    modals.newSection.object.on('hidden.bs.modal', function (e) {
                        modals.newSection.object.find("[name='Title']").val("");
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    modals.newSection.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/admin/formulario/agregar-seccion",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modals.newSection.object.modal("hide");
                            sections.events.getData();
                            toastr.success("Sección Agregada","Hecho");
                        })
                        .fail(function (e) {
                            toastr.error(e.responseText, "Error!");
                        })
                        .always(function () {
                            modals.newSection.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                init: function () {
                    modals.newSection.form.find("[name='QuestionnaireId']").val($("#Id").val());
                    this.validate();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        newQuestion: {
            object: $("#new_question_modal"),
            form: $("#form_new_question"),
            events: {
                validate: function () {
                    modals.newQuestion.form.validate({
                        rules: {
                            Type: {
                                required: true
                            },
                            Description: {
                                required: true,
                                maxlength: 200
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modals.newQuestion.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var type = modals.newQuestion.form.find("[name='Type']").val();
                    var formData = new FormData(formElement);
                    if (type === '2' || type === '3') {
                        var divAnswer = $(".answer");
                        if (divAnswer.length === 0 || divAnswer.length === 1) {
                            toastr.error("Es necesario ingresar por lo menos 2 respuestas.", "Error!");
                            return;
                        }

                        for (var i = 0; i < divAnswer.length; i++) {
                            var currentValue = $(divAnswer[i]).val();

                            if (currentValue === '') {
                                toastr.error("Es necesario ingresar las respuestas.", "Error!");
                                return;
                            }
                            formData.append(`Answers[${i}].Description`, currentValue);
                        }
                    }
                    modals.newQuestion.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: `/admin/formulario/nueva-pregunta`,
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            toastr.success("La pregunta ha sido agregada satisfactoriamente.", "Hecho!");
                            sections.events.getData();
                            modals.newQuestion.object.modal('hide');
                        })
                        .fail(function (e) {
                            toastr.error(e.responseText, "Error!");
                        }).
                        always(function () {
                            modals.newQuestion.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        })

                },
                onShow: function () {
                    sections.object.on("click", ".add-question", function () {
                        var sectionId = $(this).data("id");
                        modals.newQuestion.form.find("[name='QuestionnaireSectionId']").val(sectionId);
                        $('#new_question_modal').modal('show');
                    });
                },
                onHidden: function () {
                    modals.newQuestion.object.on('hidden.bs.modal', function (e) {
                        modals.newQuestion.object.find("[name='Type']").val(null).trigger("change");
                        modals.newQuestion.object.find("[name='Description']").val("");
                        $("#question-answers").empty();
                    });
                },
                onAddAnswer: function () {
                    $("#add-answer").on("click", function () {
                        var divAnswer = $(".div_answer");
                        if (divAnswer.length < 5) {
                            var htmldata = '<div class="form-group col-lg-12 div_answer" style="display:flex;"><input class="answerId" value="" hidden/><input class="form-control m-input answer" style="margin-right: 10px;" required><button class="btn btn-danger btn-sm m-btn--icon delete-answer" type="button" onclick="this.parentNode.outerHTML = \'\';"><span><i class="la la-trash"></i></span></button></div>';
                            var e = document.createElement('div');
                            e.innerHTML = htmldata;
                            document.getElementById("question-answers").appendChild(e.firstChild);
                        } else {
                            toastr.error("Solo se pueden agregar 5 preguntas como máximo.", "Error!");
                        }
                    });
                },
                init: function () {
                    this.validate();
                    this.onShow();
                    this.onHidden();
                    this.onAddAnswer();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        editQuestion: {
            object: $("#edit_question_modal"),
            form: $("#form_edit_question"),
            events: {
                validate: function () {
                    modals.editQuestion.form.validate({
                        rules: {
                            Type: {
                                required: true
                            },
                            Description: {
                                required: true,
                                maxlength: 200
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modals.editQuestion.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var type = modals.editQuestion.form.find("[name='Type']").val();
                    var formData = new FormData(formElement);
                    if (type === '2' || type === '3') {
                        var divAnswer = $(".answer");
                        if (divAnswer.length === 0 || divAnswer.length === 1) {
                            toastr.error("Es necesario ingresar por lo menos 2 respuestas.", "Error!");
                            return;
                        }

                        for (var i = 0; i < divAnswer.length; i++) {
                            var currentValue = $(divAnswer[i]).val();

                            if (currentValue === '') {
                                toastr.error("Es necesario ingresar las respuestas.", "Error!");
                                return;
                            }
                            formData.append(`Answers[${i}].Description`, currentValue);
                        }
                    }
                    modals.editQuestion.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: `/admin/formulario/actualizar-pregunta`,
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            toastr.success("La pregunta ha sido actualizada satisfactoriamente.", "Hecho!");
                            sections.events.getData();
                            modals.editQuestion.object.modal('hide');
                        })
                        .fail(function (e) {
                            toastr.error(e.responseText, "Error!");
                        }).
                        always(function () {
                            modals.editQuestion.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });

                },
                onHidden: function () {
                    modals.editQuestion.object.on('hidden.bs.modal', function (e) {
                        modals.editQuestion.object.find("[name='Type']").val(null).trigger("change");
                        modals.editQuestion.object.find("[name='DescriptionType']").val(null).trigger("change");
                        modals.editQuestion.object.find("[name='Description']").val("");
                        $("#question-answers-edit").empty();
                    });
                },
                onAddAnswer: function () {
                    $("#add-answer-edit").on("click", function () {
                        var divAnswer = $(".div_answer");
                        if (divAnswer.length < 5) {
                            var htmldata = '<div class="form-group col-lg-12 div_answer" style="display:flex;"><input class="answerId" value="" hidden/><input class="form-control m-input answer" style="margin-right: 10px;" required><button class="btn btn-danger btn-sm m-btn--icon delete-answer" type="button" onclick="this.parentNode.outerHTML = \'\';"><span><i class="la la-trash"></i></span></button></div>';
                            var e = document.createElement('div');
                            e.innerHTML = htmldata;
                            document.getElementById("question-answers-edit").appendChild(e.firstChild);
                        } else {
                            toastr.error("Solo se pueden agregar 5 preguntas como máximo.", "Error!");
                        }
                    });
                },
                onShow: function () {
                    sections.object.on("click", ".edit-question", function () {

                        modals.editQuestion.form.find("[name='Type']").attr("disabled", true);
                        modals.editQuestion.form.find("[name='DescriptionType']").attr("disabled", true);
                        modals.editQuestion.form.find("[name='Description']").attr("disabled", true);
                        modals.editQuestion.form.find("button[type='submit']").attr("disabled", true);
                        modals.editQuestion.form.find("button[type='submit']").attr("disabled", true);

                        var questionId = $(this).data("id");
                        modals.editQuestion.object.modal('show');

                        $.ajax({
                            url: "/admin/formulario/get-pregunta?id=" + questionId,
                            type: "GET"
                        })
                            .done(function (data) {
                                console.log(data);
                                modals.editQuestion.form.find("[name='Type']").val(data.type).trigger("change");
                                modals.editQuestion.form.find("[name='Description']").val(data.description);
                                modals.editQuestion.form.find("[name='Id']").val(data.id);
                                modals.editQuestion.form.find("[name='DescriptionType']").val(data.descriptionType).trigger("change");

                                for (var i = 0; i < data.answers.length; i++) {
                                    $("#add-answer-edit").click();
                                    $($(".answer")[i]).val(data.answers[i].description);
                                }

                                modals.editQuestion.form.find("[name='Type']").attr("disabled", false);
                                modals.editQuestion.form.find("[name='Description']").attr("disabled", false);
                                modals.editQuestion.form.find("button[type='submit']").attr("disabled", false);
                                modals.editQuestion.form.find("[name='DescriptionType']").attr("disabled", false);
                            })
                            .fail(function (e) {
                                toastr.error("No se encontró la pregunta seleccionada", "Error!");
                            });
                    });
                },
                init: function () {
                    this.onShow();
                    this.onAddAnswer();
                    this.onHidden();
                    this.validate();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.newSection.init();
            this.newQuestion.init();
            this.editQuestion.init();
        }
    };

    return {
        init: function () {
            modals.init();
            sections.init();
            select2.init();
            form.init();
        }
    };
}();

$(function () {
    add.init();
});