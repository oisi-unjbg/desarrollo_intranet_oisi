var studentId = $("#student_id").val();
var selectedCourses = [];

var CalendarBasic = function () {
    var options = {
        locale: "es",
        height: 500,
        header: false,
        editable: false,
        firstDay: 1,
        businessHours: {
            dow: [1, 2, 3, 4, 5, 6], // Lunes - Sabado (0=Domingo)
            start: "07:00", // hora inicial
            end: "24:00" // hora fin
        },
        defaultView: "agendaWeek",
        allDaySlot: false,
        minTime: "06:00:00",
        maxTime: "24:00:00",
        slotDuration: "00:30:00",
        columnFormat: "dddd",
        dayNames: ["Domingo", "Lunes", "Martes", "Miércoles",
            "Jueves", "Viernes", "Sábado"],
        hiddenDays: [0],
        events: {
            url: `/admin/rectificacion-matricula/alumno/${studentId}/horario`.proto().parseURL(),
            error: function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }
        },
        eventRender: function (event, element) {
            if (element.hasClass("fc-day-grid-event")) {
                element.data("content", event.description);
                element.data("placement", "top");
                mApp.initPopover(element);
            } else if (element.hasClass("fc-time-grid-event")) {
                element.find(".fc-title").append('<div class="fc-description">' + event.description + "</div>");
            } else if (element.find(".fc-list-item-title").lenght !== 0) {
                element.find(".fc-list-item-title").append('<div class="fc-description">' + event.description + "</div>");
            }
        }
    };

    return {
        init: function () {
            $("#m_calendar").fullCalendar(options);
        },
        reloadCalendar: function () {
            $("#m_calendar").fullCalendar("refetchEvents");
        }
    };
}();

var CourseTable = function () {
    var courseDatatable;
    var totalRows = 0;

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/admin/rectificacion-matricula/alumno/${studentId}/cursos`.proto().parseURL()
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
            {
                field: "year",
                title: "Ciclo",
                width: 50
            },
            {
                field: "code",
                title: "Código",
                width: 70
            },
            {
                field: "course",
                title: "Curso"
            },
            {
                field: "section",
                title: "Sección",
                width: 70
            },
            {
                field: "vacancies",
                title: "Vacantes",
                width: 70
            },
            {
                field: "credits",
                title: "Créditos",
                width: 70
            },
            {
                field: "options",
                title: " ",
                width: 100,
                textAlign: "center",
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    totalRows++;

                    return '<button type="button" class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only sections" data-id="' + row.courseId + '"><i class="la la-edit"></i></button> ' +
                        '<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + row.id + '"><i class="la la-trash"></i></button>';
                }
            }
        ]
    };

    var deleteSection = function (id) {
        mApp.block(".m-content");
        $.ajax({
            url: "/admin/rectificacion-matricula/alumno/seccion/eliminar",
            type: "POST",
            data: {
                id: id
            }
        })
            .done(function (data) {
                CourseTable.reloadTable();
                CalendarBasic.reloadCalendar();

                $(`#${data}`).html("");

                selectedCourses = selectedCourses.filter(function (elem) {
                    return elem !== data;
                });

                $("#btnConfirm").removeClass("m--hide");
            })
            .fail(function (e) {
                if (e.responseText !== null)
                    toastr.error(e.responseText, _app.constants.toastr.title.error);
                else
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            })
            .always(function () {
                mApp.unblock(".m-content");
            });
    };

    var footer = function () {
        mApp.block(".m-content");

        $.ajax({
            url: `/admin/rectificacion-matricula/alumno/${studentId}/cursos`.proto().parseURL(),
            type: "GET"
        }).done(function (data) {
            var credit = 0;
            for (var i = 0; i < data.length; i++) {
                credit = credit + data[i].credits;
            }
            $("#tbfooter").remove();
            $("#courses_table").find('table').append('<tfoot id="tbfooter" class="m-datatable__foot"><tr class="m-datatable__row"> <th class="m-datatable__cell">Total de Créditos Seleccionados:</th> <td class="m-datatable__cell"> ' + credit + ' </td> </tr></tfoot>');

        })
            .fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            })
            .always(function () {
                mApp.unblock(".m-content");
            });


    };

    var tableInitializer = function () {
        courseDatatable = $("#courses_table").mDatatable(options);

        $("#courses_table")
            .on("click", ".sections", function () {
                var id = $(this).data("id");

                $("#schedules_modal").modal("show");

                InitApp.loadSectionModal(id);
            });

        $("#courses_table")
            .on("click", ".delete", function () {
                var id = $(this).data("id");
                deleteSection(id);
            });

        $("#courses_table").on("m-datatable--on-init", function () {
            var totalCredits = 0;

            $(`#${this.id} td[data-field="credits"]`).each(function () {
                var value = $(this).text();
                if (!isNaN(value) && value.length > 0 && !isNaN(parseInt(value))) {
                    totalCredits += parseInt(value);
                }
            });
            $("#tbfooter").remove();
            $("#courses_table").find('table').append('<tfoot id="tbfooter" class="m-datatable__foot"><tr class="m-datatable__row"> <th class="m-datatable__cell">Total de Créditos Seleccionados:</th> <td class="m-datatable__cell"> ' + totalCredits + ' </td> </tr></tfoot>');
        });
    };

    return {
        init: function () {
            tableInitializer();
            //footer();
        },
        reloadTable: function () {
            totalRows = 0;
            courseDatatable.reload();
            footer();
        },
        totalRows: function () {
            //if (courseDatatable.getTotalRows() === 0) return 0;
            //return courseDatatable.getTotalRows();
            return totalRows;
        }
    };
}();

var CourseEnrolledTable = function () {
    var courseDatatable;
    var directdCourseDatatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/admin/rectificacion-matricula/alumno/${studentId}/cursos-matriculados`.proto().parseURL()
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
            {
                field: "year",
                title: "Ciclo",
                width: 50
            },
            {
                field: "code",
                title: "Código",
                width: 70
            },
            {
                field: "course",
                title: "Curso"
            },
            {
                field: "section",
                title: "Sección",
                width: 70
            },
            {
                field: "vacancies",
                title: "Vacantes",
                width: 70
            },
            {
                field: "credits",
                title: "Créditos",
                width: 70
            }
        ]
    };
    var directedCourseOptions = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/admin/rectificacion-matricula/alumno/${studentId}/cursos-dirigidos`.proto().parseURL()
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
            //{
            //    field: "year",
            //    title: "Ciclo",
            //    width: 50
            //},
            {
                field: "coursecode",
                title: "Código",
                width: 70
            },
            {
                field: "coursename",
                title: "Curso"
            },
            //{
            //    field: "section",
            //    title: "Sección",
            //    width: 70
            //},
            //{
            //    field: "vacancies",
            //    title: "Vacantes",
            //    width: 70
            //},
            {
                field: "teacher",
                title: "Docente",
            },
            {
                field: "options",
                title: " ",
                width: 100,
                textAlign: "center",
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    $("#directed_courses_enrolled_div").removeClass("m--hide");
                    return '<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete-directed-course" data-id="' + row.id + '"><i class="la la-trash"></i></button>';
                }
            }
        ]
    };
    var tableInitializer = function () {
        courseDatatable = $("#courses_enrolled_table").mDatatable(options);
    };
    var directdTableInitializer = function () {
        directdCourseDatatable = $("#directed_courses_enrolled_table").mDatatable(directedCourseOptions);

        directdCourseDatatable.on("click", ".delete-directed-course", function () {
            var id = $(this).data("id");
            swal({
                title: "¿Está seguro?",
                text: "El curso dirigido sera eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Si, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/admin/rectificacion-matricula/alumno/${studentId}/cursos-dirigidos/eliminar/${id}`,
                        type: "POST",
                        data: {
                            directedcourseid: id
                        },
                        success: function () {
                            directdCourseDatatable.reload();
                            swal({
                                title: _app.constants.toastr.title.success,
                                text: "El curso dirigido ha sido eliminado",
                                type: "success",
                                confirmButtonText: "Entendido"
                            });
                            //toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            swal({
                                title: _app.constants.toastr.title.error,
                                text: _app.constants.toastr.message.error.task,
                                type: "error",
                                confirmButtonText: "Entendido"
                            });
                        }
                    });
                }
            });
        });
    };
    var footerEnrolled = function () {
        mApp.block(".m-content");

        $.ajax({
            url: `/admin/rectificacion-matricula/alumno/${studentId}/cursos-matriculados`.proto().parseURL(),
            type: "GET"
        }).done(function (data) {
            var credit = 0;
            for (var i = 0; i < data.length; i++) {
                credit = credit + data[i].credits;
            }
            $("#tbfooterEnrolled").remove();
            $("#courses_enrolled_table").find('table').append('<tfoot id="tbfooterEnrolled" class="m-datatable__foot"><tr class="m-datatable__row"> <th class="m-datatable__cell">Total de Créditos Seleccionados:</th> <td class="m-datatable__cell"> ' + credit + ' </td> </tr></tfoot>');

        })
            .fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            })
            .always(function () {
                mApp.unblock(".m-content");
            });


    };

    return {
        init: function () {
            tableInitializer();
            directdTableInitializer();
            footerEnrolled();
        },
        reloadTable: function () {
            if (courseDatatable != null && courseDatatable != undefined) {
                courseDatatable.reload();
                footerEnrolled();
            }
        },
        reloadDirectedTable: function () {
            directdCourseDatatable.reload();
        },
        totalRows: function () {
            if (courseDatatable.getTotalRows() === 0) return 0;
            return courseDatatable.getTotalRows();
        }
    };
}();

var InitApp = function () {

    var datatable = {
        schedules: {
            object: null,
            options: getSimpleDataTableConfiguration({
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: null
                        }
                    }
                },
                columns: [
                    {
                        data: null,
                        width: "20px",
                        render: function (data) {
                            if (!data.active && data.vacancies <= 0) return " Llena ";
                            if (!data.active && data.intersection) return `<input type="radio" name="sectionId" value="${data.value}" ${(data.active ? "checked" : "")} data-intersection="${data.intersection}">` + "<br /> Cruce ";
                            //return " Cruce ";
                            return `<input type="radio" name="sectionId" value="${data.value}" ${(data.active ? "checked" : "")} data-intersection="${data.intersection}">`;
                        }
                    },
                    {
                        data: "section"
                    },
                    {
                        data: "schedules"
                    },
                    {
                        data: "teachers"
                    },
                    {
                        data: "vacancies"
                    }
                ],
                paging: false,
                ordering: false
            }),
            load: function (course) {
                var url = `/admin/rectificacion-matricula/curso/${course}/secciones/${studentId}`.proto().parseURL();

                if (datatable.schedules.object !== undefined && datatable.schedules.object !== null) {
                    datatable.schedules.object.ajax.url(url).load();
                } else {
                    datatable.schedules.options.ajax.url = url;
                    datatable.schedules.object = $("#schedules_table").DataTable(datatable.schedules.options);
                    this.adjust();
                }
            },
            adjust: function () {
                datatable.schedules.object.columns.adjust().draw();
            }
        },
        availableCourses: {
            object: null,
            options: {
                serverSide: false,
                filter: true,
                ordering: false,
                ajax: {
                    url: `/admin/rectificacion-matricula/alumno/${studentId}/cursos-disponibles`.proto().parseURL(),
                    type: "GET",
                },
                orderable: [],
                paging: false,
                columns: [
                    {
                        data: "year",
                        title: "Ciclo",
                        width: "50px"
                    },
                    {
                        data: "code",
                        title: "Código",
                        width: "70px"
                    },
                    {
                        data: null,
                        title: "Curso",
                        render: function (data) {
                            if (data.requisites == null || data.requisites == "") {
                                return data.course;
                            }
                            return data.course + ` <button class="btn btn-outline-info m-btn m-btn--icon m-btn--icon-only show-requisites" data-object="${data.proto().encode()}"><i class="la la-eye"></i></button>`;
                        }
                    },
                    {
                        data: "credits",
                        title: "Créditos",
                        width: "70px"
                    },
                    {
                        data: "time",
                        title: "Vez",
                        width: "70px"
                    },
                    {
                        data: null,
                        title: "Tipo",
                        width: "70px",
                        render: function (data) {
                            if (data.isElective) {
                                return ' Elec. ';
                            } else {
                                return ' Oblig. ';
                            }
                        }
                    },
                    {
                        data: null,
                        title: "#",
                        width: "100px",
                        className: "text-left",
                        render: function (data) {
                            var html = `<button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only sections" data-id="${data.id}" data-time="${data.time}" data-term="${data.lastTerm}"><i class="la la-plus"></i></button>`;
                            if (data.isSelected) {
                                html = html + ` <span id="${data.id}"> <i class="fa fa-check m--font-success"></i> </span>`;
                            } else {
                                html = html + ` <span id="${data.id}"></span>`;
                            }
                            return html;
                        }
                    }
                ],
                createdRow: function (row, data, dataIndex) {
                    if (data.time !== 1) {
                        $(row).addClass("disapproved-course");
                        //disapprovedCourses.push(data.id);
                    }
                }
            },
            init: function () {
                this.object = $("#availablecourses_table").DataTable(this.options);

                $("#availablecourses_table")
                    .on("click", ".sections", function () {
                        var id = $(this).data("id");
                        $("#time").val($(this).data("time"));
                        $("#term").val($(this).data("term"));
                        $("#schedules_modal").modal("show");

                        ajax.course.load(id);
                        datatable.schedules.load(id);
                    });

                $('#generalSearch').on('keyup', function () {
                    datatable.availableCourses.object.search(this.value).draw();
                });

                $("#availablecourses_table")
                    .on("click", ".show-requisites", function () {
                        var object = $(this).data("object");
                        object = object.proto().decode();
                        $("#requisites-list").html(object.requisites);
                        $("#requisites-modal").modal("show");
                    });
            }
        },
        observations: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ordering: false,
                ajax: {
                    url: `/admin/rectificacion-matricula/observaciones/${studentId}`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = "";
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Usuario",
                        data: "user"
                    },
                    {
                        data: null,
                        title: "Observaciones",
                        orderable: false,
                        render: function (data) {
                            return `<button class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only btn-observations" data-obs="${data.proto().encode()}" title="Observaciones"><i class="la la-eye"></i></button>`;
                        }
                    },
                    {
                        title: "Descargar",
                        data: null,
                        render: function (data) {
                            if (!data.hasFile) {
                                return "---";
                            }
                            var url = `/admin/rectificacion-matricula/observaciones/${data.id}/descargar`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon" download><span><i class="la la-download"></i><span> Descargar </span></span></a>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#observations-table").DataTable(this.options);

                this.object.on("click", ".btn-observations", function () {

                    var object = $(this).data("obs");
                    object = object.proto().decode();

                    var info = object.log;
                    $("#rectification-observations").html(info);
                    $("#observations-modal").modal("toggle");
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        //evaluations: {
        //    object: null,
        //    options: {
        //        data: {
        //            source: {
        //                read: {
        //                    method: "GET",
        //                    url: `/admin/rectificacion-matricula/alumno/${studentId}/evaluaciones`.proto().parseURL()
        //                }
        //            }
        //        },
        //        sortable: false,
        //        pagination: false,
        //        columns: [
        //            {
        //                field: "code",
        //                title: "Código",
        //                width: 70
        //            },
        //            {
        //                field: "course",
        //                title: "Curso"
        //            },
        //            {
        //                field: "teacher",
        //                title: "Docente",
        //            },
        //            {
        //                field: "options",
        //                title: " ",
        //                width: 100,
        //                textAlign: "center",
        //                sortable: false, // disable sort for this column
        //                filterable: false, // disable or enable filtering
        //                template: function (row) {
        //                    $("#evaluations-container").removeClass("m--hide");
        //                    return '<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete-evaluation" data-id="' + row.id + '"><i class="la la-trash"></i></button>';
        //                }
        //            }
        //        ]
        //    },
        //    init: function () {
        //        this.object = $("#evaluations-table").mDatatable(this.options);

        //        this.object.on("click", ".delete-evaluation", function () {
        //            var id = $(this).data("id");
        //            swal({
        //                title: "¿Está seguro?",
        //                text: "La evaluación extraordinaria programada será eliminada.",
        //                type: "warning",
        //                showCancelButton: true,
        //                confirmButtonText: "Si, eliminarla",
        //                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
        //                cancelButtonText: "Cancelar"
        //            }).then(function (result) {
        //                if (result.value) {
        //                    $.ajax({
        //                        url: `/admin/rectificacion-matricula/alumno/${studentId}/evaluaciones/eliminar`,
        //                        type: "POST",
        //                        data: {
        //                            evaluationId: id
        //                        },
        //                        success: function () {
        //                            datatable.evaluations.reload();

        //                            swal({
        //                                title: _app.constants.toastr.title.success,
        //                                text: "El curso dirigido ha sido eliminado",
        //                                type: "success",
        //                                confirmButtonText: "Entendido"
        //                            });
        //                        },
        //                        error: function () {
        //                            swal({
        //                                title: _app.constants.toastr.title.error,
        //                                text: _app.constants.toastr.message.error.task,
        //                                type: "error",
        //                                confirmButtonText: "Entendido"
        //                            });
        //                        }
        //                    });
        //                }
        //            });
        //        });
        //    },
        //    reload: function () {
        //        this.object.reload();
        //    }
        //},
        history: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: false,
                filter: true,
                lengthChange: false,
                paging: false,
                ordering: false,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: `/admin/rectificacion-matricula/alumno/${studentId}/historial-academico`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                orderable: [],
                columns: [
                    {
                        title: "Ciclo",
                        //searchable: false,
                        data: "year"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Créditos",
                        searchable: false,
                        data: "credits"
                    },
                    {
                        title: "N° veces",
                        searchable: false,
                        data: null,
                        render: function (data) {
                            return data.tries === 0 ? " - " : data.tries;
                        }
                    },
                    {
                        title: "Nota",
                        searchable: false,
                        data: null,
                        render: function (data) {
                            if (data.validated) {
                                if (data.grade <= 0)
                                    return `<a href="#" data-id="${data.id}" class="show-equiv"><span class="m--font-info"> CE </span></a>`;
                                else
                                    return `<a href="#" data-id="${data.id}" class="show-equiv"><span class="m--font-info"> ${data.grade} </span></a>`;
                            }

                            return data.tries === 0 ? " - " : (data.grade < 11 ? `<span style="color: red;">${data.grade}</span>` : data.grade);
                        }
                    },
                    {
                        title: "Semestre",
                        searchable: false,
                        data: null,
                        render: function (data) {
                            return data.tries === 0 ? " - " : data.term;
                        }
                    },
                    {
                        title: "Estado",
                        searchable: false,
                        data: "status"
                    }
                ]
            },
            init: function () {
                datatable.history.object = $("#history_table").DataTable(datatable.history.options);

                $('#history-search').on('keyup', function () {
                    datatable.history.object.search(this.value).draw();
                });
            }
        },
        careers: {
            object: null,
            options: {
                serverSide: false,
                paging: false,
                ordering: false,
                ajax: {
                    url: `/admin/matricula/alumno/${studentId}/carreras`.proto().parseURL(),
                    type: "GET",
                    dataSrc: ""
                },
                orderable: [],
                columns: [
                    {
                        title: "#",
                        data: "number"
                    },
                    {
                        title: "Alumno",
                        data: "code"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    }
                ]
            },
            init: function () {
                this.object = $("#careers-table").DataTable(this.options);
            }
        },
    };

    var ajax = {
        course: {
            load: function (course) {
                mApp.block("#schedules_modal .modal-body");

                $.ajax({
                    url: `/admin/rectificacion-matricula/curso/${course}/informacion/${studentId}`.proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $("#course-code").text(data.code);
                    $("#course-name").text(data.course);
                    $("#curriculum").text(data.curriculum);
                    $("#academicyear").text(data.academicyear);
                })
                    .fail(function (e) {
                        if (e.responseText !== null) $("#create_msg_txt").html(e.responseText);
                        else $("#create_msg_txt").html(_app.constants.ajax.message.error);
                        $("#create_msg").removeClass("m--hide").show();
                    })
                    .always(function () {
                        mApp.unblock("#schedules_modal .modal-body");
                    });
            }
        }
    };

    var confirmation = function (e) {

        var courses = CourseTable.totalRows();

        if (courses === 0) {
            swal({
                title: "¿Anular matrícula del estudiante?",
                text: "El estudiante será removido de las secciones anteriores de ser el caso. ¿Desea continuar?",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Confirmar",
                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        confirmationAjax(e);
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        }
        else {
            confirmationAjax(e);
        }
    };

    var confirmationAjax = function (e) {



        var formData = new FormData($(e)[0]);

        mApp.block(".m-content");

        $.ajax({
            url: $(e).attr("action"),
            type: "POST",
            data: formData,
            contentType: false,
            processData: false
            //url: "/admin/rectificacion-matricula/alumno/confirmar".proto().parseURL(),
            //type: "POST",
            //data: {
            //    id: studentId
            //}
        }).done(function () {
            swal({
                title: "Matrícula confirmada",
                text: "La rectificación de matrícula se ha registrado satisfactoriamente",
                type: "success",
                confirmButtonText: "Entendido"
            });

            datatable.observations.reload();
            $("#enrollment-form").resetForm();
            $("#btnConfirm").addClass("m--hide");

            CourseEnrolledTable.reloadTable();
        }).fail(function (e) {
            if (e.responseText !== null && e.responseText !== "")
                swal({
                    title: "Matrícula fallida",
                    text: e.responseText,
                    type: "error",
                    confirmButtonText: "Entendido"
                });
            else {
                swal.close();
                toastr.error(_app.constants.toastr.message.error.task, "Error");
            }
        }).always(function () {
            mApp.unblock(".m-content");
        });
    };

    var form = {
        schedules: {
            init: function () {
                $("#schedule-form").validate({
                    submitHandler: function (e) {
                        var hasIntersection = $('input[name="sectionId"]:checked').data("intersection");
                        var time = $("#time").val();
                        var term = $("#term").val();

                        if (time == 4) {
                            swal({
                                title: "Matricula por cuarta vez",
                                text: `Se seleccionó un curso por cuarta vez, fue llevado el periodo ${term}. ¿Está seguro de continuar?`,
                                type: "warning",
                                showCancelButton: true,
                                confirmButtonText: "Confirmar",
                                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                                cancelButtonText: "Cancelar",
                            }).then(function (result) {
                                if (result.value) {
                                    if (hasIntersection == true) {
                                        swal({
                                            title: "La sección presenta cruce",
                                            text: "¿Desea continuar y asignar la sección a la matrícula del estudiante?",
                                            type: "warning",
                                            showCancelButton: true,
                                            confirmButtonText: "Confirmar",
                                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                                            cancelButtonText: "Cancelar",
                                        }).then(function (result) {
                                            if (result.value) {
                                                form.schedules.ajax(e);
                                            }
                                        });
                                    }
                                    else form.schedules.ajax(e);
                                }
                            });
                        }
                        else if (hasIntersection == true) {
                            swal({
                                title: "La sección presenta cruce",
                                text: "¿Desea continuar y asignar la sección a la matrícula del estudiante?",
                                type: "warning",
                                showCancelButton: true,
                                confirmButtonText: "Confirmar",
                                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                                cancelButtonText: "Cancelar",
                            }).then(function (result) {

                                if (result.value) {
                                    form.schedules.ajax(e);
                                }
                            });
                        }
                        else form.schedules.ajax(e);
                    }
                });
            },
            ajax: function (e) {
                $(".btn-submit").each(function (index, element) {
                    $(this).addLoader();
                });

                $.ajax({
                    url: $(e).attr("action"),
                    type: "POST",
                    data: $(e).serialize()
                }).done(function (id) {
                    $("#schedules_modal").modal("hide");
                    $("#create_msg").addClass("m--hide");

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                    CourseTable.reloadTable();
                    CalendarBasic.reloadCalendar();

                    $(`#${id}`).html(`<i class="fa fa-check m--font-success"></i>`);
                    selectedCourses.push(id);

                    $("#btnConfirm").removeClass("m--hide");
                }).fail(function (e) {
                    if (e.responseText !== null) $("#create_msg_txt").html(e.responseText);
                    else $("#create_msg_txt").html(_app.constants.ajax.message.error);

                    $("#create_msg").removeClass("m--hide").show();
                }).always(function () {
                    //$(".btn-submit").removeLoader();
                    //mApp.unblock("#termForm");

                    $(".btn-submit").each(function (index, element) {
                        $(this).removeLoader();
                    });
                });
            }
        },
        enrollment: {
            init: function () {
                $("#enrollment-form").validate({
                    submitHandler: function (e) {
                        confirmation(e);
                        return false;
                    }
                });
            }
        }
    };

    var select = {
        init: function () {
            this.academicyears.init();
        },
        academicyears: {
            init: function () {
                $.ajax({
                    url: `/planes-estudio/${$("#CurriculumId").val()}/niveles/get`.proto().parseURL()
                }).done(function (result) {
                    result.items.unshift({ id: "-1", text: "Todos" });
                    $("#academicyear-select").select2({
                        data: result.items
                    });

                    $("#academicyear-select").on("change", function (e) {
                        var value = this.value;
                        console.log(value);
                        if (value == "-1") {
                            value = "";
                        }
                        datatable.history.object.column(0).search(value).draw();
                    });
                });
            }
        }
    };

    return {
        init: function () {
            //events.init();
            datatable.availableCourses.init();
            form.schedules.init();
            form.enrollment.init();

            datatable.observations.init();
            //datatable.evaluations.init();
            datatable.history.init();
            select.init();

            datatable.careers.init();
        },
        confirmation: function () {
            confirmation();
        },
        loadSectionModal: function (id) {
            ajax.course.load(id);
            datatable.schedules.load(id);
        }
    };
}();

$(function () {

    CalendarBasic.init();
    CourseTable.init();
    CourseEnrolledTable.init();

    InitApp.init();
});