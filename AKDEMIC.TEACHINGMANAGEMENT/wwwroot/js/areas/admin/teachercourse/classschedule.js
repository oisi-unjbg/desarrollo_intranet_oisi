var ClassSchedule = function () {
    var datatableClass = null;
    var formScheduleValidate = $("#class-schedule-form").validate();
    var loadClassroom = true;
    var options = {
        search: {
            input: $("#searchClass"),
        },
        data: {
            type: "remote",
            source: {
                read: {
                    method: "GET",

                    url: ""
                }
            }
        },
        columns: [
            {
                field: "weekday",
                title: "Día",
                sortable: false,
                width: 70,
            },
            {
                field: "time",
                title: "Horario",
                sortable: false,
                template: function (row) {
                    var hour = Math.floor(row.duration);
                    var minutes = row.duration % 1;
                    var tmp = "De " + row.startTime + "</br>a " + row.endTime + ((minutes === 0) ? (" (" + hour + "h)") : ("</br>(" + hour + "h " + Math.round(minutes * 60) + "m)"));
                    return tmp;
                },
                width: 120,
            },
            {
                field: "sessionType",
                title: "Tipo",
                width: 90,
                template: function (row) {
                    var sessionTypes = {
                        1: { text: _app.constants.sessionType.theory.text, value: _app.constants.sessionType.theory.value, class: "m-badge--info" },
                        2: { text: _app.constants.sessionType.practice.text, value: _app.constants.sessionType.practice.value, class: "m-badge--brand" },
                        3: { text: _app.constants.sessionType.virtual.text, value: _app.constants.sessionType.virtual.value, class: "m-badge--accent" },
                        4: { text: _app.constants.sessionType.seminar.text, value: _app.constants.sessionType.seminar.value, class: "m-badge--focus" }
                    };
                    return `<span class=\"m-badge ${sessionTypes[row.sessionType].class} m-badge--wide\">${sessionTypes[row.sessionType].text}</span>`;
                }
            },
            {
                field: "teacher",
                title: "Docentes",
                sortable: false,
                template: function (row) {
                    var tmp = "";
                    if (row.teacher) {
                        row.teacher.split("\r\n").forEach(function (item) {
                            tmp += item + "<br/>";
                        });
                    }
                    return tmp;
                }
            },
            {
                field: "classroom",
                title: "Aula",
                sortable: false,
                textAlign: "center"
            },
            {
                field: "options",
                title: "Opciones",
                width : 250,
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    var tpm = "";
                    //if (IsAcademicDepartment) {
                    //    if (row.hasAssigned) {
                    //        tpm += `<button title='Remover Docente' type=\"button\" data-id=\"${row.id}" class=\"ml-1 btn btn-danger btn-sm m-btn m-btn--icon remove-teacher\"><i class=\"la la-remove\"></i></button>`;

                    //    } else {
                    //        tpm += `<button type='button' title='Asignar Docente' data-id='${row.id}' class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon assign-teacher"><span><i class="la la-edit"></i><span>Asignar</span></span></a>`;
                    //    }
                    //} else {
                    //    tpm += `<button type=\"button\" data-id=\"${row.id}" class=\"btn btn-danger btn-sm m-btn m-btn--icon btn-delete\"><i class=\"la la-trash\"></i></button>`;
                    //}

                    if (row.hasAssigned) {
                        tpm += `<button title='Remover Docente' type=\"button\" data-id=\"${row.id}" class=\"ml-1 btn btn-danger btn-sm m-btn m-btn--icon remove-teacher\"><i class=\"la la-remove\"></i></button>`;
                    } else {
                        tpm += `<button type='button' title='Asignar Docente' data-id='${row.id}' class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon assign-teacher"><span><i class="la la-edit"></i><span>Asignar</span></span></button>`;
                    }

                    tpm += `<button type=\"button\" data-id=\"${row.id}" class=\"btn btn-secondary btn-sm m-btn m-btn--icon btn-edit\" title="Editar horario"><i class=\"la la-edit\"></i></button>`;
                    tpm += `<button type=\"button\" data-id=\"${row.id}" class=\"btn btn-danger btn-sm m-btn m-btn--icon btn-delete\" title="Eliminar horario"><i class=\"la la-trash\"></i></button>`;

                    return tpm;
                }
            }
        ]
    };

    var events = {
        getPedagogicalHours: {
            init: function () {
                $.ajax({
                    url: "/get-horas-pedagogicas",
                })
                    .done(function (e) {
                        $("#pedagogical_hours").text(e === null ? "No asignada" : `${e.value} min.`);
                    });
            }
        },
        dividedByGroups: {
            onChange: function () {
                $("[name='DividedByGroups']").on("change", function () {
                    if ($(this).is(":checked")) {
                        $("#div_groups_collapse_2").collapse("show");
                    } else {
                        $("#div_groups_collapse_2").collapse("hide");
                    }
                });
            },
            init: function () {
                this.onChange();
            }
        },
        datatable: {
            init: function () {
                datatableClass.on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    var termId = $("#select2_term").val();
                    swal({
                        title: "¿Está seguro?",
                        text: "El horario será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: "/admin/asignar-carga/secciones/horariosclase/eliminar/post",
                                    type: "POST",
                                    data: {
                                        scheduleId: id,
                                        termId: termId
                                    },
                                    success: function (result) {
                                        datatableClass.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El horario ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer el horario tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

                datatableClass.on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    update.init(id, $(this).get(0));
                });

                datatableClass.on("click", ".assign-teacher", function () {
                    var id = $(this).data("id");
                    var termId = $("#select2_term").val();
                    var $btn = $(this);
                    $btn.addLoader();

                    $.ajax({
                        url: "/admin/asignar-carga/secciones/horariosclase/asignar-docente/post",
                        type: "POST",
                        data: {
                            scheduleId: id,
                            termId: termId,
                            teacherId: $("#TeacherId").val()
                        },
                        success: function (result) {
                            $btn.removeLoader();
                            datatableClass.reload();
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "El docente ha sido asignado al horario con éxito",
                                confirmButtonText: "Excelente"
                            });
                        },
                        error: function (e) {
                            $btn.removeLoader();
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Entendido",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        }
                    });
                });

                datatableClass.on("click", ".remove-teacher", function () {
                    var id = $(this).data("id");
                    var termId = $("#select2_term").val();
                    $(this).addLoader();

                    $.ajax({
                        url: "/admin/asignar-carga/secciones/horariosclase/remover-docente/post",
                        type: "POST",
                        data: {
                            scheduleId: id,
                            termId: termId,
                            teacherId: $("#TeacherId").val()
                        },
                        success: function (result) {
                            $(this).removeLoader();
                            datatableClass.reload();
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "El docente ha sido removido del horario con éxito",
                                confirmButtonText: "Excelente"
                            });
                        },
                        error: function (e) {
                            $(this).removeLoader();
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Entendido",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        }
                    });
                });
            }
        },
        init: function () {
            this.datatable.init();
            this.dividedByGroups.init();
        }
    };

    var load = function (id, section) {
        create.init();
        var title = $("#course_title").html();
        var course_code = $("#course_code").html();
        var course_name = $("#course_name").html();
        var term_name = $("#term_name").html();

        // & emsp;|& emsp; " + course_code + " - " + course_name + "(" + term_name + ")"

        var finalTitle = "Horarios de la Sección " + section;
        $("#btnCancelEdit").hide();
        $("#modal-class-schedule-label").html(finalTitle);
        $("#Fields_SectionId").val(id);
        $("#Fields_EndTime, #Fields_StartTime").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");

        select2.reset();
        select2.load(id);

        $("#class_schedule_modal").one("shown.bs.modal", function (e) {
            select2.classrooms.load();
            options.data.source.read.url = "/admin/asignar-carga/secciones/" + id + "/horariosclase/get?teacherId=" + $("#TeacherId").val();
            if (datatableClass === null) {
                datatableClass = $(".m-datatable-class").mDatatable(options);
                events.init();
            }
        });
        $("#class_schedule_modal").one("hidden.bs.modal", function (e) {
            if (datatableClass !== null) {
                datatableClass.destroy();
                datatableClass = null;
            }
            form.reset();
            $("#modal-class-schedule-label").html("");
        });

        $("#class_schedule_modal").modal("toggle");

        $("#btnCleanTeachers").click(function (e) {
            select2.reset();
        });
        $(".m-datatable-class").on("m-datatable--on-layout-updated", function (e) {
            form.reset();
        });
    }

    var select2 = {
        load: function (id) {
            $("#Fields_SelectedTeachers").empty();
            $.ajax({
                url: `/seccion/${id}/profesores/get`.proto().parseURL()
            }).done(function (result) {
                $("#Fields_SelectedTeachers").select2({
                    placeholder: "Docentes",
                    allowClear: false,
                    minimumInputLength: 0,
                    width: "90%",
                    data: result.items
                });
            });

            $(".select2-sectiongroups").select2({
                placeholder: "Grupos",
                data: null
            });

            $("#Fields_WeekDay").select2({
                minimumResultsForSearch: -1
            });
            $("#Fields_SessionType").select2({
                minimumResultsForSearch: -1
            });

            this.classrooms.load();
            this.campus.load();
            this.sectiongroups.load();
            this.sectionType.init();
        },
        sectionType: {
            onChange: function () {
                $("#Fields_SessionType").on("change", function () {
                    var value = $(this).val();
                    if (value == 2) {
                        $("#div_groups_collapse").collapse("show");
                    } else {
                        $("#div_groups_collapse").collapse("hide");
                        $("#div_groups_collapse_2").collapse("hide");
                    }
                });
            },
            init: function () {
                this.onChange();
            }
        },
        campus: {
            load: function () {
                $.ajax({
                    url: `/sedes/select/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#Fields_CampusId").select2({
                            placeholder: "Seleccionar sede",
                            data: e
                        });

                        $("#Fields_CampusId").on("change", function () {
                            var id = $(this).val();
                            $("#Fields_ClassroomId").val(null).trigger("change");
                            if (id == null || id == undefined || id == '') {
                                $("#Fields_ClassroomId").attr("disabled", true);
                            }
                            else {
                                $("#Fields_ClassroomId").attr("disabled", false);
                            }
                        })

                        $("#Fields_CampusId").val(null).trigger("change");
                    })
            },
            init: function () {
                this.load();
            }
        },
        classrooms: {
            load: function () {
                if (loadClassroom) {
                    $(".select2-classrooms").select2({
                        ajax: {
                            delay: 1000,
                            url: (`/aular/get/v2`).proto().parseURL(),
                            data: function (params) {
                                var query = {
                                    q: params.term,
                                    page: params.page || 1,
                                    campusId: $("#Fields_CampusId").val()
                                };
                                return query;
                            }
                        },
                        allowClear: true,
                        minimumInputLength: 0,
                        placeholder: "Seleccione aula"
                    });

                    loadClassroom = false;
                }
            }
        },
        sectiongroups: {
            load: function () {
                $.ajax({
                    url: ("/secciones-grupos/get").proto().parseURL()
                }).done(function (data) {
                    $(".select2-sectiongroups").select2({
                        placeholder: "Grupos",
                        data: data
                    });
                });
            }
        },
        reset: function () {
            $("#Fields_SelectedTeachers").val(null).trigger("change");
        }
    }

    var form = {
        reset: function () {
            var sectionid = $("#Fields_SectionId").val();
            formScheduleValidate.resetForm();
            $("#form_class_msg_txt").html();
            $("#form_class_msg").addClass("m--hide").hide();
            $("#Fields_StartTime, #Fields_EndTime").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
            $("#Fields_SectionId").val(sectionid);
            $("#Fields_CampusId").val(null).trigger("change");

            $("#Fields_SessionType").prop("selectedIndex", 0).trigger("change");
            $("#Fields_SectionGroupId").prop("selectedIndex", 0).trigger("change");
            $("#Fields_ClassroomId").val(null).trigger("change");
            $("[name='DividedByGroups']").prop("checked", false).trigger("change");
            select2.reset();
            update.cancel();
            create.init();
        }
    }

    var create = {
        init: function () {
            $("#class-schedule-form").attr("action", "/admin/asignar-carga/secciones/horariosclase/crear/post");
            $("#Fields_WeekDay").attr("name", "WeekDay");
            $("#Fields_StartTime").attr("name", "StartTime");
            $("#Fields_EndTime").attr("name", "EndTime");
            $("#Fields_ClassroomId").attr("name", "ClassroomId");
            $("#Fields_SelectedTeachers").attr("name", "SelectedTeachers");
            $("#Fields_SectionId").attr("name", "SectionId");
            $("#Fields_SessionType").attr("name", "SessionType");
            $("#Fields_TeacherId").attr("name", "TeacherId");
            $("#Fields_SectionGroupId").attr("name", "SectionGroupId");
            $("[name='Fields.DividedByGroups']").attr("name", "DividedByGroups");

            var form = $("#class-schedule-form");
            form.data("ajax-begin", this.begin);
            form.data("ajax-complete", this.complete);
            form.data("ajax-success", this.success);
            form.data("ajax-failure", this.failure);
        },
        begin: function () {
            $("div#class_schedule_modal input, div#class_schedule_modal select").attr("disabled", true);
            $("#btnCleanTeachers").attr("disabled", true);
            $("#btnCancelEdit").attr("disabled", true);
            $("#btnSaveClassSchedule").addLoader();
        },
        complete: function () {
            $("div#class_schedule_modal input, div#class_schedule_modal select").attr("disabled", false);
            $("#btnCleanTeachers").attr("disabled", false);
            $("#btnCancelEdit").attr("disabled", false);
            $("#btnSaveClassSchedule").removeLoader();
        },
        success: function (e) {
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            form.reset();
            datatableClass.reload();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#form_class_msg_txt").html(e.responseText);
            else $("#form_class_msg_txt").html(_app.constants.ajax.message.error);
            $("#form_class_msg").removeClass("m--hide").show();
        }
    }

    var update = {
        init: function (id, btn) {
            $("#class-schedule-form").attr("action", "/admin/asignar-carga/secciones/horariosclase/editar/post");
            $("#Fields_WeekDay").attr("name", "Fields.WeekDay");
            $("#Fields_StartTime").attr("name", "Fields.StartTime");
            $("#Fields_EndTime").attr("name", "Fields.EndTime");
            $("#Fields_ClassroomId").attr("name", "Fields.ClassroomId");
            $("#Fields_SelectedTeachers").attr("name", "Fields.SelectedTeachers");
            $("#Fields_SectionId").attr("name", "Fields.SectionId");
            $("#Fields_SessionType").attr("name", "Fields.SessionType");
            $("#Fields_TeacherId").attr("name", "Fields.TeacherId");
            $("#Fields_SectionGroupId").attr("name", "Fields.SectionGroupId");
            $("[name='DividedByGroups']").attr("name", "Fields.DividedByGroups");

            var formSchedule = $("#class-schedule-form");
            formSchedule.data("ajax-begin", this.begin);
            formSchedule.data("ajax-complete", this.complete);
            formSchedule.data("ajax-success", this.success);
            formSchedule.data("ajax-failure", this.failure);

            mApp.block("#class_schedule_modal .modal-content", { type: "loader", message: "Cargando..." });
            var tr = btn.parentElement.parentElement.parentElement;
            var iseven = tr.classList.contains("m-datatable__row--even");
            if (iseven) {
                $(tr).removeClass("m-datatable__row--even").addClass("bg-selected").addClass("even-selected")
                    .removeClass("m-datatable__row--hover");
            } else {
                $(tr).addClass("bg-selected").removeClass("m-datatable__row--hover");
            }

            $(".m-datatable-class").on("mouseover", ".bg-selected", function (e) {
                e.preventDefault();
                $(this).addClass("bg-selected").removeClass("m-datatable__row--hover");
            });
            $(tr.parentElement).find(".btn").attr("disabled", true);
            $("#btnCancelEdit").show();
            $("#btnCancelEdit").on("click", function () {
                form.reset();
            });
            $("#btnSaveClassSchedule").html("<span><i class=\"la la-save\"></i><span>Guardar Horario</span></span>");

            $.ajax({
                url: ("/admin/asignar-carga/horariosclase/" + id + "/get").proto().parseURL(),
                type: "GET",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (result) {
                    var formElements = $("#class-schedule-form").get(0).elements;
                    formElements["ClassScheduleId"].value = id;
                    formElements["Fields_SectionId"].value = result.sectionid;
                    $("#Fields_StartTime").timepicker("setTime", result.startTime);
                    $("#Fields_EndTime").timepicker("setTime", result.endTime);
                    $("#Fields_WeekDay").val(result.weekday).trigger("change");
                    $("#Fields_ClassroomId").val(result.classroomid).trigger("change");
                    $("#Fields_SessionType").val(result.sessionType).trigger("change");
                    $("#Fields_SelectedTeachers").val(null).trigger("change");

                    $("#Fields_CampusId").val(result.campusId).trigger("change");


                    if (result.teacher) {
                        $("#Fields_SelectedTeachers").val(result.teacher).trigger("change");
                    }

                    if (result.sectionGroup !== null) {
                        $("[name='Fields.DividedByGroups']").prop("checked", true).trigger("change");
                        $("#Fields_SectionGroupId").val(result.sectionGroup).trigger("change");
                    }

                    if ($('#Fields_ClassroomId').find("option[value='" + result.classroomid + "']").length) {
                        $('#Fields_ClassroomId').val(result.classroomid).trigger('change');
                    } else {
                        var newOption = new Option(result.classroomDescription, result.classroomid, true, true);
                        $('#Fields_ClassroomId').append(newOption).trigger('change');
                    } 

                    mApp.unblock("#class_schedule_modal .modal-content");
                },
                error: function (error) {
                    mApp.unblock("#class_schedule_modal .modal-content");
                }
            });
        },
        cancel: function () {
            $("#btnCancelEdit").hide();
            $("#btnSaveClassSchedule").html("<span><i class=\"la la-plus\"></i><span>Agregar Horario</span></span>");
            $(".m-datatable-class tr").find(".btn").attr("disabled", false);
            var selectedtr = $(".m-datatable-class tr.bg-selected").get(0);
            if (selectedtr !== undefined) {
                var iseven = selectedtr.classList.contains("even-selected");
                $(".m-datatable-class tr.bg-selected").removeClass("bg-selected").addClass(iseven ? "m-datatable__row--even" : "");
            }
        },
        begin: function () {
            $("div#class_schedule_modal input, div#class_schedule_modal select").attr("disabled", true);
            $("#btnCleanTeachers").attr("disabled", true);
            $("#btnCancelEdit").attr("disabled", true);
            $("#btnSaveClassSchedule").addLoader();
        },
        complete: function () {
            $("div#class_schedule_modal input, div#class_schedule_modal select").attr("disabled", false);
            $("#btnCleanTeachers").attr("disabled", false);
            $("#btnCancelEdit").attr("disabled", false);
            $("#btnSaveClassSchedule").removeLoader();
        },
        success: function (e) {
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            //resetModal();
            form.reset();
            update.cancel();
            datatableClass.reload();
            //refreshSchedule();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#form_class_msg_txt").html(e.responseText);
            else $("#form_class_msg_txt").html(_app.constants.ajax.message.error);
            $("#form_class_msg").removeClass("m--hide").show();
        }
    }

    return {
        show: function (id, section) {
            load(id, section);
        },
        Form: {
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
        init: function () {
            events.getPedagogicalHours.init();
        }
    }
}();

$(function () {
    ClassSchedule.init();
});