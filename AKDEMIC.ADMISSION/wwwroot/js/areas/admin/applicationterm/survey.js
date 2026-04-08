var survey = function () {

    var ApplicationTermId = $("#ApplicationTermId").val();
    var SurveyId = $("#Id").val();

    var questions = {
        load: function () {
            mApp.block("#section_container", {
                message: "Cargando preguntas..."
            });

            $.ajax({
                url: `/admin/procesos-admision/gestion/${ApplicationTermId}/cuestionario/preguntas`,
                type: "GET",
                dataType: "HTML"
            })
                .done(function (e) {
                    $("#section_container").html(e);
                })
                .fail(function (e) {
                    toastr.error(e.responseText, _app.constants.toastr.title.error);
                })
                .always(function () {
                    mApp.unblock("#section_container");
                })
        },
        events: {
            onAddQuestion: function () {
                $("#section_container").on("click", ".add-question", function () {
                    modal.question.add.show();
                });
            },
            onAddAnswer: function () {
                $("#add-answer").on("click", function () {
                    var divAnswer = $(".div_answer");
                    if (divAnswer.length < 5) {
                        var htmldata = `<div class="form-group col-lg-12 div_answer" style="display:flex;"><input class="form-control m-input" value="" hidden/><input class="form-control m-input answer" style="margin-right: 10px;" required><button class="btn btn-danger btn-sm m-btn--icon delete-answer" type="button" onclick="this.parentNode.outerHTML = \'\';"><span><i class="la la-trash"></i></span></button></div>`;
                        var e = document.createElement('div');
                        e.innerHTML = htmldata;
                        document.getElementById("question-answers").appendChild(e.firstChild);
                    } else {
                        toastr.error("Solo se pueden agregar 5 preguntas como máximo.", "Error!");
                    }
                });
            },
            onHidden: function () {
                modal.question.object.on('hidden.bs.modal', function (e) {
                    modal.question.form.object.resetForm();
                    modal.question.object.find("[name='Type']").val(1).trigger("change");
                    modal.question.object.find("[name='Description']").val("");
                    $("#question-answers").empty();
                });
            },
            onDeleteQuestion: function () {
                $("#section_container").on("click", ".delete-question", function () {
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
                                    url: `/admin/procesos-admision/gestion/${ApplicationTermId}/cuestionario/preguntas/eliminar?id=` + id,
                                })
                                    .done(function (data) {
                                        questions.load();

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
            onEditQuestion: function () {
                $("#section_container").on("click", ".edit-question", function () {
                    var id = $(this).data("id");
                    modal.question.edit.show(id);
                });
            },
            init: function () {
                this.onAddQuestion();
                this.onAddAnswer();
                this.onHidden();
                this.onDeleteQuestion();
                this.onEditQuestion();
            }
        },
        init: function () {
            questions.load();
            questions.events.init();
        }
    };

    var modal = {
        question: {
            object: $("#question_modal"),
            form: {
                object: $("#question_form").validate({
                    submitHandler: function (formElement, e) {

                        var formData = new FormData(formElement);

                        var type = modal.question.object.find("[name='Type']").val();

                        if (type === "2") {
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
                                formData.append(`SurveyAnswers[${i}].Description`, currentValue);
                            }
                        }

                        var $btn = modal.question.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            modal.question.object.modal("hide");
                            questions.load();
                            swal({
                                type: "success",
                                title: "Hecho!",
                                confirmButtonText: "Aceptar",
                                text: "Pregunta agregada con éxito."
                            });
                        }).fail(function (e) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        })
                            .always(function () {
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            })
                    }
                })
            },
            add: {
                show: function () {
                    modal.question.object.modal("toggle");
                    $("#question_form").attr("action", `/admin/procesos-admision/gestion/${ApplicationTermId}/cuestionario/preguntas/crear`);
                }
            },
            edit: {
                show: function (questionId) {
                    modal.question.object.find(":input").attr("disabled", true);
                    modal.question.object.modal("toggle");
                    $("#question_form").attr("action", `/admin/procesos-admision/gestion/${ApplicationTermId}/cuestionario/preguntas/editar`);

                    $.ajax({
                        url: `/admin/procesos-admision/gestion/${ApplicationTermId}/cuestionario/preguntas/get?id=` + questionId,
                        type: "GET"
                    })
                        .done(function (data) {
                            console.log(data);
                            modal.question.object.find("[name='Type']").val(data.type).trigger("change");
                            modal.question.object.find("[name='Description']").val(data.description);
                            modal.question.object.find("[name='Id']").val(data.id);

                            for (var i = 0; i < data.answers.length; i++) {
                                $("#add-answer").click();
                                $($(".answer")[i]).val(data.answers[i].description);
                            }

                            modal.question.object.find(":input").attr("disabled", false);
                        })
                        .fail(function (e) {
                            toastr.error("No se encontró la pregunta seleccionada", "Error!");
                        });
                }
            }
        },
        init: function () {

        }
    };

    var select2 = {
        types: {
            load: function () {
                modal.question.object.find("[name='Type']").select2({
                    minimumResultsForSearch: -1
                });
            },
            onChange: function () {
                modal.question.object.find("[name='Type']").on("change", function () {
                    var value = $(this).val();
                    if (value === "1") {
                        modal.question.object.find(".div_with_answers").addClass("d-none");
                    } else {
                        modal.question.object.find(".div_with_answers").removeClass("d-none");
                    }
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        init: function () {
            select2.types.init();
        }
    }

    return {
        init: function () {
            questions.init();
            select2.init();
        }
    }
}();

$(() => {
    survey.init();
});
