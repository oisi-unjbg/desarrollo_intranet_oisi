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
            url: ("/matricula/admision/alumnos/editar/" + $("#studentId").val()+ "/horario").proto().parseURL(),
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
                    url: ("/matricula/admision/alumnos/editar/" + $("#studentId").val() + "/cursos").proto().parseURL()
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
                width: 70,
                template: function (row) {
                    return `${row.vacancies != -1 ? row.vacancies : "---"}`;
                }
            },
            {
                field: "credits",
                title: "Créditos",
                width: 70
            },
            {
                field: "options",
                title: "Opciones",
                width: 70,
                textAlign: "left",
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    if (row.id == "---") {
                        return '<button class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only course-term" data-id="' + row.courseId + '"><i class="la la-pencil"></i></button>';
                    }

                    return '<button class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only course-term" data-id="' + row.courseId + '"><i class="la la-pencil"></i></button> <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + row.id + '"><i class="la la-trash"></i></button>';
                }
            }
        ]
    }

    var deleteConfirmation = function (id) {
        swal({
            title: "¿Está seguro?",
            text: "Se removerá al estudiante de la sección seleccionada",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Si, eliminarlo",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    url: "/matricula/admision/alumnos/editar/curso/secciones/eliminar",
                    type: "POST",
                    data: {
                        id: id
                    },
                    success: function () {
                        courseDatatable.reload();
                        CalendarBasic.reloadCalendar();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        toastr.error("El estudiante tiene información relacionada en la sección", _app.constants.toastr.title.error);
                    }
                });
            }
        });
    }

    var tableInitializer = function () {
        courseDatatable = $(".m-datatable").mDatatable(options);

        $(".m-datatable")
            .on("click", ".course-term", function () {
                var id = $(this).data("id");

                $("#schedules_modal").modal("show");

                console.log("Cargo horarios");
                ScheduleManagement.loadTable(id);
            });

        $(".m-datatable")
            .on("click", ".delete", function () {
                var id = $(this).data("id");
                deleteConfirmation(id);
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
var ScheduleManagement = function () {

    var datatable = {
        schedule: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: null
                        }
                    }
                },
                sortable: false,
                pagination: false,
                columns: [
                    {
                        field: "selected",
                        title: " ",
                        width: 60,
                        textAlign: "center",
                        template: function (row) {
                            if (!row.active && row.vacancies <= 0) return " Llena ";
                            if (!row.active && row.intersection) return " Cruce ";
                            return '<input type="radio" name="id" value="' + row.id + '" ' + (row.active ? "checked" : "") + ">";
                        }
                    },
                    {
                        field: "section",
                        title: "Sección",
                        width: 60
                    },
                    {
                        field: "schedules",
                        title: "Horario",
                        width: 210
                    },
                    {
                        field: "teachers",
                        title: "Profesor(es)"
                    },
                    {
                        field: "vacancies",
                        title: "Vacantes",
                        width: 70
                    }
                ]
            },
            load: function(id) {
                datatable.schedule.options.data.source.read.url = `/matricula/admision/alumnos/editar/${$("#studentId").val()}/curso/${id}/secciones`.proto().parseURL();

                if (datatable.schedule.object !== undefined && datatable.schedule.object !== null) datatable.schedule.object.destroy();

                datatable.schedule.object = $(".m-course-schedules").mDatatable(datatable.schedule.options);
                datatable.schedule.object.adjustCellsWidth();

                $(".m-course-schedules").on("m-datatable--on-init", function () {
                    datatable.schedule.object.adjustCellsWidth();
                });
            },
            adjust: function() {
                datatable.schedule.object.adjustCellsWidth();
            }
        }
    }

    return {
        loadTable: function (id) {
            datatable.schedule.load(id);
        },
        adjustTable: function () {
            datatable.schedule.adjust();
        }

    };

}();

jQuery(document).ready(function () {
    CalendarBasic.init();
    CourseTable.init();
});

$("#schedules_modal").on("hidden.bs.modal", function () {
    //ScheduleManagement.destroyTable();
});

var beginAjaxCall = function () {
    $(".btn-submit").each(function (index, element) {
        $(this).addLoader();
    });
};
var endAjaxCall = function () {
    $(".btn-submit").each(function (index, element) {
        $(this).removeLoader();
    });
};

function createSuccess(e) {
    $("#schedules_modal").modal("hide");
    $("#create_msg").addClass("m--hide");

    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

    CourseTable.reloadTable();
    CalendarBasic.reloadCalendar();
}
function createFailure(e) {
    if (e.responseText !== null) $("#create_msg_txt").html(e.responseText);
    else $("#create_msg_txt").html(_app.constants.ajax.message.error);

    $("#create_msg").removeClass("m--hide").show();
}