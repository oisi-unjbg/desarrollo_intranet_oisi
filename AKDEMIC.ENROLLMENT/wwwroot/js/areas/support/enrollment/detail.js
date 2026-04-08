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
            url: `/matricula/alumno/horario/${$("#UserId").val()}`.proto().parseURL(),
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
    }

    return {
        init: function () {
            $("#m_calendar").fullCalendar(options);
        },
        reloadCalendar: function () {
            //var id = $("input[name=grupo]:checked").val();

            //$("#m_calendar").fullCalendar("removeEventSources");
            //$("#m_calendar").fullCalendar("addEventSource", {
            //    url: "/matricula/alumno/horario/" + id,
            //    error: function () {
            //        alert("Ocurrió un problema con el servidor");
            //    }
            //});
            $("#m_calendar").fullCalendar("refetchEvents");
        }
    };
}();

var CourseTable = function () {
    var selectedCredits = 0;

    var datatable = {
        tmpCourses: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                ordering: false,
                info: false,
                ajax: {
                    url: `/matricula/alumno/cursos/${$("#UserId").val()}`.proto().parseURL(),
                    type: "GET",
                    dataSrc: ""
                },
                paging: false,
                columns: [
                    //{
                    //    data: "year",
                    //    title: "Ciclo",
                    //    //width: "70px"
                    //},
                    {
                        data: "code",
                        title: "Código",
                        //width: "70px"
                    },
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Sección",
                        //width: "70px"
                    },
                    {
                        data: "vacancies",
                        title: "Vacantes",
                        className: "text-center",
                        //width: "70px"
                    },
                    {
                        data: "credits",
                        title: "Créditos",
                        className: "text-center",
                        //width: "70px"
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
                        .column(4)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    // Update footer
                    $(api.column(4).footer()).html(total);

                    selectedCredits = total;
                }
            },
            init: function () {
                this.object = $("#courses_table").DataTable(this.options);

                $("#courses_table").on("click", ".delete", function () {
                    var id = $(this).data("id");
                    mApp.block(".m-content");

                    $.ajax({
                        url: "/matricula/alumno/seccion/eliminar",
                        type: "POST",
                        data: {
                            id: id
                        }
                    })
                        .done(function (data) {
                            CourseTable.reloadTable();
                            CalendarBasic.reloadCalendar();
                            InitApp.reloadProceduresTable();

                            $("a[data-id='" + data + "']").removeClass("m-course__selected");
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
        },
        selectedCredits: function () {
            return selectedCredits;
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
                            return '<input type="radio" name="id" value="' + data.id + '" ' + (data.active ? "checked" : "") + ">";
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
            load: function (id) {
                var url = `/soporte/matricula/detalle/${$("#studentId").val()}/curso/secciones/${id}`.proto().parseURL();

                if (datatable.schedules.object !== undefined && datatable.schedules.object !== null) {
                    datatable.schedules.object.ajax.url(url).load();
                } else {
                    datatable.schedules.options.ajax.url = url;
                    datatable.schedules.object = $("#schedules_table").DataTable(datatable.schedules.options);
                }
            },
            adjust: function () {
                datatable.schedules.object.columns.adjust();
            }
        },
        procedures: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: `/matricula/alumno/tramites/${$("#UserId").val()}`.proto().parseURL()
                        }
                    }
                },
                sortable: false,
                pagination: false,
                columns: [
                    {
                        field: "name",
                        title: "Trámite a pagar"
                    },
                    {
                        field: "cost",
                        title: "Costo",
                        //width: 70,
                        template: function (row) {
                            return "S/. " + row.cost.toFixed(2);
                        }
                    }
                ]
            },
            init: function () {
                datatable.procedures.object = $("#procedure-table").mDatatable(datatable.procedures.options);
            },
            reload: function () {
                console.log(this.object);
                if (this.object !== null) {
                    datatable.procedures.object.reload();
                }
            }
        }
    };

    var events = {
        init: function () {
            $(".course-term").on("click", function () {
                var id = $(this).data("id");
                $("#schedules_modal").modal("show");

                ajax.course.load(id);
                datatable.schedules.load(id);

                $("a.course-selected").removeClass("course-selected");
                $(this).addClass("course-selected");
            });
        }
    };

    var ajax = {
        course: {
            load: function (id) {
                mApp.block("#course-information");

                $.ajax({
                    url: `/matricula/curso/informacion/${id}/${$("#UserId").val()}`.proto().parseURL(),
                    type: "GET"
                }).done(function (data) {
                    $("#course-code").text(data.code);
                    $("#course-name").text(data.course);
                    $("#curriculum").text(data.curriculum);
                    $("#academicyear").text(data.academicyear);
                    $("#credits").text(data.credits);
                    $("#try").text(data.time);
                }).fail(function (e) {
                    if (e.responseText !== null) $("#create_msg_txt").html(e.responseText);
                    else $("#create_msg_txt").html(_app.constants.ajax.message.error);
                    $("#create_msg").removeClass("m--hide").show();
                }).always(function () {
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
            text: "Será asignado a las secciones seleccionadas e indicará que esta de acuerdo con todos los términos y condiciones de la Universidad.",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Confirmar matrícula",
            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
            showLoaderOnConfirm: true,
            preConfirm: () => {
                return new Promise((resolve) => {
                    $.ajax({
                        url: "/matricula/alumno/confirmar".proto().parseURL(),
                        type: "POST"
                    }).done(function () {
                        swal({
                            title: "Matrícula confirmada",
                            text: "La matrícula se ha registrado satisfactoriamente",
                            type: "success",
                            confirmButtonText: "Entendido"
                        });

                        $("#btn-confirmation").addClass("m--hide");
                        $("#btn-report").removeClass("m--hide");
                        $("#btn-undo").removeClass("m--hide");

                        CourseTable.reloadTable();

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
                        mApp.block("#schedule-form");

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

                            datatable.procedures.reload();

                            $("a.course-selected").addClass("m-course__selected");
                            $("a.course-selected").removeClass("course-selected");
                        }).fail(function (e) {
                            if (e.responseText !== null) $("#create_msg_txt").html(e.responseText);
                            else $("#create_msg_txt").html(_app.constants.ajax.message.error);

                            $("#create_msg").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#schedule-form");
                        });

                    }
                });
            }
        }
    };

    return {
        init: function () {
            events.init();

            form.schedules.init();

            datatable.procedures.init();
        },
        confirmation: function () {
            confirmation();
        },
        reloadProceduresTable: function () {
            datatable.procedures.reload();
        }
    };
}();


$(function () {
    CalendarBasic.init();
    CourseTable.init();
    InitApp.init();
    //tl.pg.init({
    //    pg_caption: "Guía virtual",
    //    ready_callback: function () {
    //        $(".tlypageguide_close").html("Cerrar");
    //    }
    //});
});