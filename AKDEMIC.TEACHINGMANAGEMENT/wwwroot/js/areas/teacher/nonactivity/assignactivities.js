var TeacherSchedule = function () {
    var fullCalendar;

    var formRequestValidation = $("#class-form").validate();

    $.ajax({
        url: ("/docente/actividades-no-lectivas/select/get").proto().parseURL()
    }).done(function (data) {
        $("#sNLActivity").select2({
            data: data.items,
            minimumResultsForSearch: -1
        });
        //$("#sNLActivity").val($("#procedureId1").val()).trigger("change");
    });

    $("#Date").datepicker("setStartDate", new Date())

    $("#End, #Start").timepicker();


    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {
                    modal.add();
                });
        }
    };

    var init = function () {
        calendar.load();
    }

    var calendar = {
        load: function () {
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
                    error: function () {
                        toastr.error("Ocurrió un problema con el servidor", "Error");
                    },
                    url: `/docente/actividades-no-lectivas/assign/get`.proto().parseURL()
                },
                eventAfterAllRender: function () {
                    $(".fc-prev-button").prop("disabled", false);
                    $(".fc-next-button").prop("disabled", false);
                    mApp.unblock(".m-calendar__container");
                },
                eventClick: function (calEvent, jsEvent, view) {
                    modal.edit(calEvent.id);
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

            if (fullCalendar !== null) {
                $(fullCalendar).fullCalendar("destroy");
                fullCalendar = null;
            }
            mApp.block(".m-calendar__container", { type: "loader", message: "Cargando..." });
            fullCalendar = $(".m-calendar__container").fullCalendar(defaultSettings);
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

    var modal = {
        add: function () {
            $("#modal-add-edit").modal("toggle");

            $("#class-form").find("input").prop("disabled", false);
            $("#class-form").find("select").prop("disabled", false);

            $("#modal-add-edit").one("hidden.bs.modal",
                function (e) {
                    modal.reset();
                });
        },
        edit: function (id) {
            $("#modal-add-edit").modal("toggle");

            $("#modal-add-edit").one("shown.bs.modal",
                function (e) {

                    $("#class-form").find("input").prop("disabled", true);
                    $("#class-form").find("select").prop("disabled", true);

                    mApp.block("#modal-add-edit .modal-content", { type: "loader", message: "Cargando..." });

                    $.ajax({
                        url: (`/docente/actividades-no-lectivas/${id}/get`).proto().parseURL()
                    }).done(function (result) {

                        var formElements = $("#class-form").get(0).elements;

                        var newActivityOption = new Option(result.nonActivityId, result.nonActivityName, true, true);
                        $('#sNLActivity').append(newActivityOption).trigger('change');

                        formElements["Id"].value = id;

                        mApp.unblock("#modal-add-edit .modal-content");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
                });
            $("#modal-add-edit").one("hidden.bs.modal",
                function (e) {
                    modal.reset();
                });
        },
        detail: function (id) {
            $("#modal-detail").modal("toggle");

            $("#modal-detail").one("shown.bs.modal",
                function (e) {

                    $("#detail-form").find("input").prop("disabled", true);

                    mApp.block("#modal-detail .modal-content", { type: "loader", message: "Cargando..." });

                    $.ajax({
                        url: (`/docente/actividades-no-lectivas/get/${id}`).proto().parseURL()
                    }).done(function (result) {

                        var formElements = $("#detail-form").get(0).elements;

                        $("#DetailDate").val(result.Date)
                        $("#DetailActivity").val(result.nonActivityName)
                        $("#DetailStart").val(result.Start)
                        $("#DetailEnd").val(result.End)

                        mApp.unblock("#modal-detail .modal-content");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
                });

        },
        reset: function () {
            $("#equipment_form_msg").addClass("m--hide").hide();
            $("#sNLActivity").val("").trigger('change');

            formRequestValidation.resetForm();
        },
        begin: function () {
            $("#modal-add-edit input").attr("disabled", true);
            $("#modal-add-edit select").attr("disabled", true);
            $("#btnSave").addLoader();
        },
        complete: function () {
            $("#modal-add-edit input").attr("disabled", false);
            $("#modal-add-edit select").attr("disabled", false);
            $("#btnSave").removeLoader();
        },
        success: function (e) {
            $('#modal-add-edit').modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            calendar.load();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#equipment_form_msg_txt").html(e.responseText);
            else $("#equipment_form_msg_txt").html(_app.constants.ajax.message.error);
            $("#equipment_form_msg").removeClass("m--hide").show();
        }
    }

    return {
        init: function () {
            init();
            events.init();
        }
    }
}();

$(function () {
    TeacherSchedule.init();
});