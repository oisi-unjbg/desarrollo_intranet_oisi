// CourseTerm management

var CourseTerm = function () {
    var formValidate = $("#course-term-form").validate({
        submitHandler: function () {
            var formData = new FormData(document.getElementById("course-term-form"));
            $.ajax({
                type: "POST",
                url: `${location.href}/editar/post`,
                data: formData,
                cache: false,
                contentType: false,
                processData: false,
                beforeSend: function (e) {
                    form.begin();
                    $(".custom-file").append("<div class='m--space-10'></div><div class='progress m-progress--sm'><div class='progress-bar progress-bar-striped progress-bar-animated m--bg-primary' role='progressbar'></div></div>");
                    $(".progress-bar").width("0%");
                },
                // this part is progress bar
                xhr: function () {
                    var xhr = new window.XMLHttpRequest();
                    xhr.upload.onprogress = function (evt) {
                        if (evt.lengthComputable) {
                            var percentComplete = evt.loaded / evt.total;
                            percentComplete = parseInt(percentComplete * 100);
                            $(".progress-bar").width(percentComplete + "%");
                        }
                    }
                    return xhr;
                },
                complete: function (e) {
                    form.complete();
                    $(".progress").empty().remove();
                },
                success: function (e) {
                    form.success(e);
                    $("#download-temary").show();
                },
                error: function (e) {
                    form.failure(e);
                }
            });
            return false;
        }
    });

    var form = {
        reset: function () {
            $("#form_msg").addClass("m--hide").hide();
            formValidate.resetForm();
        },
        begin: function () {
            $("form input").attr("disabled", true);
            $("#btnSaveCourseTerm").addLoader();
        },
        complete: function () {
            $("form input").attr("disabled", false);
            $("#btnSaveCourseTerm").removeLoader();
        },
        success: function (e) {
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#form_msg_txt").html(e.responseText);
            else $("#form_msg_txt").html(_app.constants.ajax.message.error);
            $("#form_msg").removeClass("m--hide").show();
        }
    }

    var load = function () {
        $("#download-temary").click(function (e) {
            window.open(location.href + "/temario/descargar");
        });
    };

    return {
        init: function () {
            load();
        },
        Form: {
            begin: function () {
                form.begin();
            },
            complete: function () {
                form.complete();
            },
            success: function (e) {
                form.success(e);
            },
            failure: function (e) {
                form.failure(e);
            }
        }
    }
}();

var Evaluation = function () {
    var datatable;
    var formCreateValidation = $("#add-evaluation-form").validate({
        submitHandler: function (e) {
            mApp.block("#add-evaluation-modal .modal-content");
            $("#btnAddEvaluation").addLoader();
            var formData = new FormData(e);
            formData.append("CourseId", $("#CourseId").val());
            formData.append("TermId", $("#TermId").val());
            $.ajax({
                url: $(e).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).done(function () {
                $(".m-alert").addClass("m--hide");
                $("#add_section_modal").modal("toggle");
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                datatable.ajax.reload();
            }).fail(function (error) {
                $("#add_form_evs_msg").html(error.responseText);
                $("#add_form_evs_msg").removeClass("m--hide").show();
            }).always(function () {
                mApp.unblock("#add-evaluation-modal .modal-content");
                $("#btnAddEvaluation").removeLoader();
            });
        }
    });

    var formEditValidation = $("#edit-evaluation-form").validate();

    var options = {
        search: {
            input: $("#searchEvaluation")
        },
        data: {
            type: "remote",
            source: {
                read: {
                    method: "GET",
                    url: (location.pathname + "/evaluaciones/get").proto().parseURL()
                },
            }
        },
        columns: [
            {
                field: "name",
                title: "Nombre",
                width: 180
            },
            {
                field: "percentage",
                title: "Porcentaje (%)",
                template: "{{percentage}} %",
                textAlign: "center",
                width: 140
            },
            {
                field: "retrievable",
                title: "Recuperable",
                width: 140,
                textAlign: "center",
                template: function (row) {
                    var status = {
                        1: { "title": "Recuperable", "class": " m-badge--success" },
                        2: { "title": "No Recuperable", "class": " m-badge--danger" }
                    };
                    var index = row.retrievable ? 1 : 2;
                    return "<span class='m-badge " + status[index].class + " m-badge--wide'>" + status[index].title + "</span>";
                }
            },
            {
                field: "options",
                title: "Opciones",
                width: 150,
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    return "<button data-id='" + row.id + "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button>" + " <button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                }
            }
        ]
    };

    var events = {
        init: function () {
            $("#add-evaluation").on("click", function () {
                create.show();
            });

            datatable.on("click", ".btn-edit", function () {
                var id = $(this).data("id");
                edit.show(id);
            });

            datatable.on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La evaluación será eliminada permanentemente",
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
                                url: location.href + "/evaluaciones/eliminar/post",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La evaluación ha sido eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Al parecer la evaluación tiene información relacionada"
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    }

    var create = {
        reset: function () {
            formCreateValidation.resetForm();
            $("#add_form_evs_msg").addClass("m--hide").hide();
        },
        show: function () {
            $("#add_evaluation_modal").modal("toggle");
            $("#add_evaluation_modal").one("hidden.bs.modal", function (e) {
                create.reset();
            });
        },
        begin: function () {
            $("div#add_evaluation_modal input").attr("disabled", true);
            $("#btnAddEvaluation").addLoader();
        },
        complete: function () {
            $("div#add_evaluation_modal input").attr("disabled", false);
            $("#btnAddEvaluation").removeLoader();
        },
        success: function (e) {
            $("#add_evaluation_modal").modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.ajax.reload();
        },
        failure: function (e) {
            toastr.success(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#add_form_evs_msg_txt").html(e.responseText);
            else $("#add_form_evs_msg_txt").html(_app.constants.ajax.message.error);
            $("#add_form_evs_msg").removeClass("m--hide").show();
        }
    }

    var edit = {
        reset: function () {
            formEditValidation.resetForm();
            $("#edit_form_evs_msg").addClass("m--hide").hide();
        },
        show: function (id) {
            $("#edit_evaluation_modal").modal("toggle");
            $("#edit_evaluation_modal").one("shown.bs.modal", function (e) {
                mApp.block("#edit_evaluation_modal .modal-content", { type: "loader", message: "Cargando..." });
                $.ajax({
                    url: "/admin/cursos/evaluaciones/" + id + "/get",
                    type: "GET",
                    success: function (result) {
                        var formElements = $("#edit-evaluation-form").get(0).elements;
                        formElements["EvaluationId"].value = id;
                        formElements["Fields_Percentage"].value = result.percentage;
                        formElements["Fields_Name"].value = result.name;
                        formElements["Fields_Retrievable"].checked = result.retrievable;
                        mApp.unblock("#edit_evaluation_modal .modal-content");
                    },
                    error: function (error) {
                        showErrorNotification();
                        mApp.unblock("#edit_evaluation_modal .modal-content");
                    }
                });
            });
            $("#edit_evaluation_modal").one("hidden.bs.modal", function () {
                edit.reset();
            });
        },
        begin: function () {
            $("div#edit_evaluation_modal input").attr("disabled", true);
            $("#btnEditEvaluation").addLoader();
        },
        complete: function () {
            $("div#edit_evaluation_modal input").attr("disabled", false);
            $("#btnEditEvaluation").removeLoader();
        },
        success: function (e) {
            $("#edit_evaluation_modal").modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.ajax.reload();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#edit_form_evs_msg_txt").html(e.responseText);
            else $("#edit_form_evs_msg_txt").html(_app.constants.ajax.message.error);
            $("#edit_form_evs_msg").removeClass("m--hide").show();
        }
    }

    return {
        Table: {
            init: function () {
                datatable = $("#evaluations-datatable").mDatatable(options);
                events.init();
            },
            adjustCellsWidth: function () {
                datatable.adjustCellsWidth();
            },
            reload: function () {
                datatable.ajax.reload();
            }
        },
        Form: {
            Create: {
                begin: function () {
                    create.begin();
                },
                complete: function () {
                    create.complete();
                },
                success: function (e) {
                    create.success(e);
                },
                failure: function (e) {
                    create.failure(e);
                }
            },
            Edit: {
                begin: function () {
                    edit.begin();
                },
                complete: function () {
                    edit.complete();
                },
                success: function (e) {
                    edit.success(e);
                },
                failure: function (e) {
                    edit.failure(e);
                }
            }
        }
    }
}();

var Section = function () {
    var datatable;
    var formCreateValidation = $("#add-section-form").validate({
        submitHandler: function (e) {
            mApp.block("#add-section-form .modal-content");
            $("#btnAddSection").addLoader();
            var formData = new FormData(e);
            console.log($("#TermId").val());
            formData.append("CourseId", $("#CourseId").val());
            formData.append("TermId", $("#TermId").val());
            $.ajax({
                url: $(e).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).done(function () {
                $(".m-alert").addClass("m--hide");
                $("#add_section_modal").modal("toggle");
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                datatable.ajax.reload();
            }).fail(function (error) {
                $("#add_form_sec_msg_txt").html(error.responseText);
                $("#add_form_sec_msg").removeClass("m--hide").show();
            }).always(function () {
                mApp.unblock("#add_section_modal .modal-content");
                $("#btnAddSection").removeLoader();
            });
        }
    });

    var formEditValidation = $("#edit-section-form").validate({
        submitHandler: function (e) {
            mApp.block("#edit_section_modal .modal-content");
            var formData = new FormData(e);
            formData.append("Fields.CourseId", $("#CourseId").val());
            formData.append("Fields.TermId", $("#TermId").val());
            $.ajax({
                url: $(e).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).done(function () {
                $(".m-alert").addClass("m--hide");
                $("#edit_section_modal").modal("toggle");
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                datatable.ajax.reload();
            }).fail(function (error) {
                if (error.responseText !== null && error.responseText !== "") $("#edit_form_sec_msg_txt").html(error.responseText);
                else $("#edit_form_sec_msg_txt").html(_app.constants.ajax.message.error);

                $("#edit_form_sec_msg").removeClass("m--hide").show();
            }).always(function () {
                mApp.unblock("#edit_section_modal .modal-content");
            });
        }
    });

    var options = {
        ajax: {
            url: (location.pathname + "/secciones/get").proto().parseURL(),
            type: "GET",
            data: function (data) {
                data.search = $("#searchSection").val();
            }
        },
        columns: [
            {
                data: "code",
                title: "Código",
                width: 80
            },
            {
                data: "teacher",
                title: "Profesor(es)",
                width: 300
            },
            {
                data: "vacancies",
                title: "Max. Vacantes",
                width: 150,
            },
            {
                data: null,
                title: "Opciones",
                width: 150,
                orderable: false, // disable sort for this column
                render: function (row) {
                    return "<button data-id='" +
                        row.id +
                        "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button>" +
                        " <button data-id='" +
                        row.id +
                        "' class='btn btn-danger btn-sm m-btn m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                }
            },
            {
                data: null,
                title: "Gestión",
                orderable: false,
                render: function (row) {
                    return "<button data-id='" +
                        row.id +
                        "' data-section='" +
                        row.code +
                        "' class='btn btn-brand btn-sm m-btn m-btn--icon btn-detail'><span><i class='la la-calendar'></i><span> Horarios </span></span></button>";
                }
            }
        ]
    };

    var events = {
        init: function () {
            $("#add-section").on("click", function () {
                create.show();
            });

            datatable.on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La sección será eliminada permanentemente",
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
                                url: location.href + "/secciones/eliminar/post",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La sección ha sido eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Al parecer la sección tiene información relacionada"
                                    });
                                }
                            });
                        });
                    }
                });
            });

            datatable.on("click", ".btn-edit", function () {
                var id = $(this).data("id");
                edit.show(id);
            });

            datatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                var section = $(this).data("section");
                ClassSchedule.show(id, section);
            });
        }
    };

    var initComponents = function () {
        $(".select2-code-section").select2({
            placeholder: "Código"
        });
        $(".select2-teachers").select2({
            placeholder: "Seleccione Profesor(es)"
        });
        $(".select2-code-section").prop("disabled", true);
        $(".select2-teachers").prop("disabled", true);

        //$.ajax({
        //    url: "/profesores/get".proto().parseURL()
        //}).done(function (result) {
        //    $(".select2-teachers").each(function (index, e) {
        //        if ($(e).attr("id") === "Fields_SelectedTeachers") {
        //            $(e).select2({
        //                placeholder: "Profesor(es)",
        //                allowClear: false,
        //                minimumInputLength: 0,
        //                width: "90%"
        //            });
        //        } else {
        //            $(e).select2({
        //                placeholder: "Seleccione Profesor(es)",
        //                minimumInputLength: 0,
        //                data: result.items
        //            });
        //        }
        //    });
        //    if (result.items) {
        //        $(".select2-teachers").prop("disabled", false);
        //    }
        //    $(".select2-teachers").val(null).trigger("change");
        //});
        $(".select2-teachers").prop("disabled", false);
        $(".select2-teachers").select2({
            ajax: {
                url: "/profesores/v2/get",
                delay: 250,
                type: 'GET',
                cache: true
            },
            placeholder: "Seleccionar profesor (es)"
        });

        $.ajax({
            url: "/admin/cursos/get/course-code".proto().parseURL()
        }).done(function (result) {
            $(".select2-code-section").each(function (index, e) {
                if ($(e).attr("id") === "Fields_SelectedTeachers") {
                    $(e).select2({
                        placeholder: "Profesor(es)",
                        allowClear: false,
                        minimumInputLength: 0,
                        width: "90%"
                    });
                } else {
                    $(e).select2({
                        placeholder: "Código",
                        minimumInputLength: 0,
                        data: result.items
                    });
                }
            });
            if (result.items) {
                $(".select2-code-section").prop("disabled", false);
            }
            $(".select2-code-section").val(null).trigger("change");
        });
    }

    var create = {
        show: function () {
            $("#add_section_modal").modal("show");
            $("#add_section_modal").on("shown.bs.modal", function (e) {
                $("#TeacherId").val(null).trigger("change");
            });
            $("#add_section_modal").on("hidden.bs.modal", function (e) {
                create.reset();
            });
        },
        reset: function () {
            formCreateValidation.resetForm();
            $("#add_form_sec_msg").addClass("m--hide").hide();
        },
        begin: function () {
            $("div#add_evaluation_modal input, div#edit_evaluation_modal select").attr("disabled", true);
            $("#btnAddSection").addLoader();
        },
        complete: function () {
            $("div#add_evaluation_modal input, div#edit_evaluation_modal select").attr("disabled", false);
            $("#btnAddSection").removeLoader();
        },
        success: function (e) {
            $("#add_section_modal").modal("hide");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.ajax.reload();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);

            if (e.responseText != null && e.responseText != "") $("#add_form_sec_msg_txt").html(e.responseText);
            else $("#add_form_sec_msg_txt").html(_app.constants.ajax.message.error);

            $("#add_form_sec_msg").removeClass("m--hide").show();
        }
    };

    var edit = {
        show: function (id) {
            $("#edit_section_modal").modal("toggle");
            $("#edit_section_modal").find(":input").attr("disabled",true);
            mApp.block("#edit_section_modal .modal-content", { type: "loader", message: "Cargando..." });
            $('#Fields_TeacherId').val(null).trigger('change');
            $.ajax({
                url: "/admin/cursos/secciones/" + id + "/get",
                type: "GET",
                dataType: "json",
                success: function (result) {
                    var formElements = $("#edit-section-form").get(0).elements;
                    formElements["SectionId"].value = id;
                    $(".select2-code-section").val(result.code).trigger("change");
                    formElements["Fields_Vacancies"].value = result.vacancies;

                    var options = [];
                    if (result.teachers != null) {
                        $.each(result.teachers, function (i, v) {
                            if (!$('#Fields_TeacherId').find("option[value='" + v.teacherId + "']").length) {
                                var option = new Option(v.fullName, v.teacherId);
                                $("#Fields_TeacherId").append(option);
                            }
                            options[i] = v.teacherId;
                        })
                        $("#Fields_TeacherId").val(options).trigger("change");
                    }
                    $("#edit_section_modal").find(":input").attr("disabled", false);
                    mApp.unblock("#edit_section_modal .modal-content");
                },
                error: function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    mApp.unblock("#edit_section_modal .modal-content");
                }
            });

            $("#edit_section_modal").one("hidden.bs.modal", function (e) {
                edit.reset();
            });
        },
        reset: function () {
            formEditValidation.resetForm();
            $("#edit_form_sec_msg").addClass("m--hide").hide();
            $("#Fields_TeacherId").val([]).trigger("change");
        },
        begin: function () {
            $("div#edit_evaluation_modal input, div#edit_evaluation_modal select").attr("disabled", true);
            $("#btnEditSection").addLoader();
        },
        complete: function () {
            $("div#edit_evaluation_modal input, div#edit_evaluation_modal select").attr("disabled", false);
            $("#btnEditSection").removeLoader();
        },
        success: function (e) {
            $("#edit_section_modal").modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.ajax.reload();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null)
                $("#edit_form_sec_msg_txt").html(e.responseText);
            else
                $("#edit_form_sec_msg_txt").html(_app.constants.ajax.message.error);
            $("#edit_form_sec_msg").removeClass("m--hide").show();
        }
    };

    return {
        Table: {
            init: function () {
                datatable = $("#sections-datatable").DataTable(options);
                initComponents();
                events.init();
            },
            adjustCellsWidth: function () {
                //datatable.adjustCellsWidth();
            },
            reload: function () {
                datatable.ajax.reload();
            }
        },
        Form: {
            Create: {
                begin: function () {
                    create.begin();
                },
                complete: function () {
                    create.complete();
                },
                success: function (e) {
                    create.success(e);
                },
                failure: function (e) {
                    create.failure(e);
                }
            },
            Edit: {
                begin: function () {
                    edit.begin();
                },
                complete: function () {
                    edit.complete();
                },
                success: function (e) {
                    edit.success(e);
                },
                failure: function (e) {
                    edit.failure(e);
                }
            }
        }
    }
}();


$(function () {
    CourseTerm.init();
    Evaluation.Table.init();
    Section.Table.init();

    $(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
        Evaluation.Table.adjustCellsWidth();
        Section.Table.adjustCellsWidth();
    });
});