var studentId = $("#student_id").val();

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
            url: `/admin/matricula/alumno/${studentId}/horario`.proto().parseURL(),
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
    var datatable = {
        tmpCourses: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                ordering: false,
                ajax: {
                    url: `/admin/matricula/alumno/${studentId}/cursos`.proto().parseURL(),
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        //data.termId = $("#termId").val();
                    }
                },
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
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Sección",
                        width: "70px"
                    },
                    {
                        data: "vacancies",
                        title: "Vacantes",
                        width: "70px"
                    },
                    {
                        data: "credits",
                        title: "Créditos",
                        width: "70px"
                    },
                    {
                        data: null,
                        title: " ",
                        width: "50px",
                        className: "text-center",
                        render: function (data) {
                            return '<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + data.id + '"><i class="la la-trash"></i></button>';
                        }
                    }
                ],
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();

                    // Remove the formatting to get integer data for summation
                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };

                    // Total over all pages
                    total = api
                        .column(5)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    // Update footer
                    $(api.column(5).footer()).html(total);
                }
            },
            init: function () {
                this.object = $("#courses_table").DataTable(this.options);

                $("#courses_table").on("click", ".delete", function () {
                    var id = $(this).data("id");
                    mApp.block(".m-content");

                    $.ajax({
                        url: "/admin/matricula/alumno/seccion/eliminar",
                        type: "POST",
                        data: {
                            id: id
                        }
                    })
                        .done(function () {
                            CourseTable.reloadTable();
                            CalendarBasic.reloadCalendar();

                            $(`#${id}`).html("");

                            selectedCourses = selectedCourses.filter(function (elem) {
                                return elem !== id;
                            });
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock(".m-content");
                        });
                });
            },
            reload: function () {
                this.object.clear().draw();
                this.object.ajax.reload();
            },
            count: function () {
                return this.object.data().count();
            }
        }
    };

    return {
        init: function () {
            datatable.tmpCourses.init();
        },
        reloadTable: function () {
            datatable.tmpCourses.reload();
        },
        totalRows: function () {
            return datatable.tmpCourses.count();
        }
    };
}();

var CourseEnrolledTable = function () {
    var courseDatatable;

    var options = {
        ajax: {
            url: `/admin/matricula/alumno/${studentId}/cursos-matriculados`.proto().parseURL(),
            type: "GET",
            dataSrc: ""
        },
        serverSide: false,
        paging: false,
        columns: [
            {
                data: "year",
                title: "Ciclo",
                width: 50
            },
            {
                data: "code",
                title: "Código",
                width: 70
            },
            {
                data: "course",
                title: "Curso"
            },
            {
                data: "section",
                title: "Sección",
                width: 70
            },
            {
                data: "vacancies",
                title: "Vacantes",
                width: 70
            },
            {
                data: "credits",
                title: "Créditos",
                width: 70
            }
        ],
        footerCallback: function (row, data, start, end, display) {
            var api = this.api();

            // Remove the formatting to get integer data for summation
            var intVal = function (i) {
                return typeof i === 'string' ?
                    i.replace(/[\$,]/g, '') * 1 :
                    typeof i === 'number' ?
                    i : 0;
            };

            // Total over all pages
            total = api
                .column(5)
                .data()
                .reduce(function (a, b) {
                    return intVal(a) + intVal(b);
                }, 0);

            // Update footer
            $(api.column(5).footer()).html(total);
        }
    };

    var tableInitializer = function () {
        courseDatatable = $("#courses_enrolled_table").DataTable(options);
    };

    return {
        init: function () {
            tableInitializer();
        },
        reloadTable: function () {
            courseDatatable.reload();
        },
        totalRows: function () {
            //if (courseDatatable.getTotalRows() === 0) return 0;
            //return courseDatatable.getTotalRows();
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
                        render: function (data) {
                            if (!data.active && data.vacancies <= 0) return " Llena ";
                            if (!data.active && data.intersection) return " Cruce ";
                            return '<input type="radio" name="sectionId" value="' + data.id + '" ' + (data.active ? "checked" : "") + ">";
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
                var url = `/admin/matricula/curso/${course}/secciones/${studentId}`.proto().parseURL();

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
                    url: `/admin/matricula/alumno/${studentId}/cursos-disponibles`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        //data.termId = $("#termId").val();
                    }
                },
                orderable: [],
                paging: true,
                pageLength: 10,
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
                        data: "course",
                        title: "Curso"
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
                        width: "70px",
                        className: "text-left",
                        render: function (data) {
                            var html = '<button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only sections" data-id="' + data.id + '"><i class="la la-plus"></i></button>';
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
                        disapprovedCourses.push(data.id);
                    }
                }
            },
            init: function () {
                this.object = $("#availablecourses_table").DataTable(this.options);

                $("#availablecourses_table")
                    .on("click", ".sections", function () {
                        var id = $(this).data("id");

                        $("#schedules_modal").modal("show");

                        ajax.course.load(id);
                        datatable.schedules.load(id);
                    });

                $('#generalSearch').on('keyup', function () {
                    datatable.availableCourses.object.search(this.value).draw();
                });
            },
            reload: function () {
                this.object.clear().draw();
                this.object.ajax.reload();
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
                    url: `/admin/matricula/observaciones/${studentId}`.proto().parseURL(),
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
                        title: "Descargar",
                        data: null,
                        render: function (data) {
                            if (!data.hasFile) {
                                return "---";
                            }
                            var url = `/admin/matricula/observaciones/${data.id}/descargar`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon" download><span><i class="la la-download"></i><span> Descargar </span></span></a>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#observations-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },

    };

    var ajax = {
        course: {
            load: function (course) {
                mApp.block("#course-information");

                $.ajax({
                    url: `/admin/matricula/curso/${course}/informacion/${studentId}`.proto().parseURL(),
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
                        mApp.unblock("#course-information");
                    });
            }
        }
    };

    var confirmation = function () {

        var courses = CourseTable.totalRows();

        if (courses === 0) {
            swal("No hay cursos seleccionados", "Por favor seleccione un curso", "warning");
            return;
        }

        swal({
            title: "Confirmar matrícula",
            text: "El estudiante será asignado a las secciones seleccionadas. ¿Desea continuar?",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Confirmar matrícula",
            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
            showLoaderOnConfirm: true,
            preConfirm: () => {
                return new Promise((resolve) => {
                    $.ajax({
                        url: "/admin/matricula/alumno/confirmar".proto().parseURL(),
                        type: "POST",
                        data: {
                            id: studentId
                        }
                    }).done(function () {
                        swal({
                            title: "Matrícula confirmada",
                            text: "La matrícula se ha registrado satisfactoriamente",
                            type: "success",
                            confirmButtonText: "Entendido"
                        });

                        window.location.href = window.location.href;
                        //window.location = `/admin/matricula/alumno/editar/${studentId}`;

                        //CourseEnrolledTable.reloadTable();
                        //datatable.observations.reload();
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
                    });
                });
            },
            allowOutsideClick: () => !swal.isLoading()
        });
    };

    var form = {
        schedules: {
            init: function () {
                $("#schedule-form").validate({
                    submitHandler: function (e) {

                        $(".btn-submit").each(function (index, element) {
                            $(this).addLoader();
                        });

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            $("#schedules_modal").modal("hide");
                            $("#create_msg").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            CourseTable.reloadTable();
                            CalendarBasic.reloadCalendar();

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
                });
            }
        },
        enrollment: {
            init: function () {
                $("#enrollment-form").validate({
                    submitHandler: function (e) {
                        var courses = CourseTable.totalRows();

                        if (courses === undefined || courses === 0) {
                            swal("No hay cursos seleccionados", "Por favor seleccione un curso", "warning");
                            return false;
                        } else {
                            swal({
                                title: "Confirmar matrícula",
                                text: "El estudiante será asignado a las secciones seleccionadas. ¿Desea continuar?",
                                type: "warning",
                                showCancelButton: true,
                                confirmButtonText: "Confirmar matrícula",
                                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                                cancelButtonText: "Cancelar",
                                showLoaderOnConfirm: true,
                                preConfirm: () => {
                                    return new Promise((resolve) => {

                                        var formData = new FormData($(e)[0]);

                                        $.ajax({
                                            url: $(e).attr("action"),
                                            type: "POST",
                                            data: formData,
                                            contentType: false,
                                            processData: false
                                        }).done(function () {
                                            swal({
                                                title: "Matrícula confirmada",
                                                text: "La matrícula se ha registrado satisfactoriamente",
                                                type: "success",
                                                confirmButtonText: "Entendido",
                                                allowOutsideClick: false
                                            }).then((result) => {
                                                window.location.href = window.location.href;
                                            });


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
                                        });
                                    });
                                },
                                allowOutsideClick: () => !swal.isLoading()
                            });
                        }




                        return false;
                    }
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
        },
        confirmation: function () {
            confirmation();
        }
    };
}();

$(function () {

    CourseEnrolledTable.init();
    CalendarBasic.init();
    CourseTable.init();

    InitApp.init();
});