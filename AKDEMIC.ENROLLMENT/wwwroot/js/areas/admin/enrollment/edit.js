var studentId = $("#student_id").val();

var studentIsLockedOut = $("#student_isLockedOut").val() == "True" || $("#student_isLockedOut").val() == "true";
var studentLimitExceeded = $("#limitExceeded").val() == "True" || $("#limitExceeded").val() == "true";
var studentHasReservation = $("#hasReservation").val() == "True" || $("#hasReservation").val() == "true";

var disapprovedCourses = [];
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
            url: `/admin/matricula/alumno/${studentId}/horario`.proto().parseURL(),
            data: function () { // a function that returns an object
                return {
                    termId: $('#termId').val()
                };

            },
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
                        data.termId = $("#termId").val();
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
                        .done(function (courseId) {
                            CourseTable.reloadTable();
                            CalendarBasic.reloadCalendar();

                            $(`#${courseId}`).html("");

                            selectedCourses = selectedCourses.filter(function (elem) {
                                return elem !== courseId;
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
            data: function (data) {
                data.termId = $("#termId").val();
            },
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
        createdRow: function (row, data, dataIndex) {
            if (data.isElective) {
                $(row).addClass('m--font-info');
            }
        },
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
        reloadTable: function (callback = null) {
            courseDatatable.ajax.reload(callback);
        },
        totalRows: function () {
            return courseDatatable.data().count();
        },
        table: function () {
            return courseDatatable;
        }
    };
}();

var InitApp = function () {
    var datatable = {
        schedules: {
            object: null,
            options: getSimpleDataTableConfiguration({
                data: function (data) {
                    data.termId = $("#termId").val();
                },
                columns: [
                    {
                        data: null,
                        render: function (data) {
                            if (!data.active && data.vacancies <= 0) return " Llena ";
                            if (!data.active && data.intersection) return `<input type="radio" name="sectionId" value="${data.value}" ${(data.active ? "checked" : "")} data-intersection="${data.intersection}">` + "<br />Cruce ";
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
                var url = `/admin/matricula/curso/${course}/secciones/${studentId}/${$("#termId").val()}`.proto().parseURL();

                if (datatable.schedules.object !== undefined && datatable.schedules.object !== null) {
                    datatable.schedules.object.ajax.url(url).load();
                } else {
                    datatable.schedules.options.ajax.url = url;
                    datatable.schedules.object = $("#schedules_table").DataTable(datatable.schedules.options);
                    this.adjust();

                    $('#schedules_table').on('draw.dt', function () {
                        $("input:radio[name=sectionId]:first").attr('checked', true);
                    });
                }

                if (!$(".sectionId").is(":checked")) {
                    $("input:radio[name=sectionId][disabled=false]:first").attr('checked', true);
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
                        data.termId = $("#termId").val();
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
                        data: null,
                        title: "Curso",
                        render: function (data) {
                            if (data.requisites == null || data.requisites == "") {
                                return data.course;
                            }
                            return data.course + ` <button class="btn btn-outline-info m-btn btn-sm m-btn--icon m-btn--icon-only show-requisites" data-object="${data.proto().encode()}"><i class="la la-eye"></i></button>`;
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
                            var html = '';
                            if (data.isLocked) {
                                html = '<button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only" disabled><i class="la la-plus"></i></button>';
                            } else {
                                html = `<button class="btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only sections" data-id="${data.id}" data-time="${data.time}" data-term="${data.lastTerm}"><i class="la la-plus"></i></button>`;
                                if (data.isSelected) {
                                    html = html + ` <span id="${data.id}"> <i class="fa fa-check m--font-success"></i> </span>`;
                                } else {
                                    html = html + ` <span id="${data.id}"></span>`;
                                }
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

            },
            reload: function () {
                this.object.clear().draw();
                this.object.ajax.reload();
                this.object.columns.adjust().draw();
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
                        data.termId = $("#termId").val();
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
        payments: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ordering: false,
                paging: false,
                ajax: {
                    url: `/admin/matricula/alumno/${studentId}/conceptos`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    dataSrc: ""
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "name",
                        title: "Compromiso de Pago"
                    },
                    {
                        data: "quantity",
                        width: "50px",
                        title: "Can"
                    },
                    {
                        data: null,
                        title: "P/U",
                        width: "70px",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.unitCost.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        title: "Costo",
                        width: "70px",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.cost.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        title: "Estado",
                        width: "80px",
                        render: function (data) {
                            if (data.exonerated) 
                                return `<span class="m-badge m-badge--brand m-badge--wide">Exonerado</span>`;
                            if (data.paid) 
                                return `<span class="m-badge m-badge--success m-badge--wide">Pagado</span>`;

                            return `<span class="m-badge m-badge--danger m-badge--wide">Pendiente</span>`;
                        }
                    }
                ],

                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();

                    // Total over all pages
                    total = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return a + b.cost;
                        }, 0);

                    // Update footer
                    $(api.column(3).footer()).html("S/. " + total.toFixed(2));
                }
            },
            init: function () {
                this.object = $("#payments-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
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
                mApp.block("#course-information");

                $.ajax({
                    url: `/admin/matricula/curso/${course}/informacion/${studentId}`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#termId").val();
                    }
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
                        var courses = CourseTable.totalRows();

                        if (courses === undefined || courses === 0) {
                            swal("No hay cursos seleccionados", "Por favor seleccione un curso", "warning");
                            return false;
                        } else {
                            var included = true;

                            $.each(disapprovedCourses, function (index, value) {
                                var i = jQuery.inArray(value, selectedCourses);
                                if (i === -1) included = false;
                            });

                            var confirmationTitle = "Confirmar matrícula";
                            var confirmationText = "El estudiante será asignado a las secciones seleccionadas. ¿Desea continuar?";

                            if (!included) {
                                confirmationTitle = "Cursos desaprobados pendientes";
                                confirmationText = "Existen cursos desaprobados que no se han seleccionado. ¿Desea continuar con la matrícula?";
                            }

                            swal({
                                title: confirmationTitle,
                                text: confirmationText,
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

    var select = {
        terms: {
            init: function () {
                //datatable.careers.init();

                $("#termId").select2();

                $("#term").val($("#termId").val());

                $("#termId").on("change", function (e) {
                    $("#term").val($("#termId").val());
                    $("#alert-container").html("");

                    if (studentIsLockedOut) {

                        var text = "";
                        if (studentLimitExceeded)
                            text = "El estudiante no podrá matricularse, ya que al menos 1 curso ha sobrepasado el límite de veces (4).";
                        else if (studentHasReservation)
                            text = "El estudiante no podrá matricularse, ya que presenta una reserva de matrícula en el periodo actual.";
                        else if ($("#activeTermId").val() == $("#term").val()) {
                            text = "No esta dentro del rango de fechas para realizar una matrícula.";
                        }

                        if (text != "") {
                            $("#alert-container").html(`<div class="row">
                                <div class="col-12">
                                    <div class="m-alert m-alert--icon alert alert-danger" role="alert">
                                        <div class="m-alert__icon">
                                            <i class="la la-warning"></i>
                                        </div>
                                        <div id="error-text" class="m-alert__text">
                                            &nbsp;${text}
                                        </div>
                                    </div>
                                </div>
                            </div>`);
                        }                    
                    }

                    CourseEnrolledTable.reloadTable(function () {

                        var html = "";

                        if (CourseEnrolledTable.totalRows() !== 0) {
                            html = `<div class="row">
                                    <div class="col-12">
                                        <div class="m-alert m-alert--icon alert alert-danger" role="alert">
                                            <div class="m-alert__icon">
                                                <i class="la la-warning"></i>
                                            </div>
                                            <div id="error-text" class="m-alert__text">
                                                &nbsp;El estudiante ya realiz&oacute; la matr&iacute;cula. En caso de requerir un cambio se tendr&aacute; que realizar una rectificaci&oacute;n de matr&iacute;cula
                                            </div>
                                        </div>
                                    </div>
                                </div>`;
                        }
                        else if ($("#activeTermId").val() != $("#term").val()) {
                            html = `<div class="row">
                                    <div class="col-12">
                                        <div class="m-alert m-alert--icon alert alert-info" role="alert">
                                            <div class="m-alert__icon">
                                                <i class="la la-warning"></i>
                                            </div>
                                            <div id="error-text" class="m-alert__text">
                                                &nbsp;Atención: Favor de revisar historial de notas para verificar notas del periodo activo
                                            </div>
                                        </div>
                                    </div>
                                </div>`;
                        }

                        $("#alert-container").append(html);

                        if ((studentIsLockedOut && $("#activeTermId").val() == $("#term").val())
                            || studentLimitExceeded || studentHasReservation) {
                            $("#enrolled-container").addClass("m--hide");
                            $("#enrollment-container").addClass("m--hide");
                        }

                        if (CourseEnrolledTable.totalRows() !== 0) {
                            $("#enrolled-container").removeClass("m--hide");

                            if ($("#activeTermId").val() != $("#term").val()) {
                                $("#btn-report").attr("href", `/admin/matricula/reporte/${$("#student_id").val()}/${$("#termId").val()}`.proto().parseURL());
                                $("#btn-report-pronabec").attr("href", `/admin/matricula/reporte/${$("#student_id").val()}/${$("#termId").val()}?pronabec=true`.proto().parseURL());
                            }
                            else {
                                $("#btn-report").attr("href", `/admin/matricula/reporte/${$("#student_id").val()}`.proto().parseURL());
                                $("#btn-report-pronabec").attr("href", `/admin/matricula/reporte/${$("#student_id").val()}?pronabec=true`.proto().parseURL());
                            }

                            $("#enrollment-container").addClass("m--hide");
                        }
                        else {
                            $("#enrolled-container").addClass("m--hide");
                            $("#enrollment-container").removeClass("m--hide");
                        }
                    });

                    CalendarBasic.reloadCalendar();
                    CourseTable.reloadTable();
                    datatable.availableCourses.reload();
                });
            }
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

    var events = {
        init: function () {
            $("#update-payments-btn").click(function () {
                mApp.block("#payments-modal .modal-body");

                $.ajax({
                    url: `/admin/matricula/alumno/${studentId}/conceptos/actualizar`.proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    datatable.payments.reload();
                })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    })
                    .always(function () {
                        mApp.unblock("#payments-modal .modal-body");
                    });
            });
        }
    };

    var downloadFiles = {
        init: function () {
            $("#btnMedicalReport").on("click", function () {
                downloadFiles.medicalReport();
            });
            $("#btnSocioEconomicReport").on("click", function () {
                downloadFiles.socioEconomicReport();
            });
        },
        medicalReport: function () {
            $("#btnMedicalReport").addLoader();
            $.fileDownload(`/admin/matricula-ingresantes/imprimir/ficha-medica/estudiante/${studentId}`.proto().parseURL(), {
                httpMethod: "GET",
            })
                .done(function () {
                    $("#btnMedicalReport").removeLoader();
                    showToastrSuccess();
                })
                .fail(function (e) {
                    $("#btnMedicalReport").removeLoader();
                    var responseText = e;
                    if (responseText != "undefined") {
                        var segunda = responseText.substr(responseText.indexOf('>') + 1, responseText.length);
                        var text = segunda.substr(0, segunda.length - 6);
                        showToastrFail(text);
                    } else {
                        showToastrFail();
                    }
                });
        },
        socioEconomicReport: function () {
            $("#btnSocioEconomicReport").addLoader();
            $.fileDownload(`/admin/matricula-ingresantes/imprimir/ficha-socioeconomica/estudiante/${studentId}`.proto().parseURL(), {
                httpMethod: "GET",
            })
                .done(function () {
                    $("#btnSocioEconomicReport").removeLoader();
                    showToastrSuccess();
                })
                .fail(function (e) {
                    $("#btnSocioEconomicReport").removeLoader();
                    var responseText = e;
                    if (responseText != "undefined") {
                        var segunda = responseText.substr(responseText.indexOf('>') + 1, responseText.length);
                        var text = segunda.substr(0, segunda.length - 6);
                        showToastrFail(text);
                    } else {
                        showToastrFail();
                    }
                });
        },
    };

    return {
        init: function () {
            //events.init();
            form.schedules.init();
            form.enrollment.init();

            datatable.observations.init();
            select.terms.init();
            select.academicyears.init();
            datatable.availableCourses.init();
            datatable.payments.init();
            datatable.history.init();
            downloadFiles.init();

            events.init();

            datatable.careers.init();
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