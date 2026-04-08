var TeacherSchedule = function () {
    var fullCalendar;
    var selectteacher;

    var filteredValues = {
        getFacultyId: function () {
            return $("#faculties").val();
        },
        //getSchoolId: function () {
        //    return $("#schools").val();
        //},
        getAcademicDepartmentId: function () {
            return $("#academic_department").val();
        }
    }

    //var init = function () {
    //    $.ajax({
    //        url: ("/admin/docentes/select/get").proto().parseURL()
    //    }).done(function (result) {
    //        $(".select2-teachers").select2({
    //            placeholder: "Profesor",
    //            data: result.items,
    //            minimumInputLength:0
    //        }).val(null).trigger("change");
    //    });
    //}

    var refreshTeacherSelect = function () {
        if (filteredValues.getAcademicDepartmentId() != null) {
            if ($(".select2-teachers").select2() != undefined) {
                $(".select2-teachers").empty();
                $(".select2-teachers").select2("destroy");
            }

            var url = "";
            url = (`/profesores/por-escuela-2/get?academicDepartmentId=${filteredValues.getAcademicDepartmentId()}`).proto().parseURL()
            $.ajax({
                url: url
            }).done(function (result) {
                $(".select2-teachers").select2({
                    placeholder: "Profesor",
                    data: result.items,
                    minimumInputLength: 0
                }).val(null).trigger("change");
            });

        } else {

            $(".select2-teachers").select2({
                placeholder: "Profesor",
            }).val(null).trigger("change");
        }
    }

    var calendar = {
        load: function (id) {
            var defaultSettings = {
                allDaySlot: false,
                aspectRatio: 2,
                businessHours: {
                    dow: [1, 2, 3, 4, 5, 6],
                    end: "24:00",
                    start: "07:00"
                },
                columnFormat: "dddd",
                contentHeight: 600,
                defaultView: "agendaWeek",
                editable: false,
                eventRender: function (event, element) {
                    if (element.hasClass("fc-day-grid-event")) {
                        element.data("content", event.description);
                        element.data("placement", "top");
                        mApp.initPopover(element);
                    } else if (element.hasClass("fc-time-grid-event")) {
                        element.find(".fc-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                    } else if (element.find(".fc-list-item-title").length !== 0) {
                        element.find(".fc-list-item-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                    }

                    var fcTitle = element.find(".fc-title").clone().children().remove().end().text();

                    element.css("border-color", "#" + fcTitle.proto().toRGB()).css("border-width", "2px");
                },
                events: {
                    className: "m-fc-event--primary",
                    error: function (result) {
                        if (result.responseText != undefined && result.responseText != null && result.responseText != "") {
                            toastr.error(result.responseText, "Error");
                        } else {
                            toastr.error("Ocurrió un problema con el servidor", "Error");
                        }
                    },
                    url: `/admin/horarios/${id}/get`.proto().parseURL()
                },
                eventAfterAllRender: function () {
                    $(".fc-prev-button").prop("disabled", false);
                    $(".fc-next-button").prop("disabled", false);
                    mApp.unblock(".m-calendar__container");
                },
                eventClick: function (calEvent, jsEvent, view) {
                    form.detail.load(calEvent.id);
                },
                firstDay: 1,
                header: {
                    left: "prev,next today",
                    center: "title"
                },
                height: 600,
                locale: "es",
                maxTime: "24:00:00",
                minTime: "06:00:00",
                monthNames: monthNames,
                dayNames: dayNames,
                monthNamesShort: monthNamesShort,
                dayNamesShort: dayNamesShort,
                buttonText: {
                    today: "hoy",
                    month: "mes",
                    week: "semana",
                    day: "día"
                },
                slotDuration: "00:30:00",
                timeFormat: "h(:mm)A"
            };
            var defaultSettings2 = {
                allDaySlot: false,
                aspectRatio: 2,
                businessHours: {
                    dow: [1, 2, 3, 4, 5, 6],
                    end: "24:00",
                    start: "07:00"
                },
                columnFormat: "dddd",
                contentHeight: 600,
                defaultView: "agendaDay",
                editable: false,
                eventRender: function (event, element) {
                    if (element.hasClass("fc-day-grid-event")) {
                        element.data("content", event.description);
                        element.data("placement", "top");
                        mApp.initPopover(element);
                    } else if (element.hasClass("fc-time-grid-event")) {
                        element.find(".fc-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                    } else if (element.find(".fc-list-item-title").length !== 0) {
                        element.find(".fc-list-item-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                    }

                    var fcTitle = element.find(".fc-title").clone().children().remove().end().text();

                    element.css("border-color", "#" + fcTitle.proto().toRGB()).css("border-width", "2px");
                },
                events: {
                    className: "m-fc-event--primary",
                    error: function (result) {
                        if (result.responseText != undefined && result.responseText != null && result.responseText != "") {
                            toastr.error(result.responseText, "Error");
                        } else {
                            toastr.error("Ocurrió un problema con el servidor", "Error");
                        }
                    },
                    url: `/admin/horarios/${id}/get`.proto().parseURL()
                },
                eventAfterAllRender: function () {
                    $(".fc-prev-button").prop("disabled", false);
                    $(".fc-next-button").prop("disabled", false);
                    mApp.unblock(".m-calendar__container");
                },
                eventClick: function (calEvent, jsEvent, view) {
                    form.detail.load(calEvent.id);
                },
                firstDay: 1,
                header: {
                    center: "agendaWeek,agendaDay"
                },
                height: 600,
                locale: "es",
                maxTime: "24:00:00",
                minTime: "06:00:00",
                monthNames: monthNames,
                dayNames: dayNames,
                monthNamesShort: monthNamesShort,
                dayNamesShort: dayNamesShort,
                buttonText: {
                    today: "hoy",
                    month: "mes",
                    week: "semana",
                    day: "día"
                },
                slotDuration: "00:30:00",
                timeFormat: "h(:mm)A"
            };
            var defaultSettings3 = {
                allDaySlot: false,
                aspectRatio: 2,
                businessHours: {
                    dow: [1, 2, 3, 4, 5, 6],
                    end: "24:00",
                    start: "07:00"
                },
                columnFormat: "dddd",
                contentHeight: 600,
                defaultView: "agendaDay",
                editable: false,
                eventRender: function (event, element) {
                    if (element.hasClass("fc-day-grid-event")) {
                        element.data("content", event.description);
                        element.data("placement", "top");
                        mApp.initPopover(element);
                    } else if (element.hasClass("fc-time-grid-event")) {
                        element.find(".fc-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                    } else if (element.find(".fc-list-item-title").length !== 0) {
                        element.find(".fc-list-item-title").append("<div class=\"fc-description\">" + event.description + "</div>");
                    }

                    var fcTitle = element.find(".fc-title").clone().children().remove().end().text();

                    element.css("border-color", "#" + fcTitle.proto().toRGB()).css("border-width", "2px");
                },
                events: {
                    className: "m-fc-event--primary",
                    error: function (result) {
                        if (result.responseText != undefined && result.responseText != null && result.responseText != "") {
                            toastr.error(result.responseText, "Error");
                        } else {
                            toastr.error("Ocurrió un problema con el servidor", "Error");
                        }
                    },
                    url: `/admin/horarios/${id}/get`.proto().parseURL()
                },
                eventAfterAllRender: function () {
                    $(".fc-prev-button").prop("disabled", false);
                    $(".fc-next-button").prop("disabled", false);
                    mApp.unblock(".m-calendar__container");
                },
                eventClick: function (calEvent, jsEvent, view) {
                    form.detail.load(calEvent.id);
                },
                firstDay: 1,
                header: {
                },
                height: 600,
                locale: "es",
                maxTime: "24:00:00",
                minTime: "06:00:00",
                monthNames: monthNames,
                dayNames: dayNames,
                monthNamesShort: monthNamesShort,
                dayNamesShort: dayNamesShort,
                buttonText: {
                    today: "hoy",
                    month: "mes",
                    week: "semana",
                    day: "día"
                },
                slotDuration: "00:30:00",
                timeFormat: "h(:mm)A"
            };

            if (fullCalendar !== null) {
                $(fullCalendar).fullCalendar("destroy");
                fullCalendar = null;
            }
            mApp.block(".m-calendar__container", { type: "loader", message: "Cargando..." });
            if ($(window).width() < 700) {
                fullCalendar = $(".m-calendar__container").fullCalendar(defaultSettings3);
            }
            if ($(window).width() > 700 && $(window).width() < 960) {
                fullCalendar = $(".m-calendar__container").fullCalendar(defaultSettings2);
            }
            if ($(window).width() > 960) {
                fullCalendar = $(".m-calendar__container").fullCalendar(defaultSettings);
            }
            this.events();
        },
        events: function () {
            fullCalendar.on("click",
                ".fc-prev-button",
                function () {
                    $(this).prop("disabled", true);
                    mApp.block(".m-calendar__container", { type: "loader", message: "Cargando..." });
                });
            fullCalendar.on("click",
                ".fc-next-button",
                function () {
                    $(this).prop("disabled", true);
                    mApp.block(".m-calendar__container", { type: "loader", message: "Cargando..." });
                });
        }
    }

    var form = {
        detail: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/horarios/${$(".select2-teachers").val()}/${id}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        $("#DetailCourse").val(result.course);
                        $("#DetailSection").val(result.section);
                        $("#DetailDate").val(result.date);
                        $("#DetailStart").val(result.start);
                        $("#DetailEnd").val(result.end);
                        $("#DetailClassroom").val(result.classroom);
                        $("#DetailType").val(result.type);

                        $("#modal-detail").modal("show");
                    })
                    .fail(function (result) {
                        if (result.responseText != undefined && result.responseText != null && result.responseText != "") {
                            toastr.error(result.responseText, "Error");
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
            }
        }
    };

    var select2 = {
        init: function () {
            this.faculties.init();
            //this.schools.init();
            this.academicDepartment.init();
        },
        faculties: {
            init: function () {
                select2.faculties.load();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                }).done(function (result) {
                    select2.faculties.clean();
                    $(".select2-faculties").select2({
                        data: result.items,
                        allowClear: true
                    }).trigger("change");
                });
            },
            clean: function () {
                //$("#schools").val(_app.constants.guid.empty);
                $('#careers').val(_app.constants.guid.empty).trigger("change");
                $('#courses').val(_app.constants.guid.empty);
                //$('#schools').html("<option value='0' disabled selected>Seleccione escuela</option>");
                $('#careers').html("<option value='0' disabled selected>Seleccione carrera</option>");
                $('#courses').html("<option value='0' disabled selected>Seleccione curso</option>");
                $('#careers').prop("disabled", true);
                $("#courses").prop("disabled", true);
            }
        },
        academicDepartment: {
            init: function () {
                $("#academic_department").prop("disabled", true);
            },
            load: function () {
                $("#academic_department").prop("disabled", false);
                $.ajax({
                    url: `/get-departamentos-academicos/v2?facultyId=${filteredValues.getFacultyId()}`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $('#academic_department').html("<option value='0' disabled selected>Seleccione Departamento Académico</option>");
                    $("#academic_department").select2({
                        data: result
                    });
                });
            },
            clean: function () {
                $('.select2-teachers').val(_app.constants.guid.empty);
                $(".select2-teachers").prop("disabled", true);
                $('#courses').val(_app.constants.guid.empty);
                $("#courses").prop("disabled", true);
            }
        },

    };
    var events = {
        init: function () {
            $("#faculties").on("change", function () {
                select2.faculties.clean();
                //select2.schools.load();
                select2.academicDepartment.load();
            });
            $("#academic_department").on("change", function () {
                //select2.academicDepartment.clean();
                refreshTeacherSelect();
            });

            $("#btnQuery").on("click", function (e) {
                calendar.load($(".select2-teachers").val());
            });
            if ($(".select2-teachers").val())
                calendar.load($(".select2-teachers").val());
        }
    }

    return {
        init: function () {
            select2.init();
            events.init();
            refreshTeacherSelect();
            //init();
        }
    }
}();

$(function () {
    TeacherSchedule.init();
});