var schedule = function () {
    var calendar = {
        object: null,
        settings: {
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
            events: {
                className: "m-fc-event--primary",
                error: function () {
                    toastr.error("Ocurrió un problema con el servidor", "Error");
                },
                url: `/profesor/carga-no-lectiva/actividades/horario/esquema/get`.proto().parseURL()
            },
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
            eventAfterAllRender: function () {
                $(".fc-prev-button").prop("disabled", false);
                $(".fc-next-button").prop("disabled", false);
                mApp.unblock(".m-calendar__container");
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
        },
        load: function () {
            mApp.block(".m-calendar__container", { type: "loader", message: "Cargando horario..." });
            calendar.object = $(".m-calendar__container").fullCalendar(calendar.settings);
        },
        events: function () {
            calendar.object.on("click",
                ".fc-prev-button",
                function () {
                    $(this).prop("disabled", true);
                    mApp.block(".m-calendar__container", { type: "loader", message: "Cargando..." });
                });
            calendar.object.on("click",
                ".fc-next-button",
                function () {
                    $(this).prop("disabled", true);
                    mApp.block(".m-calendar__container", { type: "loader", message: "Cargando..." });
                });
        },
        init: function () {
            this.load();
            this.events();
        }
    };

    return {
        init: function () {
            calendar.init();
        }
    };
}();

$(function () {
    schedule.init();
})