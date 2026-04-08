var SimulationQuestion = function() {
    var formCreateValidate = null;
    var formEditValidate = null;
    var answerValidate = null;
    var questionDatatable = null;
    var answersDatatable = null;
    var selectedArea = null;
    var isInEdit = false;

    var options = {
        search: {
            input: $("#search"),
        },
        data: {
            source: {
                read: {
                    method: "GET",
                    url: "/admin/preguntas-simulacion/get".proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "subject",
                title: "Asignatura",
                width: 180
            },
            {
                field: "subjectArea",
                title: "Área",
                width: 200
            },
            {
                field: "question",
                title: "Pregunta",
                width: 500
            },
            {
                field: "options",
                title: "Opciones",
                width: 220,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var template = "";
                    template += `<button class=\"btn btn-info btn-sm m-btn m-btn--icon btn-edit\" data-id=\"${row.id}\"><span><i class="la la-edit"></i><span> Editar</span></span></button> `;
                    template += `<button class=\"btn btn-danger btn-sm m-btn m-btn--icon btn-delete\" data-id=\"${row.id}\"><span><i class="la la-trash"></i><span> Eliminar</span></span></button>`;
                    return template;
                }
            },
            {
                field: "answers",
                title: "Respuestas",
                width: 180,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var template = "";
                    template += `<button class=\"btn btn-brand btn-sm m-btn m-btn--icon btn-detail\" data-id=\"${row.id}\"><span><i class="la la-list-alt"></i><span> Opciones</span></span></button> `;
                    return template;
                }
            }
        ]
    };

    var answerOptions = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: "/admin/respuestas/get".proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "answer",
                title: "Respuesta<br/><b>(Marcar correcta)</b>",
                template: function(row) {
                    return `<label class="m-radio m-radio--state-brand"><input name="correctAnswer" type="radio" value="${
                        row.id}" ${row.correct ? "checked" : ""} />${row.answer}<span></span></label>`;
                }
            },
            {
                field: "options",
                title: "Opciones",
                sortable: false,
                filterable: false,
                template: function (row) {
                    var template = "";
                    template += `<button class=\"btn btn-info btn-sm m-btn m-btn--icon btn-edit\" data-id=\"${row.id}\"><span><i class="la la-edit"></i><span> Editar</span></span></button> `;
                    template += `<button class=\"btn btn-danger btn-sm m-btn m-btn--icon btn-delete\" data-id=\"${row.id}\"><i class="la la-trash"></i></button>`;
                    return template;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (questionDatatable !== null) {
                questionDatatable.destroy();
                questionDatatable = null;
            }
            options.data.source.read.url = `/admin/preguntas-simulacion/get?sid=${$("#filterSubject").val()}&said=${$("#filterSubjectArea").val()}`.proto().parseURL();
            questionDatatable = $("#questions-datatable").mDatatable(options);
            this.initEvents();
        },
        initEvents: function () {
            $(".btn-add").on("click",
                function() {
                    form.load.create();
                });

            questionDatatable.on("click",
                ".btn-edit",
                function() {
                    var id = $(this).data("id");
                    form.load.edit(id);
                });

            questionDatatable.on("click",
                ".btn-delete",
                function() {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La pregunta será eliminada permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: "/admin/preguntas-simulacion/eliminar/post".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        questionDatatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La pregunta ha sido eliminada con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al intentar eliminar la sede"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

            questionDatatable.on("click",
                ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    form.load.answers(id);
                });
        },
        answers: {
            init: function () {
                if (answersDatatable !== null) {
                    answersDatatable.destroy();
                    answersDatatable = null;
                }
                answerOptions.data.source.read.url =
                    `/admin/preguntas-simulacion/${$("#SimulationAnswer_SimulationQuestionId").val()}/respuestas/get`.proto().parseURL();
                answersDatatable = $("#answers-datatable").mDatatable(answerOptions);
                this.initEvents();
            },
            initEvents: function() {
                answersDatatable.on("click",
                    ".btn-edit",
                    function () {
                        mApp.blockPage();
                        var id = $(this).data("id");
                        var btn = $(this).get(0);
                        $.ajax({
                            url: `/admin/preguntas-simulacion/${$("#SimulationAnswer_SimulationQuestionId").val()
                                }/respuestas/${id}/get`.proto().parseURL()
                        })
                            .always(function() {
                                mApp.unblockPage();
                            })
                            .done(function (result) {
                                var formElements = $("#answer-form").get(0).elements;
                                formElements["SimulationAnswer_Id"].value = result.id;
                                formElements["SimulationAnswer_Answer"].value = result.answer;
                                formElements["SimulationAnswer_SimulationQuestionId"].value = result.questionId;
                                form.change.answers.toEdit();
                                datatable.answers.select(btn);
                        });
                    });

                answersDatatable.on("click",
                    ".btn-delete",
                    function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La respuesta será eliminada permanentemente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarla",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/admin/preguntas-simulacion/${$("#SimulationAnswer_SimulationQuestionId").val()}/respuestas/eliminar/post`
                                            .proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            aid: id
                                        },
                                        success: function (result) {
                                            answersDatatable.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La respuesta ha sido eliminada con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar el pabellón"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });

                answersDatatable.on("change",
                    "input[name=correctAnswer]",
                    function () {
                        var value = $(this).val();
                        $.ajax({
                            url: `/admin/preguntas-simulacion/${$("#SimulationAnswer_SimulationQuestionId").val()
                                }/respuestas/correcta/editar/post`.proto().parseURL(),
                            type: "POST",
                            data: {
                                aid: value
                            }
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#answer_msg_txt").html(e.responseText);
                            else $("#answer_msg_txt").html(_app.constants.ajax.message.error);
                            $("#answer_msg").removeClass("m--hide").show();
                        });
                    });
            },
            select: function (btn) {
                var tr = btn.parentElement.parentElement.parentElement;
                var iseven = tr.classList.contains("m-datatable__row--even");
                if (iseven) {
                    $(tr).removeClass("m-datatable__row--even").addClass("bg-selected")
                        .addClass("even-selected").removeClass("m-datatable__row--hover");
                } else {
                    $(tr).addClass("bg-selected").removeClass("m-datatable__row--hover");
                }
                answersDatatable.on("mouseover", ".bg-selected", function (e) {
                    e.preventDefault();
                    $(this).addClass("bg-selected").removeClass("m-datatable__row--hover");
                });
                $(tr.parentElement).find(".btn").attr("disabled", true);
            }
        }
    };

    var form = {
        submit: {
            create: function(formElement) {
                var data = $(formElement).serialize();
                $("#question-create-form").find(".btn-submit").addLoader();
                $("#question-create-form input").attr("disabled", true);
                $("#question-create-form select").attr("disabled", true);
                $("#question-create-form textarea").attr("disabled", true);

                $.ajax({
                        data: data,
                        type: "POST",
                        url: "/admin/preguntas-simulacion/crear/post".proto().parseURL()
                    })
                    .always(function() {
                        $("#question-create-form .btn-submit").removeLoader();
                        $("#question-create-form input").attr("disabled", false);
                        $("#question-create-form select").attr("disabled", false);
                        $("#question-create-form textarea").attr("disabled", false);
                    })
                    .done(function() {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#question-create-modal").modal("hide");
                        questionDatatable.reload();
                    })
                    .fail(function(e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#question_create_msg_txt").html(e.responseText);
                        else $("#question_create_msg_txt").html(_app.constants.ajax.message.error);
                        $("#question_create_msg").removeClass("m--hide").show();
                    });
            },
            edit: function(formElement) {
                var data = $(formElement).serialize();
                $("#question-edit-form").find(".btn-submit").addLoader();
                $("#question-edit-form input").attr("disabled", true);
                $("#question-edit-form select").attr("disabled", true);
                $("#question-create-form textarea").attr("disabled", true);
                $.ajax({
                        data: data,
                        type: "POST",
                        url: "/admin/preguntas-simulacion/editar/post".proto().parseURL()
                    })
                    .always(function() {
                        $("#question-edit-form .btn-submit").removeLoader();
                        $("#question-edit-form input").attr("disabled", false);
                        $("#question-edit-form select").attr("disabled", false);
                        $("#question-create-form textarea").attr("disabled", false);
                    })
                    .done(function() {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#question-edit-modal").modal("hide");
                        questionDatatable.reload();
                    })
                    .fail(function(jqXhr, textStatus, e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#question_edit_msg_txt").html(e.responseText);
                        else $("#question_edit_msg_txt").html(_app.constants.ajax.message.error);
                        $("#question_edit_msg").removeClass("m--hide").show();
                    });
            },
            answer: {
                create: function(formElement) {
                    var data = $(formElement).serialize();
                    $("#answer-form").find(".btn-submit").addLoader();
                    $("#answer-form input").attr("disabled", true);
                    $("#answer-form textarea").attr("disabled", true);
                    $.ajax({
                            data: data,
                            type: "POST",
                            url: `/admin/preguntas-simulacion/${$("#SimulationAnswer_SimulationQuestionId").val()}/respuestas/crear/post`.proto().parseURL()
                        })
                        .always(function() {
                            $("#answer-form").find(".btn-submit").removeLoader();
                            $("#answer-form input").attr("disabled", false);
                            $("#answer-form textarea").attr("disabled", false);
                        })
                        .done(function() {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            answersDatatable.reload();
                        })
                        .fail(function(e) {
                            //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#answer_msg_txt").html(e.responseText);
                            else $("#answer_msg_txt").html(_app.constants.ajax.message.error);
                            $("#answer_msg").removeClass("m--hide").show();
                        });
                },
                edit: function(formElement) {
                    var data = $(formElement).serialize();
                    $("#answer-form").find(".btn-submit").addLoader();
                    $("#answer-form input").attr("disabled", true);
                    $.ajax({
                            data: data,
                            type: "POST",
                            url: `/admin/preguntas-simulacion/${$("#SimulationAnswer_SimulationQuestionId").val()}/respuestas/editar/post`.proto().parseURL()
                        })
                        .always(function() {
                            $("#answer-form").find(".btn-submit").removeLoader();
                            $("#answer-form input").attr("disabled", false);
                        })
                        .done(function() {
                            toastr.success(_app.constants.toastr.message.success.task,
                                _app.constants.toastr.title.success);
                            answersDatatable.reload();
                            form.change.answers.toCreate();
                        })
                        .fail(function(e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#answer_msg_txt").html(e.responseText);
                            else $("#answer_msg_txt").html(_app.constants.ajax.message.error);
                            $("#answer_msg").removeClass("m--hide").show();
                        });
                }
            }
        },
        load: {
            create: function() {
                $("#question-create-modal").modal("show");
                $("#question-create-modal").one("hidden.bs.modal",
                    function() {
                        form.reset.create();
                    });
            },
            edit: function(id) {
                mApp.blockPage();
                $.ajax({
                        url: `/admin/preguntas-simulacion/${id}/get`.proto().parseURL()
                    })
                    .always(function() {
                        mApp.unblockPage();
                    })
                    .done(function(result) {
                        var formElements = $("#question-edit-form").get(0).elements;
                        formElements["Edit_Id"].value = result.id;
                        formElements["Edit_Question"].value = result.question;
                        $("#Edit_SimulationSubjectId").val(result.subjectId).trigger("change");
                        selectedArea = result.areaId;
                        $("#question-edit-modal").modal("show");
                        $("#question-edit-modal").one("hidden.bs.modal",
                            function() {
                                form.reset.edit();
                            });
                    })
                    .fail(function() {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
            answers: function(id) {
                var formElements = $("#answer-form").get(0).elements;
                formElements["SimulationAnswer_SimulationQuestionId"].value = id;
                $("#question-answers-modal #modal-title").text("Respuestas");
                $("#question-answers-modal").modal("show");
                $("#btnCancelEdit").hide();
                $("#question-answers-modal").one("shown.bs.modal",
                    function() {
                        datatable.answers.init();
                    });
                $("#question-answers-modal").one("hidden.bs.modal",
                    function () {
                        form.reset.answer();
                        form.change.answers.toCreate();
                        if (answersDatatable != null) {
                            answersDatatable.destroy();
                            answersDatatable = null;
                        }
                    });
            }
        },
        reset: {
            create: function() {
                formCreateValidate.resetForm();
                $("#question-create-form").addClass("m--hide").hide();
            },
            edit: function() {
                formEditValidate.resetForm();
                $("#question-edit-form").addClass("m--hide").hide();
            },
            answer: function() {
                answerValidate.resetForm();
                $("#answer-form-form").addClass("m--hide").hide();
            }
        },
        change: {
            answers: {
                toEdit: function () {
                    isInEdit = true;
                    $("#btnCancelEdit").show();
                    $("#btnCancelEdit").one("click", function () {
                        form.change.answers.toCreate();
                    });
                    $("#btnSaveAnswer").html("<span><i class=\"la la-save\"></i><span>Guardar</span></span>");
                },
                toCreate: function () {
                    isInEdit = false;
                    var questionId = $("#SimulationAnswer_SimulationQuestionId").val();
                    answerValidate.resetForm();
                    $("#SimulationAnswer_SimulationQuestionId").val(questionId);
                    $("#btnCancelEdit").hide();
                    $("#btnSaveAnswer").html("<span><i class=\"la la-plus\"></i><span>Agregar</span></span>");
                    $("#answers-datatable tr").find(".btn").attr("disabled", false);
                    var selectedtr = $("#answers-datatable tr.bg-selected").get(0);
                    if (selectedtr !== undefined) {
                        var iseven = selectedtr.classList.contains("even-selected");
                        $("#answers-datatable tr.bg-selected").removeClass("bg-selected").addClass(iseven ? "m-datatable__row--even" : "");
                    }
                }
            }
        }
    };

    var validate = {
        init: function() {
            formCreateValidate = $("#question-create-form").validate({
                rules: {
                    'Add.Question': {
                        maxlength: 500
                    }
                },
                submitHandler: function (formElement, e) {

                    e.preventDefault();
                    form.submit.create(formElement);
                }
            });

            formEditValidate = $("#question-edit-form").validate({
                rules: {
                    'Edit.Question': {
                        maxlength: 500
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit(formElement);
                }
            });

            answerValidate = $("#answer-form").validate({
                submitHandler: function(formElement, e) {
                    e.preventDefault();
                    if (!isInEdit)
                        form.submit.answer.create(formElement);
                    else
                        form.submit.answer.edit(formElement);
                }
            });
        }
    };

    var select2 = {
        init: function () {
            this.subjects.init();
            this.areas.initEvents();
        },
        subjects: {
            init: function() {
                $.ajax({
                        url: "/asignaturas/get".proto().parseURL()
                    })
                    .done(function(result) {
                        $(".select2-subjects").select2({
                            data: result.items,
                            placeholder: "Asignaturas"
                        }).on("change",
                            function () {
                                var targetId = $(this).attr("id").replace("Subject", "SubjectArea");
                                select2.areas.init(`#${targetId}`, $(this).val());
                            }).trigger("change");
                    });
            }
        },
        areas: {
            initEvents: function () {
                $("#filterSubjectArea").on("change",
                    function() {
                        datatable.init();
                    });
            },
            init: function (selectorId, id) {
                $(selectorId).prop("disabled", true);
                $.ajax({
                        url: `/asignaturas/${id}/areas/get`.proto().parseURL()
                    })
                    .done(function(result) {
                        $(selectorId).empty();
                        if (selectorId === "#filterSubjectArea") {
                            result.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                        }
                        $(selectorId).select2({
                            data: result.items,
                            placeholder: "Áreas"
                        });
                        if ((selectorId === "#filterSubjectArea" && result.items.length > 1) || selectorId !== "#filterSubjectArea") {
                            $(selectorId).prop("disabled", false);
                        }
                        if (selectorId === "#Edit_SimulationSubjectAreaId" && selectedArea !== null) {
                            $(selectorId).val(selectedArea);
                            selectedArea = null;
                        }
                        $(selectorId).trigger("change");
                    });
            }
        }
};

    return {
        init: function () {
            validate.init();
            select2.init();
        }
    }
}();

$(function() {
    SimulationQuestion.init();
});