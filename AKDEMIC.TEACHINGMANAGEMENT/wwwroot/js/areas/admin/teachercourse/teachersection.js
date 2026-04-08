var teachersection = function () {


    var datatable = {
        sections: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/asignar-carga/get-secciones-profesor",
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.teacherId = $("#TeacherId").val();
                        data.termId = $("#select2_term").val();
                    },
                    complete: function () {
                        $("#table_sections").find(".m-select2").select2({
                            minimumResultsForSearch: -1,
                            width : "80px"
                        });
                    }
                },
                columns: [
                    {
                        data: "career",
                        title: "Escuela"
                    },
                    {
                        data: null,
                        title: "Curso",
                        render: function (row) {
                            if (row.academicProgram === null || row.academicProgram === "") {
                                return row.course;
                            } else {
                                return '<span data-toggle="tooltip" title="' + row.academicProgram + '">' + row.course + '</span>';
                            }
                        }
                    },
                    {
                        data: "section",
                        title: "Sección"
                    },
                    {
                        data: "vacancies",
                        title: "Vacantes"
                    },
                    {
                        data: "totalHours",
                        title: "Horas"
                    },
                    {
                        data: "cycles",
                        title: "Ciclo"
                    },
                    {
                        data: null,
                        title: "¿Es Principal?",
                        render: function (row) {
                            var tpm = `<select class="form-control m-select2 select-principal" data-id="${row.id}" data-courseterm=${row.courseTermId}>`;
                            tpm += `<option value="true" ${(row.isPrincipal ? "selected" : "")}>Sí</option>`;
                            tpm += `<option value="false" ${(row.isPrincipal ? "" : "selected")}>No</option>`;
                            tpm += `</select>`;
                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "¿Es Coordinador?",
                        render: function (row)
                        {
                            var tpm = `<select class="form-control m-select2 select-coordinator" data-courseterm=${row.courseTermId}>`;
                            tpm += `<option value="true" ${(row.isCoordinator ? "selected" : "")}>Sí</option>`;
                            tpm += `<option value="false" ${(row.isCoordinator ? "" : "selected")}>No</option>`;
                            tpm += `</select>`;
                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            tmp = "";
                            if (!row.isDirectedCourse) {
                                tmp += `<button data-id="${row.sectionId}" data-name="${row.course}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only btn-schedule" title="Horarios"><i class="la la-calendar-o"></i></button> `;
                            }
                            tmp += `<button data-id="${row.id}" class="btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only btn-delete" title="Eliminar"><i class="la la-trash"></i></button> `;
                            return tmp;
                        }
                    }
                ]
            },
            events: {
                reload: function () {
                    datatable.sections.object.ajax.reload();
                },
                onSchedule: function () {
                    $("#table_sections").on("click", ".btn-schedule", function () {
                        var name = $(this).data("name");
                        var id = $(this).data("id");
                        ClassSchedule.show(id, name);

                        //$("#class_schedule_modal").modal("show");
                    });
                },
                onAssignCoordinator: function () {
                    $("#table_sections").on("change", ".select-coordinator", function () {
                        var courseTermId = $(this).data("courseterm");
                        var teacherId = $("#TeacherId").val();

                        var url = "";
                        var message = "";

                        if ($(this).val() == "true") {
                            url = "/admin/asignar-carga/asignar-coordinador";
                            message = "El docente ha sido asignado como COORDINADOR.";
                        } else {
                            url = "/admin/asignar-carga/remover-coordinador";
                            message = "El docente ha dejado de ser COORDINADOR.";
                        }

                        mApp.block("#table_sections", {
                            message: "Guardando datos..."
                        });

                        $.ajax({
                            url: url,
                            type: "POST",
                            data: {
                                teacherId: teacherId,
                                courseTermId: courseTermId
                            },
                            success: function (result) {
                                datatable.sections.events.reload();
                                events.getTotalHours();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: message,
                                    confirmButtonText: "Excelente"
                                });
                            },
                            error: function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            },
                            complete: function () {
                                mApp.unblock("#table_sections");
                            }
                        });
                    })
                },
                onAssignPrincipal: function () {
                    $("#table_sections").on("change", ".select-principal", function () {
                        var teacherSectionId = $(this).data("id");

                        var url = "";
                        var message = "";

                        if ($(this).val() == "true") {
                            url = "/admin/asignar-carga/asignar-principal";
                            message = "El docente ha sido asignado como PRINCIPAL.";
                        } else {
                            url = "/admin/asignar-carga/remover-principal";
                            message = "El docente ha dejado de ser el PRINCIPAL.";
                        }

                        mApp.block("#table_sections", {
                            message: "Guardando datos..."
                        });

                        $.ajax({
                            url: url,
                            type: "POST",
                            data: {
                                teacherSectionId: teacherSectionId,
                            },
                            success: function (result) {
                                datatable.sections.events.reload();
                                events.getTotalHours();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: message,
                                    confirmButtonText: "Excelente"
                                });
                            },
                            error: function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            },
                            complete: function () {
                                mApp.unblock("#table_sections");
                            }
                        });
                    })
                },
                onDelete: function () {
                    $("#table_sections").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var termId = $("#select2_term").val();
                        swal({
                            title: "¿Está seguro?",
                            text: "La sección será eliminado permanentemente",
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
                                        url: "/admin/asignar-carga/eliminar-seccion",
                                        type: "POST",
                                        data: {
                                            teacherSectionId: id,
                                            termId: termId
                                        },
                                        success: function (result) {
                                            datatable.sections.events.reload();
                                            events.getTotalHours();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La sección ha sido eliminado con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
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
                        });
                    });
                },
                init: function () {
                    this.onSchedule();
                    this.onAssignPrincipal();
                    this.onDelete();
                    this.onAssignCoordinator();
                }
            },
            init: function () {
                $('#table_sections').on('draw.dt', function () {
                    $('[data-toggle="tooltip"]').tooltip();
                });
                datatable.sections.object = $("#table_sections").DataTable(datatable.sections.options);
                this.events.init();
            }
        },
        diredtedCourses: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/asignar-carga/get-cursos-dirigidos-profesores",
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.teacherId = $("#TeacherId").val();
                        data.termId = $("#select2_term").val();
                    }
                },
                columns: [
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "totalhours",
                        title: "Horas Asignadas"
                    },
                    //{
                    //    data: "totalStudents",
                    //    title: "Estudiantes Matriculados"
                    //},
                    {
                        data: "cycles",
                        title: "Ciclo"
                    }
                ]
            },
            reload: function () {
                datatable.diredtedCourses.object.ajax.reload();
            },
            init: function () {
                datatable.diredtedCourses.object = $("#table_directed_courses").DataTable(datatable.diredtedCourses.options);
            }
        },
        nonTeachingLoad: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/asignar-carga/profesor/${$("#TeacherId").val()}/carga-no-lectiva`,
                    data: function (data) {
                        data.termId = $("#select2_term").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Denominación"
                    },
                    {
                        data: "teachingLoadType",
                        title: "Tipo"
                    },
                    {
                        data: "hours",
                        title: "Horas"
                    },
                    {
                        data: "startDate",
                        title: "Fec. Inicio"
                    },
                    {
                        data: "endDate",
                        title: "Fec. Fin"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-object="${row.proto().encode()}" title="Editar" type="button" class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<button data-id="${row.id}" title="Horario" type="button" class="btn-schedule btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-calendar"></i></button> `;
                            tpm += `<button data-id="${row.id}" title="Eliminar" type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#table_non_teaching_load").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.nonTeachingLoad.events.onEdit(data);
                    })
                },
                onSchedule: function () {
                    $("#table_non_teaching_load").on("click", ".btn-schedule", function () {
                        var id = $(this).data("id");
                        modal.nonTeachingLoadSchedule.object.find("[name='NonTeachingLoadId']").val(id);
                        modal.nonTeachingLoadSchedule.events.show();
                    })
                },
                onDelete: function () {
                    $("#table_non_teaching_load").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La carga no lectiva será eliminada permanentemente",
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
                                        url: `/admin/asignar-carga/profesores/${$("#TeacherId").val()}/carga-no-lectiva/eliminar`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id,
                                            termId: $("#select2_term").val()
                                        },
                                        success: function (result) {
                                            datatable.nonTeachingLoad.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La carga no lectiva ha sido eliminada con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onSchedule();
                    this.onDelete();
                    this.onEdit();
                }
            },
            reload: function () {
                datatable.nonTeachingLoad.object.ajax.reload();
            },
            init: function () {
                datatable.nonTeachingLoad.object = $("#table_non_teaching_load").DataTable(datatable.nonTeachingLoad.options);
                datatable.nonTeachingLoad.events.init();
            }
        },

        nonTeachingLoadSchedule: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/asignar-carga/profesores/${$("#TeacherId").val()}/carga-no-lectiva/horario-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.nonTeachginLoadId = modal.nonTeachingLoadSchedule.object.find("[name='NonTeachingLoadId']").val();
                    }
                },
                columns: [
                    {
                        title: "Día",
                        data: "weekday",
                        sortable: false
                    },
                    {
                        title: "Horario",
                        sortable: false,
                        data: null,
                        render: function (row) {
                            var hour = Math.floor(row.duration);
                            var minutes = row.duration % 1;
                            var tmp = "De " + row.startTime + "</br>a " + row.endTime + ((minutes === 0) ? (" (" + hour + "h)") : ("</br>(" + hour + "h " + Math.round(minutes * 60) + "m)"));
                            return tmp;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            tmp += `<button type='button' data-object="${row.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                            tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                            tmp += `<button type='button' data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                            tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                            return tmp;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#nonteaching_schedule_datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.nonTeachingLoadSchedule.events.edit(data);
                    })
                },
                onDelete: function () {
                    $("#nonteaching_schedule_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            type: "warning",
                            title: "Eliminará el registro selecionado seleccionado.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        type: "POST",
                                        url: `/admin/asignar-carga/profesores/${$("#TeacherId").val()}/carga-no-lectiva/horario/eliminar?id=${id}`.proto().parseURL()
                                    })
                                        .done(function (data) {
                                            datatable.nonTeachingLoadSchedule.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Horario eliminado satisfactoriamente.",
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
                    })
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                }
            },
            reload: function () {
                if (datatable.nonTeachingLoadSchedule.object == null) {
                    datatable.nonTeachingLoadSchedule.object = $("#nonteaching_schedule_datatable").DataTable(datatable.nonTeachingLoadSchedule.options);
                } else {
                    datatable.nonTeachingLoadSchedule.object.ajax.reload();
                }
            },
            init: function () {
                datatable.nonTeachingLoadSchedule.events.init();
            }
        },

        init: function () {
            datatable.sections.init();
            datatable.diredtedCourses.init();
            datatable.nonTeachingLoad.init();
            datatable.nonTeachingLoadSchedule.init();
        }
    };

    var events = {
        getTotalHours: function () {
            $("#TeachingHours").attr("disabled", true);

            $.ajax({
                url: `/admin/asignar-carga/profesor/${$("#TeacherId").val()}/periodo/${$("#select2_term").val()}/horas-totales`
            })
                .done(function (data) {
                    $("#TeachingHours").attr("disabled", false);
                    $("#TeachingHours").val(data);
                });
        }
    };

    var select2 = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get/v2"
                })
                    .done(function (data) {
                        $("#select2_term").select2({
                            placeholder: "Seleccionar periodo",
                            data: data
                        });
                        select2.extraTeachingLoad.load();
                        events.getTotalHours();
                    });
            },
            onChange: function () {
                $("#select2_term").on("change", function () {
                    datatable.sections.events.reload();
                    datatable.diredtedCourses.reload();
                    datatable.nonTeachingLoad.reload();

                    select2.extraTeachingLoad.load();
                    events.getTotalHours();

                    var uri = $("#print_academicharge").attr("href");
                    var key = "termId";
                    var value = $(this).val();

                    var re = new RegExp("([?&])" + key + "=.*?(&|$)", "i");
                    var separator = uri.indexOf('?') !== -1 ? "&" : "?";
                    if (uri.match(re)) {
                        var result = uri.replace(re, '$1' + key + "=" + value + '$2');
                        $("#print_academicharge").attr("href", result)
                    }
                    else {
                        var result = uri + separator + key + "=" + value;
                        $("#print_academicharge").attr("href", result)
                    }

                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        career: {
            load: function () {

                var object = modal.assignSection.object.find("[name='CareerId']");
                object.select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v3`).proto().parseURL()
                    },
                    dropdownParent: modal.assignSection.object,
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
                this.setValue($("#CareerName").val(), $("#CareerId").val());
            },
            setValue: function (text, id) {
                var object = modal.assignSection.object.find("[name='CareerId']");
                if (object.find("option[value='" + id + "']").length) {
                    object.val(id).trigger("change");
                } else {
                    var option = new Option(text, id, true, true);
                    object.append(option).trigger("change");
                }

            },
            onChange: function () {
                modal.assignSection.object.find("[name='CareerId']").on("change", function () {
                    var careerId = $(this).val();
                    select2.curriculum.load(careerId);
                    modal.assignSection.object.find("[name='CourseId']").attr("disabled", true);
                });
            },
            init: function () {
                this.onChange();
                this.load();
            }
        },
        curriculum: {
            load: function (careerId) {
                modal.assignSection.object.find("[name='CurriculumId']").empty();
                modal.assignSection.object.find("[name='CurriculumId']").attr("disabled", true);

                $.ajax({
                    url: `/planes2?careerId=${careerId}&onlyActive=true`
                })
                    .done(function (data) {
                        modal.assignSection.object.find("[name='CurriculumId']").select2({
                            placeholder: "Seleccionar Plan de Estudio",
                            data: data
                        }).trigger("change");
                        modal.assignSection.object.find("[name='CurriculumId']").attr("disabled", false);
                    });
            },
            onChange: function () {
                modal.assignSection.object.find("[name='CurriculumId']").on("change", function () {
                    var curriculumId = $(this).val();
                    //select2.courses.load(curriculumId);
                    select2.academicProgram.load(curriculumId);
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        academicProgram: {
            load: function (curriculumId) {
                modal.assignSection.object.find("[name='AcademicProgramId']").empty();
                modal.assignSection.object.find("[name='AcademicProgramId']").attr("disabled", true);


                $.ajax({
                    url: `/programas-por-plan?planId=${curriculumId}`
                })
                    .done(function (data) {
                        data.unshift({ id: '0', text: "Todos" });
                        modal.assignSection.object.find("[name='AcademicProgramId']").select2({
                            placeholder: "Seleccionar un programa/especialidad",
                            data: data
                        }).trigger("change");
                        modal.assignSection.object.find("[name='AcademicProgramId']").attr("disabled", false);
                    });
            },
            onChange: function () {
                modal.assignSection.object.find("[name='AcademicProgramId']").on("change", function () {
                    select2.courses.load();
                });
            },
            init: function () {
                this.onChange();
            }
        },
        courses: {
            load: function (curriculumId) {
                modal.assignSection.object.find("[name='CourseId']").empty();
                modal.assignSection.object.find("[name='CourseId']").attr("disabled", true);

                var academicProgramId = modal.assignSection.object.find("[name='AcademicProgramId']").val();
                var curriculumId = modal.assignSection.object.find("[name='CurriculumId']").val();

                $.ajax({
                    url: `/cursos-por-planestudio-programa?curriculumId=${curriculumId}&academicProgramId=${academicProgramId}`
                })
                    .done(function (data) {

                        modal.assignSection.object.find("[name='CourseId']").select2({
                            placeholder: "Seleccionar curso",
                            dropdownParent: modal.assignSection.object,
                            data: data
                        }).trigger("change");
                        modal.assignSection.object.find("[name='CourseId']").attr("disabled", false);
                    });
            },
            onChange: function () {
                modal.assignSection.object.find("[name='CourseId']").on("change", function () {
                    var id = $(this).val();
                    select2.codeSections.load(id);
                    if (id !== null && id !== undefined) {
                        $.ajax({
                            url: `/curso-detalle?courseId=${id}`
                        })
                            .done(function (data) {
                                if (data === undefined || data === null) {
                                    toastr.error("No se pudo obtener los detalles del curso", "Error!");
                                } else {
                                    modal.assignSection.object.find("[name='TheoricalHours']").val(data.theoreticalHours);
                                    modal.assignSection.object.find("[name='PracticalHours']").val(data.practicalHours);
                                    modal.assignSection.object.find("[name='VirtualHours']").val(data.virtualHours);
                                    modal.assignSection.object.find("[name='TotalHours']").val(data.totalHours);
                                }
                            })
                    }

                });
            },
            init: function () {
                modal.assignSection.object.find("[name='CourseId']").select2({
                    placeholder: "Seleccionar curso"
                });
                this.onChange();
            }
        },
        codeSections: {
            load: function (courseId) {
                modal.assignSection.object.find("[name='SectionId']").empty();
                modal.assignSection.object.find("[name='SectionId']").attr("disabled", true);

                var termId = $("#select2_term").val();

                $.ajax({
                    url: `/secciones-codigo-creadas?courseId=${courseId}&termId=${termId}&withDirectedCourses=true`,
                    type: "get"
                })
                    .done(function (data) {
                        modal.assignSection.object.find("[name='SectionId']").select2({
                            data: data,
                            dropdownParent: modal.assignSection.object,
                            placeholder: "Seleccionar sección"
                        });
                    });

                modal.assignSection.object.find("[name='SectionId']").attr("disabled", false);

            },
            init: function () {
                modal.assignSection.object.find("[name='SectionId']").select2({
                    placeholder: "Seleccionar sección"
                });
            }
        },
        weekday: {
            init: function () {
                modal.nonTeachingLoadSchedule.object.find("[name='WeekDay']").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        loadTypes: {
            init: function () {
                $.ajax({
                    url: `/tipos-de-carga?enabled=true`.proto().parseURL()
                }).done(function (result) {

                    modal.nonTeachingLoad.object.find("[name='TeachingLoadTypeId']").select2({
                        data: result.items,
                        dropdownParent: modal.nonTeachingLoad.object,
                        placeholder: "Seleccionar tipo..."
                    });

                    modal.nonTeachingLoad.object.find("[name='TeachingLoadTypeId']").val(null).trigger("change");

                    modal.nonTeachingLoad.object.find("[name='TeachingLoadTypeId']").on("change", function () {
                        select2.loadSubTypes.load($(this).val());
                    })

                });
            }
        },
        loadSubTypes: {
            updateHours : true,
            currentSubTypes: [],
            load: function (loadTypeId) {
                select2.loadSubTypes.currentSubTypes = [];

                modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").empty();
                if (loadTypeId == null || loadTypeId == "" || loadTypeId == undefined) {

                    modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").select2({
                        disabled: true,
                        placeholder: "Seleccionar subtipo..."
                    });

                    modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").parent().addClass("d-none");
                    modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").prop("disabled", true);
                    modal.nonTeachingLoad.object.find("[name='Minutes']").prop("disabled", false);

                } else {
                    $.ajax({
                        url: `/subtipos-carga?teachingLoadTypeId=${loadTypeId}`,
                        type: "GET"
                    })
                        .done(function (e) {

                            select2.loadSubTypes.currentSubTypes = e;

                            modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").select2({
                                disabled: true,
                                placeholder: "Seleccionar subtipo...",
                                data: e,
                                disabled: false,
                                allowClear: true
                            })

                            if (e.length > 0) {
                                modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").parent().removeClass("d-none");
                                modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").prop("disabled", false);
                            }
                            else {
                                modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").parent().addClass("d-none");
                                modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").prop("disabled", true);
                            }

                            var currentValue = modal.nonTeachingLoad.object.find("[name='Current_TeachingLoadSubtypeId']").val();

                            modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").val(currentValue).trigger("change");
                        })
                }
            },
            init: function () {
                modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").select2({
                    disabled: true,
                    placeholder: "Seleccionar subtipo..."
                })

                modal.nonTeachingLoad.object.find("[name='TeachingLoadSubtypeId']").on("change", function () {
                    var id = $(this).val();

                    modal.nonTeachingLoad.object.find("[name='Minutes']").prop("disabled", false);

                    if (select2.loadSubTypes.updateHours) {
                        modal.nonTeachingLoad.object.find("[name='Minutes']").val(null);
                    }

                    if (id != null && id != "") {
                        var entity = select2.loadSubTypes.currentSubTypes.filter((v) => v.id == id)[0];
                        if (entity != null && entity.fixedTime) {
                            modal.nonTeachingLoad.object.find("[name='Minutes']").prop("disabled", true);

                            if (select2.loadSubTypes.updateHours) {
                                modal.nonTeachingLoad.object.find("[name='Minutes']").val(entity.maxHours * 60);
                            }
                        }
                    }

                    select2.loadSubTypes.updateHours = true;
                })
            }
        },
        relatedCourse: {
            load: function () {
                $.ajax({
                    url: `/cursos-de-docente/get?teacherId=${$("#TeacherId").val()}`.proto().parseURL()
                }).done(function (data) {

                    modal.nonTeachingLoad.object.find("[name='RelatedCourseId']").select2({
                        data: data,
                        dropdownParent: modal.nonTeachingLoad.object,
                        allowClear: true,
                        placeholder: "Seleccionar curso..."
                    });

                    modal.nonTeachingLoad.object.find("[name='RelatedCourseId']").val(null).trigger("change");
                });
            },
            init: function () {
                this.load();
            }
        },
        extraTeachingLoad: {
            load: function () {
                $("#teaching_loadevaluations_hour").attr("disabled", true);
                $("#teaching_otheracademicactivities_hour").attr("disabled", true);

                $.ajax({
                    url: `/admin/asignar-carga/get-carga-academica-extra?teacherId=${$("#TeacherId").val()}&termId=${$("#select2_term").val()}`,
                    type: "GET"
                })
                    .done(function (e) {
                        if (e == null || e == undefined) {
                            select2.extraTeachingLoad.evaluationHours.currentValue = 0;
                            select2.extraTeachingLoad.otherAcademicActivitiesHours.currentValue = 0;

                            $("#teaching_loadevaluations_hour").val(0).trigger("change", [false]);
                            $("#teaching_otheracademicactivities_hour").val(0).trigger("change", [false]);

                        } else {

                            select2.extraTeachingLoad.evaluationHours.currentValue = e.evaluationHours;
                            select2.extraTeachingLoad.otherAcademicActivitiesHours.currentValue = e.otherAcademicActivities;

                            $("#teaching_loadevaluations_hour").val(e.evaluationHours).trigger("change", [false]);
                            $("#teaching_otheracademicactivities_hour").val(e.otherAcademicActivities).trigger("change", [false]);

                        }

                        $("#teaching_loadevaluations_hour").attr("disabled", false);
                        $("#teaching_otheracademicactivities_hour").attr("disabled", false);
                    })
            },
            evaluationHours: {
                currentValue: null,
                onChange: function () {
                    $("#teaching_loadevaluations_hour").on("change", function (evt, param) {

                        if (param == undefined) {
                            $("#teaching_loadevaluations_hour").attr("disabled", true);

                            $.ajax({
                                url: `/admin/asignar-carga/actualizar-horas-evaluacion-docente`,
                                type: "POST",
                                data: {
                                    teacherId: $("#TeacherId").val(),
                                    termId: $("#select2_term").val(),
                                    evaluationHours: $("#teaching_loadevaluations_hour").val()
                                }
                            })
                                .done(function (e) {
                                    toastr.success("Registro actualizado satisfactoriamente", "Hecho");
                                    $("#teaching_loadevaluations_hour").attr("disabled", false);
                                })
                                .fail(function (e) {
                                    toastr.error(e.responseText, "Error");
                                    $("#teaching_loadevaluations_hour").val(select2.extraTeachingLoad.evaluationHours.currentValue).trigger("change", [false]);
                                    $("#teaching_loadevaluations_hour").attr("disabled", false);
                                })
                        }
                    })
                },
                init: function () {
                    $("#teaching_loadevaluations_hour").select2({
                        minimumResultsForSearch: -1,
                        disabled: true
                    });
                    select2.extraTeachingLoad.evaluationHours.onChange();
                }
            },
            otherAcademicActivitiesHours: {
                currentValue: null,
                onChange: function () {
                    $("#teaching_otheracademicactivities_hour").on("change", function (evt, param) {

                        if (param == undefined) {
                            $("#teaching_otheracademicactivities_hour").attr("disabled", true);

                            $.ajax({
                                url: `/admin/asignar-carga/actualizar-horas-otras-actividades-academicas`,
                                type: "POST",
                                data: {
                                    teacherId: $("#TeacherId").val(),
                                    termId: $("#select2_term").val(),
                                    otherAcademicActivities: $("#teaching_otheracademicactivities_hour").val()
                                }
                            })
                                .done(function (e) {
                                    toastr.success("Registro actualizado satisfactoriamente", "Hecho");
                                    $("#teaching_otheracademicactivities_hour").attr("disabled", false);
                                })
                                .fail(function (e) {
                                    toastr.error(e.responseText, "Error");
                                    $("#teaching_otheracademicactivities_hour").val(select2.extraTeachingLoad.otherAcademicActivitiesHours.currentValue).trigger("change", [false]);
                                    $("#teaching_otheracademicactivities_hour").attr("disabled", false);
                                })
                        }
                    })
                },
                init: function () {
                    $("#teaching_otheracademicactivities_hour").select2({
                        minimumResultsForSearch: -1,
                        disabled: true
                    });
                    select2.extraTeachingLoad.otherAcademicActivitiesHours.onChange();
                }
            },
            init: function () {
                this.evaluationHours.init();
                this.otherAcademicActivitiesHours.init();
            }
        },
        init: function () {
            this.term.init();
            this.curriculum.init();
            this.courses.init();
            this.codeSections.init();
            this.career.init();
            this.academicProgram.init();
            this.loadTypes.init();
            this.loadSubTypes.init();
            this.relatedCourse.init();
            this.weekday.init();
            this.extraTeachingLoad.init();
        }
    };

    var modal = {
        assignSection: {
            object: $("#modal_assign_section"),
            form: $("#form_assign_section"),
            events: {
                onHidden: function () {
                    modal.assignSection.object.on('hide.bs.modal', function (e) {
                        modal.assignSection.object.find("[name='CurriculumId']").val("").trigger("change");
                        modal.assignSection.object.find("[name='CurriculumId']").attr("disabled", true);
                        modal.assignSection.object.find("[name='CourseId']").val("").trigger("change");
                        modal.assignSection.object.find("[name='CourseId']").attr("disabled", true);
                        modal.assignSection.object.find("[name='SectionId']").val("").trigger("change");
                        modal.assignSection.object.find("[name='SectionId']").attr("disabled", true);
                        modal.assignSection.object.find("[name='Vacancies']").val("");

                        select2.career.setValue($("#CareerName").val(), $("#CareerId").val());
                        modal.assignSection.object.find("[name='TheoricalHours']").val("");
                        modal.assignSection.object.find("[name='PracticalHours']").val("");
                        modal.assignSection.object.find("[name='VirtualHours']").val("");
                        modal.assignSection.object.find("[name='TotalHours']").val("");
                    });
                },
                validate: function () {
                    modal.assignSection.form.validate({
                        rules: {
                            CurriculumId: {
                                required: true
                            },
                            CourseId: {
                                required: true
                            },
                            SectionId: {
                                required: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modal.assignSection.object.find("[name='TeacherId']").val($("#TeacherId").val());
                            modal.assignSection.object.find("[name='TermId']").val($("#select2_term").val());


                            var formData = new FormData(formElement);
                            modal.assignSection.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                            $.ajax({
                                url: "/admin/asignar-carga/asignar-seccion",
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (data) {
                                    modal.assignSection.object.modal("hide");
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Curso asignado satisfactoriamente.",
                                        confirmButtonText: "Aceptar"
                                    }).then(function (isConfirm) {
                                        if (isConfirm.value) {
                                            datatable.sections.events.reload();
                                            events.getTotalHours();
                                        }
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
                                })
                                .always(function () {
                                    modal.assignSection.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.validate();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        nonTeachingLoad: {
            object: $("#modal_non_teaching_load"),
            form: $("#form_non_teaching_load").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    modal.nonTeachingLoad.object.find("[name='TeacherId']").val($("#TeacherId").val());
                    modal.nonTeachingLoad.object.find("[name='TermId']").val($("#select2_term").val());

                    var formData = new FormData(formElement);
                    modal.nonTeachingLoad.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: $("#form_non_teaching_load").attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modal.nonTeachingLoad.object.modal("hide");
                            datatable.nonTeachingLoad.reload();
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Carga no lectiva asignada satisfactoriamente.",
                                confirmButtonText: "Aceptar",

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
                        })
                        .always(function () {
                            modal.nonTeachingLoad.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                }
            }),
            events: {
                onAdd: function () {
                    $("#btn_add_non_teaching_load").on("click", function () {
                        modal.nonTeachingLoad.object.modal("show");
                        $("#form_non_teaching_load").attr("action", "/admin/asignar-carga/profesores/{teacherId}/carga-no-lectiva/crear");
                    })
                },
                onEdit: function (data) {
                    modal.nonTeachingLoad.object.modal("show");
                    select2.loadSubTypes.updateHours = false;

                    $("#form_non_teaching_load").attr("action", "/admin/asignar-carga/profesores/{teacherId}/carga-no-lectiva/editar");
                    modal.nonTeachingLoad.object.find("[name='Id']").val(data.id);

                    modal.nonTeachingLoad.object.find("[name='Current_TeachingLoadSubtypeId']").val(data.teachingLoadSubTypeId);

                    modal.nonTeachingLoad.object.find("[name='TeachingLoadTypeId']").val(data.teachingLoadTypeId).trigger("change");
                    modal.nonTeachingLoad.object.find("[name='Name']").val(data.name);
                    modal.nonTeachingLoad.object.find("[name='Location']").val(data.location);
                    modal.nonTeachingLoad.object.find("[name='Resolution']").val(data.resolution);
                    modal.nonTeachingLoad.object.find("[name='Minutes']").val(data.minutes);
                    modal.nonTeachingLoad.object.find("[name='StartDate']").val(data.startDate);
                    modal.nonTeachingLoad.object.find("[name='EndDate']").val(data.endDate);
                    modal.nonTeachingLoad.object.find("[name='RelatedCourseId']").val(data.relatedCourseId).trigger("change");
                },
                onHidden: function () {
                    modal.nonTeachingLoad.object.on('hidden.bs.modal', function (e) {
                        modal.nonTeachingLoad.form.resetForm();
                        modal.nonTeachingLoad.object.find("[name='TeachingLoadTypeId']").val(null).trigger("change");
                        modal.nonTeachingLoad.object.find("[name='Current_TeachingLoadSubtypeId']").val(null);
                        modal.nonTeachingLoad.object.find("[name='RelatedCourseId']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onAdd();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        nonTeachingLoadSchedule: {
            object: $("#modal_nonteaching_schedule"),
            form: {
                object: $("#form_nonteaching_schedule").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();

                        var formData = new FormData(formElement);

                        formData.append("TermId", $("#select2_term").val());

                        modal.nonTeachingLoadSchedule.object.find(":input").attr("disabled", true);
                        modal.nonTeachingLoadSchedule.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                datatable.nonTeachingLoadSchedule.reload();
                                modal.nonTeachingLoadSchedule.events.reset();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Tarea completada con éxito",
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
                            })
                            .always(function () {
                                modal.nonTeachingLoadSchedule.object.find(":input").attr("disabled", false);
                                modal.nonTeachingLoadSchedule.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });

                    }
                })
            },
            events: {
                show: function () {
                    modal.nonTeachingLoadSchedule.object.modal("show");
                    modal.nonTeachingLoadSchedule.events.reset();
                    datatable.nonTeachingLoadSchedule.reload();
                },
                reset: function () {
                    $("#form_nonteaching_schedule").attr("action", `/admin/asignar-carga/profesores/${$("#TeacherId").val()}/carga-no-lectiva/horario/agregar`);

                    modal.nonTeachingLoadSchedule.object.find("[name='WeekDay']").prop("selectedIndex", 0).trigger("change");
                    modal.nonTeachingLoadSchedule.object.find("[name='EndTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                    modal.nonTeachingLoadSchedule.object.find("[name='StartTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                    modal.nonTeachingLoadSchedule.object.find("[name='Id']").val(null);

                    $(".icon-btn-submit-schedule").addClass("la-plus");
                    $(".icon-btn-submit-schedule").removeClass("la-edit");
                    $(".btn-schedule-submit-text").text("Agregar Horario");
                    $("#btnNonTeachingScheduleCancelEdit").addClass("d-none");

                },
                edit: function (data) {
                    $("#btnNonTeachingScheduleCancelEdit").removeClass("d-none");
                    $("#form_nonteaching_schedule").attr("action", `/admin/asignar-carga/profesores/${$("#TeacherId").val()}/carga-no-lectiva/horario/editar`);
                    $(".icon-btn-submit-schedule").removeClass("la-plus");
                    $(".icon-btn-submit-schedule").addClass("la-edit");
                    $(".btn-schedule-submit-text").text("Editar Horario");
                    $("#nonteaching_schedule_datatable").find(":input").attr("disabled", true);

                    modal.nonTeachingLoadSchedule.object.find("[name='Id']").val(data.id);
                    modal.nonTeachingLoadSchedule.object.find("[name='StartTime']").timepicker("setTime", data.startTime);
                    modal.nonTeachingLoadSchedule.object.find("[name='EndTime']").timepicker("setTime", data.endTime);
                    modal.nonTeachingLoadSchedule.object.find("[name='WeekDay']").val(data.weekDayNumber).trigger("change");
                },
                onHidden: function () {
                    modal.nonTeachingLoadSchedule.object.on('hidden.bs.modal', function (e) {
                        //modal.nonTeachingLoad.form.resetForm();
                        modal.nonTeachingLoadSchedule.object.find("[name='WeekDay']").val(0).trigger("change");
                        modal.nonTeachingLoadSchedule.events.reset();
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.nonTeachingLoadSchedule.events.init();
            }
        },
        init: function () {
            this.assignSection.init();
            this.nonTeachingLoad.init();
            this.nonTeachingLoadSchedule.init();
        }
    };

    var datepickers = {
        init: function () {
            modal.nonTeachingLoad.object.find("[name='StartDate']").datepicker();
            modal.nonTeachingLoad.object.find("[name='EndDate']").datepicker();


            modal.nonTeachingLoad.object.find("[name='StartDate']").datepicker({
                endDate: modal.nonTeachingLoad.object.find("[name='StartDate']").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    modal.nonTeachingLoad.object.find("[name='EndDate']").datepicker("setStartDate", e.date);
                });

            modal.nonTeachingLoad.object.find("[name='EndDate']").datepicker({
                startDate: modal.nonTeachingLoad.object.find("[name='StartDate']")
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    modal.nonTeachingLoad.object.find("[name='StartDate']").datepicker("setEndDate", e.date);
                });
        }
    }

    return {
        init: function () {
            datatable.init();
            select2.init();
            modal.init();
            datepickers.init();
        }
    };
}();

$(function () {
    teachersection.init();
});