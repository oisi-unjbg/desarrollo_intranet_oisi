var Sections = function () {
    var courseDatatable = null;
    var sectionsDatatable = {};
    var classScheduleDatatable = {};
    var isTermLoaded = false;
    var isAcademicYearLoaded = false;
    var termIdSelected = null;
    var buttonToWillClick = null;

    var courseSettings = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/secciones-profesores/cursos/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.tid = $(".select2-terms").val();
                d.acid = $(".select2-areacareers").val();
                d.acaprog = $(".select2-academicProgram").val();
                d.ayid = $(".select2-academicyears").val();
                d.onlyWithSections = $("#only_with_sections").is(":checked");
                d.onlyWithOutCoordinator = $("#only_without_coordinator").is(":checked");
                d.keyName = $("#search").val();
                d.curriculumId = $(".select2-curriculum").val();
            }
        },
        columns: [
            {
                className: "courses-details-control",
                orderable: false,
                data: null,
                defaultContent: `<i style="width: 20px; " class="fa fa-caret-down"></i>`
            },
            { title: "Código", data: "code" },
            { title: "Curso", data: "name" },
            { title: "Tipo", data: "courseType.name" },
            { title: "Escuela", data: "career.name" },
            { title: "Créditos", data: "credits", className: "text-center" },
            //{
            //    data: null,
            //    title: "N° de Secciones",
            //    className: "text-center",
            //    orderable: false,
            //    render: function (row) {
            //        return `<span class="section-count-${row.id}">${row.sectionCount}</span>`;
            //    }
            //},
            { title: "Responsable", data: "coordinator", className: "text-center" },
            {
                width: 240,
                orderable: false,
                data: null,
                title: "Opciones",
                render: function (row) {
                    var tpm = `<button data-id=${row.id} class='btn btn-info btn-sm m-btn m-btn--icon btn-create-section'><span>
                    <i class='la la-plus'></i><span>Sección</span></span></button>`;
                    tpm += `<button data-id=${row.id} data-coordinator=${row.coordinatorId} class='ml-1 btn btn-info btn-sm m-btn m-btn--icon btn-edit-coordinator'><span>
                    <i class='la la-edit'></i><span>Responsable</span></span></button>`;
                    return tpm;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: "Excel",
                action: function () {
                    var termId = $(".select2-terms").val();
                    var careerId = $(".select2-areacareers").val();
                    var academicProgramId = $(".select2-academicProgram").val();
                    var curriculumId = $(".select2-curriculum").val();
                    var academicYear = $(".select2-academicyears").val();
                    var onlyWithSections = $("#only_with_sections").is(":checked");
                    var onlyWithOutCoordinator = $("#only_without_coordinator").is(":checked");
                    var url = `/admin/secciones-profesores/cursos/get-reporte/excel?termId=${termId}&careerId=${careerId}&academicProgramId=${academicProgramId}&curriculumId=${curriculumId}&academicYear=${academicYear}&onlyWithSections=${onlyWithSections}&onlyWithOutCoordinator=${onlyWithOutCoordinator}`.proto().parseURL();
                    window.open(url, "_blank");
                }
            },
            {
                text: "Distribución Horaria",
                action: function () {
                    var termId = $(".select2-terms").val();
                    var careerId = $(".select2-areacareers").val();
                    var academicProgramId = $(".select2-academicProgram").val();
                    var curriculumId = $(".select2-curriculum").val();
                    var academicYear = $(".select2-academicyears").val();
                    var url = `/admin/secciones-profesores/exportar-carga-horaria-pdf?termId=${termId}&careerId=${careerId}&academicProgramId=${academicProgramId}&curriculumId=${curriculumId}&academicYear=${academicYear}`.proto().parseURL();
                    window.open(url, "_blank");
                }
            }
        ]
    };

    var sectionsSettings = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: ""
        },
        columns: [
            {
                className: "sections-details-control",
                orderable: false,
                data: null,
                defaultContent: `<i style="width: 20px;" class="fa fa-caret-right"></i>`
            },
            { title: "Código", data: "code" },
            { title: "Profesor(es)", data: "teacherNames" },
            {
                title: "N° de Matriculados",
                data: "studentsCount",
                className: "text-center"
            },
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.studentsCount > 0) {
                        tmp += `<a href="/admin/secciones-profesores/reporte-alumnos-seccion?sectionId=${row.id}" target="_blank" class='btn btn-info btn-sm m-btn m-btn--icon btn-ver-reporte'><span>
<i class='la la-cog'></i><span>Detalle</span></span></a>`;
                    } else {
                        tmp += `<a href="javascript:;" class='btn btn-info btn-sm m-btn m-btn--icon btn-ver-reporte disabled' disabled><span>
<i class='la la-cog'></i><span>Detalle</span></span></a>`;
                    }
                    tmp += "<button title='Editar' data-id='" + row.id + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-edit-section'><i class='la la-edit'></i></button>";
                    tmp += "<button title='Agregar Horario' data-id='" + row.id + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-add-schedule-section'><i class='la la-calendar'></i></button>";
                    tmp += "<button title='Eliminar' data-id='" + row.id + "' data-course='" + row.courseTerm.courseId + "' class='ml-1 btn btn-danger btn-sm m-btn--icon btn-delete-section'><i class='la la-trash'></i></button>";
                    //return `<button data-id='${row.id
                    //    }' class='btn btn-info btn-sm m-btn m-btn--icon btn-teachersection'><span><i class='la la-cog'></i><span>Profesores</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var classSchedulesSettings = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: ""
        },
        columns: [
            {
                title: "Día", data: "weekDay",
                render: function (data, type, row) {
                    return _app.constants.date.serverDays[row.weekDay];
                }
            },
            { title: "Inicio", data: "startTimeText" },
            { title: "Fin", data: "endTimeText" },
            { title: "Aula", data: "classroom.description" },
            //{ title: "Sede", data: "classroom.building.campus.name" },
            {
                title: "Tipo de Sesión",
                data: "sessionType",
                className: "text-center",
                render: function (data, type, row) {
                    var sessionTypes = {
                        1: { text: _app.constants.sessionType.theory.text, value: _app.constants.sessionType.theory.value, class: "m-badge--info" },
                        2: { text: _app.constants.sessionType.practice.text, value: _app.constants.sessionType.practice.value, class: "m-badge--brand" },
                        3: { text: _app.constants.sessionType.virtual.text, value: _app.constants.sessionType.virtual.value, class: "m-badge--accent" },
                        4: { text: _app.constants.sessionType.seminar.text, value: _app.constants.sessionType.seminar.value, class: "m-badge--focus" }
                    };
                    return `<span class=\"m-badge ${sessionTypes[row.sessionType].class} m-badge--wide\">${sessionTypes[row.sessionType].text}</span>`;
                }
            },
            { title: "Profesor(es)", data: "teacherNames" },
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row) {
                    var tpm = "";
                    tpm += "<button title='Editar' data-id='" + row.id + "' data-sectionId='" + row.sectionId + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-edit-classschedule'><i class='la la-edit'></i></button>";
                    tpm += "<button title='Eliminar' data-id='" + row.id + "' data-sectionId='" + row.sectionId + "' class='ml-1 btn btn-danger btn-sm m-btn--icon btn-delete-classschedule'><i class='la la-trash'></i></button>";
                    //tpm += `<button data-id='${row.id}' class='btn btn-info btn-sm m-btn m-btn--icon btn-teacherschedule'><span><i class='la la-cog'></i><span>Profesores</span></span></button>`;
                    return tpm;
                }
            }
        ]
    };

    var teacherSectionsSettings = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: ""
        },
        columns: [
            {
                title: "Principal", data: "isMainTeacher",
                render: function (data, type, row) {
                    return `<input type="radio" />`
                }
            },
            { title: "Profesor", data: "teacher.user.fullName" },
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row) {
                    return `<button data-id='${row.id
                        }' class='btn btn-danger btn-sm m-btn m-btn--icon btn-delete-teachersection'><i class='la la-trash'></button>`;
                }
            }
        ]
    };

    var datatable = {
        courses: {
            init: function () {
                courseDatatable = $("#courses-datatable").DataTable(courseSettings);
                this.initEvents();
            },
            initEvents: function () {
                courseDatatable.on("draw.dt",
                    function () {
                        var init = $(this).data("init");
                        if (!init) {
                            $(this).find("td.courses-details-control").addClass("m--font-brand")
                                .html("<i style='width: 20px;' class='fa fa-caret-right'></i>");
                            $(this).data("init", true);
                        }
                    });

                courseDatatable.on("click",
                    "td.courses-details-control",
                    function () {
                        var tr = $(this).closest("tr");
                        var row = courseDatatable.row(tr);

                        if (row.child.isShown()) {
                            // This row is already open - close it
                            row.child.hide();
                            tr.removeClass("shown");
                            $(this).html("<i style='width: 20px;' class='fa fa-caret-right'></i>");
                        } else {
                            // Open this row
                            $(this).html("<i style='width: 20px;' class='fa fa-caret-down'></i>");
                            var courseId = row.data().id;
                            var termId = $(".select2-terms").val();
                            row.child(datatable.sections.html(courseId, termId)).show();
                            tr.addClass("shown");
                            datatable.sections.init(courseId, termId);
                        }
                    });

                courseDatatable.on("click",
                    ".btn-edit-coordinator",
                    function () {
                        var courseId = $(this).data("id");
                        var coordinator = $(this).data("coordinator");

                        modal.teacherCoordinator.show(courseId, coordinator);
                    })
            },
            reload: function () {
                if (isTermLoaded && isAcademicYearLoaded) {
                    if (courseDatatable) {
                        $("#courses-datatable").data("init", false);
                        courseDatatable.ajax.reload();
                    } else {
                        this.init();
                    }
                }
            }
        },
        sections: {
            init: function (courseId, termId) {
                sectionsSettings.ajax.url =
                    `/admin/secciones-profesores/cursos/${courseId}/secciones/get?tid=${termId}`
                        .proto().parseURL();

                sectionsDatatable[`${courseId}-${termId}`] = {
                    datatable: $(`#sections-${courseId}-${termId}`).DataTable(sectionsSettings),
                    init: false
                };

                sectionsDatatable[`${courseId}-${termId}`].datatable.on("draw.dt",
                    function () {
                        var init = sectionsDatatable[`${courseId}-${termId}`].init;
                        if (!init) {
                            $(this).find("td.sections-details-control").addClass("m--font-brand")
                                .html("<i style='width: 20px;' class='fa fa-caret-right'></i>");
                            sectionsDatatable[`${courseId}-${termId}`].init = true;
                        }
                    });

                sectionsDatatable[`${courseId}-${termId}`].datatable.on("click",
                    "td.sections-details-control",
                    function () {
                        var tr = $(this).closest("tr");
                        var row = sectionsDatatable[`${courseId}-${termId}`].datatable.row(tr);

                        if (row.child.isShown()) {
                            // This row is already open - close it
                            row.child.hide();
                            tr.removeClass("shown");
                            $(this).html("<i style='width: 20px;' class='fa fa-caret-right'></i>");
                        } else {
                            // Open this row
                            $(this).html("<i style='width: 20px;' class='fa fa-caret-down'></i>");
                            var sectionId = row.data().id;
                            row.child(datatable.classSchedules.html(sectionId)).show();
                            tr.addClass("shown");
                            datatable.classSchedules.init(sectionId);
                        }
                    });
            },
            html: function (courseId, termId) {
                return `<table style="box-shadow: 0 0px 15px 0 rgba(0, 0, 0, 0.2)" id="sections-${
                    courseId}-${termId
                    }" class="table table-bordered table-striped table-hover"></table>`;
            }
        },
        classSchedules: {
            init: function (sectionId) {
                classSchedulesSettings.ajax.url =
                    `/admin/secciones-profesores/cursos/0/secciones/${sectionId}/horarios/get`.proto().parseURL();
                classSchedulesSettings[`${sectionId}`] =
                    $(`#classschedules-${sectionId}`).DataTable(classSchedulesSettings);
            },
            html: function (sectionId) {
                return `<table style="box-shadow: 0 0px 15px 0 rgba(0, 0, 0, 0.2)" id="classschedules-${sectionId
                    }" class="table table-bordered table-striped table-hover"></table>`;
            }
        }
    };

    var itext = {
        init: function () {
            $(".btn-will-search").click(function () {
                termIdSelected = $(".select2-terms").val();
                datatable.courses.reload();
            });
            //var timer = 0;

            $("#search").doneTyping(function () {
                if ($(".select2-areacareers").val() != null && $(".select2-areacareers").val() != _app.constants.guid.empty && $(".select2-areacareers").val() != 0 && $(this).val().lenght > 3)
                    datatable.courses.reload();
            });
        }
    }

    var select2 = {
        init: function () {
            this.terms.init();
            this.areaCareers.init();
            this.academicProgram.init();
            this.sectionCode.init();
            this.teachers.init();
            this.curriculums.init();
        },
        terms: {
            init: function () {
                $(".select2-terms").select2();
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    }).on("change",
                        function () {
                            //datatable.courses.reload();
                        });
                    isTermLoaded = true;
                    if (result.selected) {
                        $(".select2-terms").val(result.selected);
                    }
                    $(".select2-terms").trigger("change");
                });
            }
        },
        //faculties: {
        //    init: function () {
        //        $.ajax({
        //            url: "/facultades/v2/get".proto().parseURL()
        //        }).done(function (result) {
        //            $(".select2-faculties").select2({
        //                data: result.items
        //            }).on("change", function () {
        //                select2.areaCareers.init($(this).val());
        //            }).trigger("change");
        //        });
        //    }
        //},
        areaCareers: {
            init: function () {
                $(".select2-areacareers").empty();
                $(".select2-areacareers").prop("disabled", true);
                $.ajax({
                    url: `/carreras/get`
                }).done(function (result) {
                    $(".select2-areacareers").append(new Option("Todos", 0, false, false)).trigger("change");
                    $(".select2-areacareers").select2({
                        //minimumResultsForSearch: -1,
                        data: result.items
                    }).on("change",
                        function () {
                            select2.academicYears.init($(this).val());
                            select2.academicProgram.load($(this).val());
                            select2.curriculums.load($(this).val());
                        });

                    if (result.items.length > 0) {
                        $(".select2-areacareers").prop("disabled", false);
                    }

                    $(".select2-areacareers").trigger("change");
                });
            }
        },
        academicProgram: {
            init: function () {
                $(".select2-academicProgram").select2({
                    placeholder: "Seleccione un Programa",
                    disabled: true
                });

                select2.academicProgram.events();
            },
            load: function (careerId) {
                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {

                    $(".select2-academicProgram").empty();
                    $(".select2-academicProgram").append(new Option("Todos", null, false, false)).trigger("change");

                    $(".select2-academicProgram").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        //minimumResultsForSearch: -1,
                        disabled: false
                    });
                });
            },
            events: function () {
                $(".select2-academicProgram").on("change", function () {
                    //$(this).valid();
                });
            }
        },
        curriculums: {
            init: function () {
                $(".select2-curriculum").select2({
                    placeholder: "Seleccione plan de estudio",
                    disabled: true
                });
            },
            load: function (careerId) {
                if (careerId == _app.constants.guid.empty || careerId == "" || careerId == null || careerId == undefined || careerId == "0") {
                    $(".select2-curriculum").empty();
                    $(".select2-curriculum").append(new Option("Todos", null, false, false)).trigger("change");

                } else {
                    $.ajax({
                        url: `/planes-estudio/v2/programas-academicos/get?careerId=${careerId}&onlyActive=true`.proto().parseURL()
                    }).done(function (data) {
                        $(".select2-curriculum").empty();
                        $(".select2-curriculum").append(new Option("Todos", null, false, false)).trigger("change");

                        $(".select2-curriculum").select2({
                            placeholder: "Seleccione plan de estudio",
                            data: data,
                            disabled: false
                        });
                    });
                }
            }
        },
        academicYears: {
            init: function (careerId) {
                $(".select2-academicyears").empty();
                $(".select2-academicyears").prop("disabled", true);
                $.ajax({
                    url: `/carreras/${careerId}/curriculumactivo/niveles/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-academicyears").append(new Option("Todos", null, false, false)).trigger("change");
                    $(".select2-academicyears").select2({
                        minimumResultsForSearch: -1,
                        data: result.items
                    }).on("change",
                        function () {
                            //datatable.courses.reload();
                        });
                    isAcademicYearLoaded = true;
                    if (result.items.length > 0) {
                        $(".select2-academicyears").prop("disabled", false);
                    }
                    $(".select2-academicyears").trigger("change");
                });
            }
        },
        sectionCode: {
            load: function () {
                $.ajax({
                    url: "/secciones-codigo"
                })
                    .done(function (e) {
                        $("#Code").select2({
                            placeholder: "Grupos",
                            data: e
                        });
                    });
            },
            init: function () {
                this.load();
            }
        },
        teachers: {
            load: function () {
                $("#TeachersId").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/profesores/get/v2`).proto().parseURL(),
                        data: function (params) {
                            var query = {
                                searchValue: params.term,
                                page: params.page || 1,
                                isActive: true
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione docente"
                });

                $("#PrincipalTeacherId").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/profesores/get/v2`).proto().parseURL(),
                        data: function (params) {
                            var query = {
                                searchValue: params.term,
                                page: params.page || 1,
                                isActive: true
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione docente"
                });
            },
            init: function () {
                this.load();
            }
        }
    };

    var events = {
        onAddSection: function () {
            $("#courses-datatable").on("click", ".btn-create-section", function () {
                var courseId = $(this).data("id");
                modal.section.add.events.show(courseId);
                buttonToWillClick = $(this).parent().parent().find(".courses-details-control");
            });
        },
        onEditSection: function () {
            $("#courses-datatable").on("click", ".btn-edit-section", function () {
                var sectionId = $(this).data("id");
                modal.section.edit.events.show(sectionId);
            });
        },
        onDeleteSection: function () {
            $("#courses-datatable").on("click", ".btn-delete-section", function () {
                var sectionId = $(this).data("id");
                var courseId = $(this).data("course");
                swal({
                    type: "warning",
                    title: "Eliminará la sección selecionada.",
                    text: "¿Seguro que desea eliminarla?.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                type: "POST",
                                url: `/admin/secciones-profesores/cursos/0/secciones/eliminar?termId=${termIdSelected}&sectionId=${sectionId}`.proto().parseURL()
                            })
                                .done(function (data) {
                                    var sectionDatatable = sectionsDatatable[`${courseId}-${termIdSelected}`];
                                    if (sectionDatatable !== undefined && sectionDatatable !== null) {
                                        sectionDatatable.datatable.ajax.reload();
                                    }

                                    var sectionCount = $(`.section-count-${courseId}`);
                                    if (sectionCount !== null) {
                                        var currentCount = parseInt(sectionCount.text());
                                        if (currentCount !== isNaN) {
                                            $(sectionCount).text(--currentCount);
                                        }
                                    }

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
        onAddClassSChedule: function () {
            $("#courses-datatable").on("click", ".btn-add-schedule-section", function () {
                var sectionId = $(this).data("id");
                modal.classSchedule.add.events.show(sectionId);
            });
        },
        onEditClassSchedule: function () {
            $("#courses-datatable").on("click", ".btn-edit-classschedule", function () {
                var sectionId = $(this).data("sectionid");
                var classScheduleId = $(this).data("id");
                console.log()
                modal.classSchedule.edit.events.show(classScheduleId, sectionId);
            });
        },
        onDeleteSchedule: function () {
            $("#courses-datatable").on("click", ".btn-delete-classschedule", function () {
                var classScheduleId = $(this).data("id");
                var sectionId = $(this).data("sectionid");

                swal({
                    type: "warning",
                    title: "Eliminará el horario selecionado.",
                    text: "¿Seguro que desea eliminarla?.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((e) => {
                            $.ajax({
                                type: "POST",
                                url: `/admin/secciones-profesores/cursos/0/secciones/{0}/horarios/eliminar?termId=${termIdSelected}&classScheduleId=${classScheduleId}`.proto().parseURL()
                            })
                                .done(function (e) {
                                    var scheduleDatatable = classSchedulesSettings[`${sectionId}`];
                                    if (scheduleDatatable !== undefined && scheduleDatatable !== null) {
                                        scheduleDatatable.ajax.reload();
                                    }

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
            });
        },
        getPedagogicalHours: function () {
            $.ajax({
                url: "/get-horas-pedagogicas",
            })
                .done(function (e) {
                    $("#pedagogical_hours").text(e === null ? "No asignada" : `${e.value} min.`);
                });
        },
        init: function () {
            this.onAddSection();
            this.onEditSection();
            this.onAddClassSChedule();
            this.getPedagogicalHours();
            this.onDeleteSection();
            this.onDeleteSchedule();
            this.onEditClassSchedule();
        }
    };

    var modal = {
        section: {
            object: $("#section_modal"),
            form: {
                objValidate: null,
                object: $("#form_section"),
                validate: function () {
                    modal.section.form.objValidate = $("#form_section").validate({
                        rules: {
                            Code: {
                                required: true
                            },
                            Vacancies: {
                                required: true,
                                digits: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            var url = $(formElement).attr("action");
                            var formData = new FormData(formElement);
                            modal.section.object.find(":input").attr("disabled", true);
                            modal.section.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            var message = $(formElement).data("message");
                            var courseId = $(formElement).find("[name='CourseId']").val();
                            var termId = $(formElement).find("[name='TermId']").val();

                            $.ajax({
                                url: url,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (e) {
                                    var sectionDatatable = sectionsDatatable[`${courseId}-${termId}`];
                                    if (sectionDatatable !== undefined && sectionDatatable !== null) {
                                        sectionDatatable.datatable.ajax.reload();
                                    }

                                    if (buttonToWillClick != null) {
                                        if (!buttonToWillClick.parent().hasClass("shown")) {
                                            buttonToWillClick.trigger("click");
                                        }
                                    }

                                    var sectionCount = $(`.section-count-${courseId}`);
                                    if (sectionCount !== null) {
                                        var currentCount = parseInt(sectionCount.text());
                                        if (currentCount !== isNaN) {
                                            $(sectionCount).text(++currentCount);
                                        }
                                    }

                                    modal.section.object.modal("hide");
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: message,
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
                                    modal.section.object.find(":input").attr("disabled", false);
                                    modal.section.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            add: {
                events: {
                    show: function (courseId) {
                        modal.section.object.modal("show");
                        modal.section.object.find(".modal-title").text("Nueva Sección");
                        modal.section.form.object.attr("action", "/admin/secciones-profesores/cursos/0/secciones/crear");
                        modal.section.form.object.find("[name='CourseId']").val(courseId);
                        modal.section.form.object.find("[name='TermId']").val(termIdSelected);
                        modal.section.form.object.attr("data-message", "Sección agregada satisfactoriamente.");
                    }
                }
            },
            edit: {
                events: {
                    show: function (sectionId, courseId) {
                        modal.section.object.modal("show");
                        modal.section.object.find(".modal-title").text("Editar Sección");
                        modal.section.form.object.attr("action", "/admin/secciones-profesores/cursos/0/secciones/editar");
                        modal.section.form.object.find("[name='SectionId']").val(sectionId);
                        modal.section.form.object.attr("data-message", "Sección editada satisfactoriamente.");
                        modal.section.object.find(":input").attr("disabled", true);
                        modal.section.object.find("button[type='submit']").attr("disabled", true);

                        $.ajax({
                            url: `/admin/secciones-profesores/cursos/0/secciones/seccion/get?id=${sectionId}`
                        })
                            .done(function (e) {
                                modal.section.form.object.find("[name='SectionId']").val(e.id);
                                modal.section.form.object.find("[name='Code']").val(e.code).trigger("change");
                                modal.section.form.object.find("[name='Vacancies']").val(e.vacancies);
                                modal.section.form.object.find("[name='Tersection_modalmId']").val(e.termId);
                                modal.section.form.object.find("[name='CourseId']").val(e.courseId);
                                modal.section.form.object.find("[name='TermId']").val(e.termId);

                                var principalOptions = [];
                                if (e.principalTeacher != null && e.principalTeacher.length > 0) {
                                    $.each(e.principalTeacher, function (i, v) {
                                        if (!$('#PrincipalTeacherId').find("option[value='" + v.userId + "']").length) {
                                            var option = new Option(v.fullName, v.userId);
                                            $("#PrincipalTeacherId").append(option);
                                        }
                                        principalOptions[i] = v.userId;
                                    });

                                    $("#PrincipalTeacherId").val(principalOptions).trigger("change");
                                } else {
                                    $("#PrincipalTeacherId").val(null).trigger("change");
                                }

                                var options = [];
                                if (e.teacherSections != null && e.teacherSections.length > 0) {
                                    $.each(e.teacherSections, function (i, v) {
                                        if (!$('#TeachersId').find("option[value='" + v.userId + "']").length) {
                                            var option = new Option(v.fullName, v.userId);
                                            $("#TeachersId").append(option).trigger("change");;
                                        }
                                        options[i] = v.userId;
                                    })

                                    $("#TeachersId").val(options).trigger("change");
                                } else {
                                    $("#TeachersId").val(null).trigger("change");
                                }
                            })
                            .always(function () {
                                modal.section.object.find(":input").attr("disabled", false);
                                modal.section.object.find("button[type='submit']").attr("disabled", false);
                            });
                    }
                }
            },
            events: {
                onHide: function () {
                    modal.section.object.on('hide.bs.modal', function (e) {
                        modal.section.form.object.find("[name='TeachersId']").val(null).trigger("change");
                        modal.section.form.object.find("[name='PrincipalTeacherId']").val(null).trigger("change");
                        modal.section.form.object.find("[name='Code']").val(null).trigger("change");
                        modal.section.form.objValidate.resetForm();
                    });
                },
                init: function () {
                    this.onHide();
                }
            },
            init: function () {
                this.form.init();
                this.events.init();
            }
        },
        classSchedule: {
            object: $("#class_schedule_modal"),
            form: {
                objValidate: null,
                object: $("#form_class_schedule"),
                validate: function () {
                    modal.classSchedule.form.objValidate = modal.classSchedule.form.object.validate({
                        rules: {
                            WeekDay: {
                                required: true
                            },
                            StartTime: {
                                required: true
                            },
                            EndTime: {
                                required: true
                            },
                            SessionType: {
                                required: true
                            },
                            ClassroomId: {
                                required: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            var url = $(formElement).attr("action");
                            var formData = new FormData(formElement);
                            modal.classSchedule.object.find(":input").attr("disabled", true);
                            modal.classSchedule.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            var message = $(formElement).data("message");
                            var sectionId = $(formElement).find("[name='SectionId']").val();

                            $.ajax({
                                url: url,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (e) {
                                    var scheduleDatatable = classSchedulesSettings[`${sectionId}`];
                                    if (scheduleDatatable !== undefined && scheduleDatatable !== null) {
                                        scheduleDatatable.ajax.reload();
                                    }

                                    modal.classSchedule.object.modal("hide");
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: message,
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
                                    modal.classSchedule.object.find(":input").attr("disabled", false);
                                    modal.classSchedule.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            add: {
                events: {
                    show: function (sectionId) {
                        modal.classSchedule.object.modal("show");
                        modal.classSchedule.object.find(".modal-title").text("Agregar Horario");
                        modal.classSchedule.events.select2.teachers.load(sectionId);
                        modal.classSchedule.form.object.attr("action", "/admin/secciones-profesores/cursos/0/secciones/0/horarios/crear");
                        modal.classSchedule.form.object.attr("data-message", "Horario agregado satisfactoriamente.");
                        modal.classSchedule.form.object.find("[name='SectionId']").val(sectionId);
                    }
                }
            },
            edit: {
                events: {
                    show: function (classScheduleId, sectionId) {
                        modal.classSchedule.object.modal("show");
                        modal.classSchedule.object.find(".modal-title").text("Editar Horario");
                        modal.classSchedule.form.object.find("[name='SectionId']").val(sectionId);
                        modal.classSchedule.form.object.find("[name='ClassScheduleId']").val(classScheduleId);
                        modal.classSchedule.form.object.attr("data-message", "Sección editada satisfactoriamente.");
                        modal.classSchedule.form.object.attr("action", "/admin/secciones-profesores/cursos/0/secciones/0/horarios/editar");
                        modal.classSchedule.object.find(":input").attr("disabled", true);
                        modal.classSchedule.object.find("button[type='submit']").attr("disabled", true);

                        modal.classSchedule.events.select2.teachers.load(sectionId).then(() => {
                            $.ajax({
                                url: `/admin/secciones-profesores/cursos/0/secciones/0/horarios/horario/get?classScheduleId=${classScheduleId}`
                            })
                                .done(function (e) {
                                    modal.classSchedule.form.object.find("[name='ClassScheduleId']").val(e.id);
                                    modal.classSchedule.form.object.find("[name='SectionId']").val(e.sectionid);
                                    modal.classSchedule.form.object.find("[name='StartTime']").timepicker("setTime", e.startTime);
                                    modal.classSchedule.form.object.find("[name='EndTime']").timepicker("setTime", e.endTime);
                                    modal.classSchedule.form.object.find("[name='WeekDay']").val(e.weekday).trigger("change");
                                    modal.classSchedule.form.object.find("[name='SessionType']").val(e.sessionType).trigger("change");
                                    modal.classSchedule.form.object.find("[name='SelectedTeachers']").val(null).trigger("change");
                                    modal.classSchedule.form.object.find("[name='CampusId']").val(e.campusId).trigger("change");

                                    if (e.sectionGroup !== null) {
                                        modal.classSchedule.form.object.find("[name='DividedByGroups']").prop("checked", true).trigger("change");
                                        modal.classSchedule.form.object.find("[name='SectionGroupId']").val(e.sectionGroup).trigger("change");
                                    }

                                    if (modal.classSchedule.form.object.find("[name='ClassroomId']").find("option[value='" + e.classroomid + "']").length) {
                                        modal.classSchedule.form.object.find("[name='ClassroomId']").val(e.classroomid).trigger('change');
                                    } else {
                                        var newOption = new Option(e.classroomDescription, e.classroomid, true, true);
                                        modal.classSchedule.form.object.find("[name='ClassroomId']").append(newOption).trigger('change');
                                    } 


                                    //var newOption = new Option(e.classroomDescription, e.classroomid, true, true);
                                    //modal.classSchedule.form.object.find("[name='ClassroomId']").append(newOption).trigger("change");

                                    modal.classSchedule.form.object.find("[name='IgnoredTeacherIds']").val(JSON.stringify(e.teacher));

                                    if (e.teacher) {
                                        modal.classSchedule.form.object.find("[name='SelectedTeachers']").val(e.teacher).trigger("change");
                                    }

                                })
                                .always(function () {
                                    modal.classSchedule.object.find(":input").attr("disabled", false);
                                    modal.classSchedule.object.find("button[type='submit']").attr("disabled", false);
                                });
                        });
                    }
                }
            },
            events: {
                dividedByGroups: {
                    onChange: function () {
                        modal.classSchedule.object.find("[name='DividedByGroups']").on("change", function () {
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
                sectionType: {
                    onChange: function () {
                        modal.classSchedule.object.find("[name='SessionType']").on("change", function () {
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
                select2: {
                    teachers: {
                        load: function (sectionId) {
                            return new Promise((resolve, reject) => {
                                modal.classSchedule.object.find("[name='SelectedTeachers']").empty();
                                $.ajax({
                                    url: `/seccion/${sectionId}/profesores/get`.proto().parseURL()
                                }).done(function (result) {
                                    modal.classSchedule.object.find("[name='SelectedTeachers']").select2({
                                        placeholder: "Docentes",
                                        allowClear: true,
                                        minimumInputLength: 0,
                                        data: result.items
                                    });
                                    resolve();
                                });
                            });
                        },
                        clean: function () {
                            modal.classSchedule.object.find("[name='SelectedTeachers']").val(null).trigger("change");
                        },
                        init: function () {
                            modal.classSchedule.object.find("[name='SelectedTeachers']").select2({
                                placeholder: "Docentes",
                                allowClear: true,
                                minimumInputLength: 0
                            });
                        }
                    },
                    campus: {
                        init: function () {
                            $.ajax({
                                url: `/sedes/select/get`,
                                type : "GET"    
                            })
                                .done(function (e) {
                                    modal.classSchedule.object.find("[name='CampusId']").select2({
                                        data: e,
                                        placeholder: "Seleccionar sede..."
                                    }).val(null).trigger("change");

                                    modal.classSchedule.object.find("[name='ClassroomId']").attr("disabled", true);

                                    modal.classSchedule.object.find("[name='CampusId']").on("change", function () {
                                        var id = $(this).val();

                                        if (id == null || id == undefined || id == '') {
                                            modal.classSchedule.object.find("[name='ClassroomId']").attr("disabled", true);
                                        } else {
                                            modal.classSchedule.object.find("[name='ClassroomId']").attr("disabled", false);
                                        }

                                        modal.classSchedule.object.find("[name='ClassroomId']").val(null).trigger("change");
                                    })
                                })
                        }
                    },
                    classroom: {
                        init: function () {
                            modal.classSchedule.object.find("[name='ClassroomId']").select2({
                                ajax: {
                                    delay: 1000,
                                    url: (`/aular/get/v2`).proto().parseURL(),
                                    data: function (params) {
                                        var query = {
                                            q: params.term,
                                            page: params.page || 1,
                                            campusId: modal.classSchedule.object.find("[name='CampusId']").val()
                                        };
                                        return query;
                                    }
                                },
                                allowClear: true,
                                minimumInputLength: 0,
                                placeholder: "Seleccione aula"
                            });
                        }
                    },
                    weekDay: {
                        init: function () {
                            modal.classSchedule.object.find("[name='WeekDay']").select2({
                                placeholder: "Seleccionar día.",
                                minimumResultsForSearch: -1
                            });
                        }
                    },
                    sessionType: {
                        init: function () {
                            modal.classSchedule.object.find("[name='SessionType']").select2({
                                placeholder: "Seleccionar tipo de sesión.",
                                minimumResultsForSearch: -1
                            });
                        }
                    },
                    sectionGroup: {
                        init: function () {
                            $.ajax({
                                url: ("/secciones-grupos/get").proto().parseURL()
                            }).done(function (data) {
                                modal.classSchedule.object.find("[name='SectionGroupId']").select2({
                                    placeholder: "Grupos",
                                    data: data
                                });
                            });
                        }
                    },

                    init: function () {
                        this.classroom.init();
                        this.campus.init();
                        this.weekDay.init();
                        this.teachers.init();
                        this.sessionType.init();
                        this.sectionGroup.init();
                    }
                },
                datetimepickers: {
                    init: function () {
                        modal.classSchedule.object.find("[name='EndTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                        modal.classSchedule.object.find("[name='StartTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                    }
                },
                onHide: function () {
                    modal.classSchedule.object.on('hide.bs.modal', function (e) {
                        modal.classSchedule.form.object.find("[name='WeekDay']").prop("selectedIndex", 0).trigger("change");
                        modal.classSchedule.form.object.find("[name='SessionType']").prop("selectedIndex", 0).trigger("change");
                        modal.classSchedule.form.object.find("[name='ClassroomId']").val(null).trigger("change");
                        modal.classSchedule.form.object.find("[name='SelectedTeachers']").val(null).trigger("change");
                        modal.classSchedule.form.objValidate.resetForm();
                        modal.classSchedule.object.find("[name='EndTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                        modal.classSchedule.object.find("[name='StartTime']").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                        modal.classSchedule.form.object.find("[name='CampusId']").val(null).trigger("change");
                    });
                },
                init: function () {
                    this.dividedByGroups.init();
                    this.sectionType.init();
                    this.select2.init();
                    this.datetimepickers.init();
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
                this.form.init();
            }
        },
        teacherCoordinator: {
            object: $("#coordinator_modal"),
            show: function (courseId, coordinatorId) {
                modal.teacherCoordinator.object.modal("show");
                var termId = $(".select2-terms").val();
                modal.teacherCoordinator.object.find(":input").attr("disabled", true);
                modal.teacherCoordinator.object.find("[name='CourseId']").val(courseId);
                modal.teacherCoordinator.object.find("[name='TermId']").val(termId);
                modal.teacherCoordinator.object.find("[name='TeacherCoordinatorId']").empty();

                $.ajax({
                    url: `/admin/secciones-profesores/cursos/${courseId}/periodo/${termId}/docentes`,
                    type: "GEt"
                })
                    .done(function (e) {
                        modal.teacherCoordinator.object.find("[name='TeacherCoordinatorId']").select2({
                            placeholder: "Seleccionar docente",
                            data: e,
                            allowClear : true
                        });

                        modal.teacherCoordinator.object.find("[name='TeacherCoordinatorId']").val(coordinatorId).trigger("change");
                    })
                    .always(function () {
                        modal.teacherCoordinator.object.find(":input").attr("disabled", false);
                    });

            },
            form: {
                objValidate: null,
                object: $("#form_coordinator"),
                validate: function () {
                    modal.teacherCoordinator.form.objValidate = modal.teacherCoordinator.form.object.validate({
                        submitHandler: function (formElement, e) {
                            var url = "/admin/secciones-profesores/cursos/0/secciones/asignar-docente";
                            var formData = new FormData(formElement);
                            modal.teacherCoordinator.object.find(":input").attr("disabled", true);
                            modal.teacherCoordinator.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            $.ajax({
                                url: url,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (e) {
                                    courseDatatable.ajax.reload();
                                    modal.teacherCoordinator.object.modal("hide");
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Docente coordinador asignado satisfactoriamente.",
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
                                    modal.teacherCoordinator.object.find(":input").attr("disabled", false);
                                    modal.teacherCoordinator.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            init: function () {
                this.form.init();
            }
        },
        init: function () {
            this.section.init();
            this.classSchedule.init();
            this.teacherCoordinator.init();
        }
    };

    return {
        init: function () {
            select2.init();
            itext.init();
            events.init();
            modal.init();
        }
    };
}();

$(function () {
    Sections.init();
});