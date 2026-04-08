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
            url: "/cursos-habiles/alumno/horario".proto().parseURL(),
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
    var courseDatatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: "/cursos-habiles/alumno/cursos".proto().parseURL()
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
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
                width: 50,
                textAlign: "center",
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    return '<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + row.id + '"><i class="la la-trash"></i></button>';
                }
            }
        ]
    }

    var deleteSection = function (id) {

        mApp.block(".m-content");

        $.ajax({
            url: "/cursos-habiles/alumno/seccion/eliminar",
            type: "POST",
            data: {
                id: id
            }
        }).done(function () {
            CourseTable.reloadTable();
            CalendarBasic.reloadCalendar();
        })
            .fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            })
            .always(function () {
                mApp.unblock(".m-content");
            });
    };

    var tableInitializer = function () {
        courseDatatable = $(".m-datatable").mDatatable(options);

        $(".m-datatable")
            .on("click", ".delete", function () {
                var id = $(this).data("id");
                deleteSection(id);
            });
    }

    return {
        init: function () {
            tableInitializer();
        },
        reloadTable: function () {
            courseDatatable.reload();
        },
        totalRows: function () {
            if (courseDatatable.getTotalRows() === 0) return 0;
            return courseDatatable.getTotalRows();
        }
    };
}();
//var ScheduleManagement = function () {
//    var scheduleDataTable;
//    var options = {
//        data: {
//            source: {
//                read: {
//                    method: "GET",
//                    url: null
//                }
//            }
//        },
//        sortable: false,
//        pagination: false,
//        columns: [
//            {
//                field: "selected",
//                title: " ",
//                width: 60,
//                textAlign: "center",
//                sortable: false, // disable sort for this column
//                filterable: false, // disable or enable filtering
//                template: function (row) {
//                    if (!row.active && row.vacancies <= 0) return " Llena ";
//                    if (!row.active && row.intersection) return " Cruce ";
//                    return '<input type="radio" name="id" value="' + row.id + '" ' + (row.active ? "checked" : "") + ">";
//                }
//            },
//            {
//                field: "section",
//                title: "Sección",
//                width: 60
//            },
//            {
//                field: "schedules",
//                title: "Horario",
//                width: 210
//            },
//            {
//                field: "teachers",
//                title: "Profesor(es)"
//            },
//            {
//                field: "vacancies",
//                title: "Vacantes",
//                width: 70
//            }
//        ]
//    }

//    return {
//        loadTable: function (id) {
//            options.data.source.read.url = ("/cursos-habiles/curso/secciones/" + id).proto().parseURL();
//            scheduleDataTable = $(".m-course-schedules").mDatatable(options);
//            scheduleDataTable.adjustCellsWidth();

//            scheduleDataTable.on("m-datatable--on-init", function () {
//                scheduleDataTable.adjustCellsWidth();
//            });
//        },
//        destroyTable: function () {
//            scheduleDataTable.destroy();
//        },
//        adjustTable: function () {
//            scheduleDataTable.adjustCellsWidth();
//        }

//    };

//}();




//$("#schedules_modal").on("hidden.bs.modal", function () {
//    ScheduleManagement.destroyTable();
//});

var InitApp = function () {
    var datatable = {
        schedules: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: null,
                data: function (data) {
                    data.search = "";
                },
                paging: false,
                orderable: [0, 1, 2, 3, 4],
                columns: [
                    {
                        data: null,
                        render: function (row) {
                            if (!row.active && row.vacancies <= 0) return " Llena ";
                            if (!row.active && row.intersection) return " Cruce ";
                            return '<input type="radio" name="id" value="' + row.id + '" ' + (row.active ? "checked" : "") + ">";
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
                ]
            }),
            load: function (id) {
                var url = `/cursos-habiles/curso/secciones/${id}`.proto().parseURL();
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
        }
    }

    var events = {
        init: function () {
            $(".course-term").on("click", function () {
                var id = $(this).data("id");
                $("#schedules_modal").modal("show");
                datatable.schedules.load(id);
            });

            $(".modal").on("shown.bs.modal",
                function () {
                    datatable.schedules.object.columns.adjust();
                });
        }
    }

    return {
        init: function () {
            events.init();
        }
    }
}();

jQuery(document).ready(function () {
    CalendarBasic.init();
    CourseTable.init();
    InitApp.init();

    tl.pg.init({
        pg_caption: "Guía virtual",
        ready_callback: function () {
            $(".tlypageguide_close").html("Cerrar");
        }
    });

    $("#section-form").validate({
        submitHandler: function (e) {

            if ($('input[type=radio]:checked').length == 0) {
                $("#create_msg_txt").html("Debe seleccionar una sección");
                $("#create_msg").removeClass("m--hide").show();
                return false;
            }

            $(".btn-submit").each(function (index, element) {
                $(this).addLoader();
            });

            $.ajax({
                type: "POST",
                url: `/cursos-habiles/alumno/seccion/asignar`.proto().parseURL(),
                data: $(e).serialize()
            }).done(function () {
                $("#schedules_modal").modal("hide");
                $("#create_msg").addClass("m--hide");

                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                CourseTable.reloadTable();
                CalendarBasic.reloadCalendar();
            }).fail(function () {
                if (e.responseText !== null) $("#create_msg_txt").html(e.responseText);
                else $("#create_msg_txt").html(_app.constants.ajax.message.error);

                $("#create_msg").removeClass("m--hide").show();
            }).always(function () {
                $(".btn-submit").each(function (index, element) {
                    $(this).removeLoader();
                });
            });
        }
    });
});