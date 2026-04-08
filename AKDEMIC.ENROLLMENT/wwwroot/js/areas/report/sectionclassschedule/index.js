var index = function () {

    var currentUrl = null;

    var fullCalendar = {
        object: null,
        init: function () {
            currentUrl = `/reporte/horario-secciones/get-horario/${$("#section_select").val()}`;
            var defaultSetting1 = {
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

                    var fc_title = element.find(".fc-title").clone().children().remove().end().text();

                    element.css("border-color", "#" + fc_title.proto().toRGB()).css("border-width", "2px");
                },
                events: {
                    className: "m-fc-event--primary",
                    error: function () {
                        toastr.error("Ocurrió un problema con el servidor", "Error");
                    },
                    url: currentUrl
                },
                firstDay: 1,
                header: {
                },
                height: 600,
                locale: "es",
                maxTime: "24:00:00",
                minTime: "06:00:00",
                nowIndicator: true,
                viewSubSlotLabel: true,
                slotLabelFormat: "h:mmA",
                monthNames: monthNames,
                dayNames: dayNames,
                monthNamesShort: monthNamesShort,
                dayNamesShort: dayNamesShort,
                slotDuration: "00:30:00",
                timeFormat: "h(:mm)A"
            }
            var defaultSetting2 = {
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

                    var fc_title = element.find(".fc-title").clone().children().remove().end().text();

                    element.css("border-color", "#" + fc_title.proto().toRGB()).css("border-width", "2px");
                },
                events: {
                    className: "m-fc-event--primary",
                    error: function () {
                        toastr.error("Ocurrió un problema con el servidor", "Error");
                    },
                    url: currentUrl
                },
                firstDay: 1,
                header: {
                    center: "agendaWeek,agendaDay"
                },
                height: 600,
                locale: "es",
                maxTime: "24:00:00",
                minTime: "06:00:00",
                nowIndicator: true,
                viewSubSlotLabel: true,
                slotLabelFormat: "h:mmA",
                monthNames: monthNames,
                dayNames: dayNames,
                monthNamesShort: monthNamesShort,
                dayNamesShort: dayNamesShort,
                slotDuration: "00:30:00",
                timeFormat: "h(:mm)A"
            }
            var defaultSetting3 = {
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

                    var fc_title = element.find(".fc-title").clone().children().remove().end().text();

                    element.css("border-color", "#" + fc_title.proto().toRGB()).css("border-width", "2px");
                },
                events: {
                    className: "m-fc-event--primary",
                    error: function () {
                        toastr.error("Ocurrió un problema con el servidor", "Error");
                    },
                    url: currentUrl
                },
                firstDay: 1,
                header: {
                },
                height: 600,
                locale: "es",
                maxTime: "24:00:00",
                minTime: "06:00:00",
                nowIndicator: true,
                viewSubSlotLabel: true,
                slotLabelFormat: "h:mmA",
                monthNames: monthNames,
                dayNames: dayNames,
                monthNamesShort: monthNamesShort,
                dayNamesShort: dayNamesShort,
                slotDuration: "00:30:00",
                timeFormat: "h(:mm)A"
            }

            if (fullCalendar.object != null) {
                fullCalendar.object.fullCalendar("destroy");
            }

            if ($(window).width() < 700) {
                fullCalendar.object = $(".m-calendar__container").fullCalendar(defaultSetting3);
            }
            if ($(window).width() > 700 && $(window).width() < 960) {
                fullCalendar.object = $(".m-calendar__container").fullCalendar(defaultSetting2);
            }
            if ($(window).width() > 960) {
                fullCalendar.object = $(".m-calendar__container").fullCalendar(defaultSetting1);
            }
        }
    }

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: `/periodos/get`,
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            placeholder: "Seleccionar periodo académico",
                            data: e.items
                        });

                        if (e.selected != null) {
                            $("#term_select").val(e.selected).trigger("change");
                        }
                    })
            }
        },
        career: {
            init: function () {
                $.ajax({
                    url: `/carreras/v2/get`,
                })
                    .done(function (e) {
                        $("#career_select").select2({
                            placeholder: "Seleccionar escuela profesional",
                            data: e
                        }).val(null).trigger("change");

                        $("#career_select").on("change", function () {
                            select.curriculum.load($(this).val());
                        })
                    })
            }
        },
        curriculum: {
            load: function (careerId) {
                if (careerId == null) {
                    $("#curriculum_select").empty();
                    $("#curriculum_select").select2({
                        placeholder: "Seleccionar plan de estudio",
                        disabled: true
                    })

                } else {
                    $("#curriculum_select").empty();

                    $.ajax({
                        url: `/carreras/${careerId}/planes-estudio/get`
                    })
                        .done(function (e) {
                            $("#curriculum_select").select2({
                                placeholder: "Seleccionar plan de estudio",
                                data: e.items,
                                disabled: false
                            }).val(null).trigger("change");
                        })
                }
            },
            events: {
                onChange: function () {
                    $("#curriculum_select").on("change", function () {
                        select.cycle.load($(this).val());
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        cycle: {
            load: function (curriculumId) {
                if (curriculumId == null) {
                    $("#academic_year_select").empty();
                    $("#academic_year_select").select2({
                        placeholder: "Seleccionar un ciclo de estudio",
                        disabled: true
                    })

                } else {
                    $("#academic_year_select").empty();

                    $.ajax({
                        url: `/planes-estudio/${curriculumId}/niveles/get`
                    })
                        .done(function (e) {
                            $("#academic_year_select").select2({
                                placeholder: "Seleccionar un ciclo de estudio",
                                data: e.items,
                                disabled: false
                            }).val(null).trigger("change");
                        })
                }
            },
            events: {
                onChange: function () {
                    $("#academic_year_select").on("change", function () {
                        select.course.load();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        course: {
            load: function () {
                var termId = $("#term_select").val();
                var careerId = $("#career_select").val();
                var curriculumId = $("#curriculum_select").val();
                var academicYear = $("#academic_year_select").val();

                $("#course_select").empty();

                $.ajax({
                    url: `/get-cursos-con-secciones?termId=${termId}&careerId=${careerId}&curriculumId=${curriculumId}&academicYear=${academicYear}`
                })
                    .done(function (e) {
                        $("#course_select").select2({
                            placeholder: "Seleccionar un curso",
                            data: e,
                            disabled: false
                        }).val(null).trigger("change");
                    })
            },
            events: {
                onChange: function () {
                    $("#course_select").on("change", function () {
                        select.section.load();
                    })
                },
                init: function () {
                    this.onChange();
                    $("#course_select").select2({
                        disabled: true,
                        placeholder: "Seleccionar un curso",
                    })
                }
            },
            init: function () {
                this.events.init();
            }
        },
        section: {
            load: function () {
                var termId = $("#term_select").val();
                var courseId = $("#course_select").val();

                $("#section_select").empty();

                $.ajax({
                    url: `/get-secciones-habilitadas?termId=${termId}&courseId=${courseId}`
                })
                    .done(function (e) {
                        $("#section_select").select2({
                            placeholder: "Seleccionar sección",
                            data: e,
                            disabled: false
                        }).val(null).trigger("change");
                    })
            },
            events: {
                onChange: function () {
                    $("#section_select").on("change", function () {
                        var value = $(this).val();

                        if (value == null || value == "" || value == undefined) {
                            $("#btn_export_pdf").attr("disabled", true);
                        } else {
                            $("#btn_export_pdf").attr("disabled", false);
                        }
                    })
                },
                init: function () {
                    $("#section_select").select2({
                        disabled: true,
                        placeholder: "Seleccionar sección",
                    });
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            select.career.init();
            select.cycle.init();
            select.curriculum.init();
            select.term.init();
            select.course.init();
            select.section.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#btn_search").on("click", function () {
                var value = $("#section_select").val();
                console.log(value);
                if (value == null || value == "" || value == undefined) {
                    toastr.error("Debe seleccionar una sección", "Error");
                } else {
                    fullCalendar.init();
                }
            })
        },
        onExportPdf: function () {
            $("#btn_export_pdf").on("click", function () {
                var sectionId = $("#section_select").val();
                var url = `/reporte/horario-secciones/reporte-pdf?sectionId=${sectionId}`;
                window.open(url, "_blank");
            })
        },
        init: function () {
            events.onSearch();
            events.onExportPdf();
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})

