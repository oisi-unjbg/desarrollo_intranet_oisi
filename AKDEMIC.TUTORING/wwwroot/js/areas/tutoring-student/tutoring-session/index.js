var Tutorial = function () {

    var fullCalendar;
    var problemsDatatable = null;
    var inDetail = false;
    var buildingDefault = null;
    var classroomDefault = null;


    var calendar = {

        load: function () {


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
        reload: function () {
            if (fullCalendar !== null) {
                $(fullCalendar).fullCalendar("destroy");
                fullCalendar = null;
            }
            this.load();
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


    var defaultSettings = {
        allDaySlot: false,
        aspectRatio: 2,
        businessHours: {
            dow: [1, 2, 3, 4, 5, 6],
            end: "24:00",
            start: "07:00"
        },
        columnFormat: "dddd",
        contentHeight: 700,
        defaultView: "agendaWeek",
        editable: true,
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
            url: "/tutorado/sesiones/get".proto().parseURL()
        },
        eventAfterAllRender: function () {
            $(".fc-prev-button").prop("disabled", false);
            $(".fc-next-button").prop("disabled", false);
            mApp.unblock(".m-calendar__container");
        },
        eventClick: function (calEvent, jsEvent, view) {
            mApp.blockPage();
            form.show.detail(calEvent.id, function () {
                inDetail = true;
                $("#tabContent a").first().addClass("active").addClass("show");
                $("#general").addClass("active").addClass("show");
                mApp.unblockPage();
                datatable.problems.init(calEvent.id);
                $("#edit_modal").modal("show");
                $("#edit_modal").one("hidden.bs.modal",
                    function () {
                        inDetail = false;
                        $("#tabContent a").removeClass("active").removeClass("show");
                        $(".tab-pane").removeClass("active").removeClass("show");
                        datatable.problems.destroy();
                    });
            });
        },
        eventResize: calendar.updateEvents,
        eventDrop: calendar.updateEvents,
        firstDay: 1,
        header: {
            center: "agendaWeek,agendaDay"
        },
        height: 600,
        locale: "es",
        maxTime: "24:00:00",
        minTime: "07:00:00",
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
        contentHeight: 700,
        defaultView: "agendaDay",
        editable: true,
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
            url: "/tutorado/sesiones/get".proto().parseURL()
        },
        eventAfterAllRender: function () {
            $(".fc-prev-button").prop("disabled", false);
            $(".fc-next-button").prop("disabled", false);
            mApp.unblock(".m-calendar__container");
        },
        eventClick: function (calEvent, jsEvent, view) {
            mApp.blockPage();
            form.show.detail(calEvent.id, function () {
                inDetail = true;
                $("#tabContent a").first().addClass("active").addClass("show");
                $("#general").addClass("active").addClass("show");
                mApp.unblockPage();
                datatable.problems.init(calEvent.id);
                $("#edit_modal").modal("show");
                $("#edit_modal").one("hidden.bs.modal",
                    function () {
                        inDetail = false;
                        $("#tabContent a").removeClass("active").removeClass("show");
                        $(".tab-pane").removeClass("active").removeClass("show");
                        datatable.problems.destroy();
                    });
            });
        },
        eventResize: calendar.updateEvents,
        eventDrop: calendar.updateEvents,
        firstDay: 1,
        height: 600,
        header: {
            center: "agendaWeek,agendaDay"
        },
        locale: "es",
        maxTime: "24:00:00",
        minTime: "07:00:00",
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
        contentHeight: 700,
        defaultView: "agendaDay",
        editable: true,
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
            url: "/tutorado/sesiones/get".proto().parseURL()
        },
        eventAfterAllRender: function () {
            $(".fc-prev-button").prop("disabled", false);
            $(".fc-next-button").prop("disabled", false);
            mApp.unblock(".m-calendar__container");
        },
        eventClick: function (calEvent, jsEvent, view) {
            mApp.blockPage();
            form.show.detail(calEvent.id, function () {
                inDetail = true;
                $("#tabContent a").first().addClass("active").addClass("show");
                $("#general").addClass("active").addClass("show");
                mApp.unblockPage();
                datatable.problems.init(calEvent.id);
                $("#edit_modal").modal("show");
                $("#edit_modal").one("hidden.bs.modal",
                    function () {
                        inDetail = false;
                        $("#tabContent a").removeClass("active").removeClass("show");
                        $(".tab-pane").removeClass("active").removeClass("show");
                        datatable.problems.destroy();
                    });
            });
        },
        eventResize: calendar.updateEvents,
        eventDrop: calendar.updateEvents,
        firstDay: 1,
        header: {
        },
        height: 600,
        locale: "es",
        maxTime: "24:00:00",
        minTime: "07:00:00",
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

    var subTableFilesInit = function (e) {
        $("<div/>").attr("id", `child_data_files_${e.data.id}`).appendTo(e.detailCell).mDatatable({
            data: {
                type: "remote",
                source: {
                    read: {
                        url: `/tutorado/sesiones/${$("#Edit_Id").val()}/problemas/${e.data.id}/archivos/get`.proto().parseURL(),
                        dataSrc: "",
                        method: "GET"
                    },
                },
                pageSize: 10,
                saveState: {
                    cookie: true,
                    webstorage: true
                }
            },

            // layout definition
            layout: {
                theme: "default",
                class: "",
                scroll: true,
                height: 300,
                footer: false,

            },

            sortable: true,
            pagination: true,
            toolbar: {
                // toolbar items
                items: {
                    // pagination
                    pagination: {
                        // page size select
                        pageSizeSelect: [10, 20, 30, 50, 100],
                    },
                    info: false
                },
            },
            // columns definition
            columns: [
                {
                    field: "name",
                    title: "Nombre",
                    width: 70,
                },
                //{
                //    field: "isUrl",
                //    title: "Tipo",
                //    template: function (row) {
                //        return row.isUrl ? "Enlace" : "Archivo";
                //    },
                //    width: 60,
                //},
                {
                    field: "",
                    title: "Enlace/Archivo",
                    width: 200,
                    template: function (row) {
                        var tmp = "";
                        if (row.isUrl) {
                            tmp += `<a href="${row.url}">${row.name}</a>`;
                        }
                        else {
                            tmp += `<button class="btn btn-link m-btn--link btn-download" data-id="${row.id}"><i class="la la-paperclip"></i> ${row.name}</button>`;
                        }
                        return tmp;
                    }
                }
            ]
        });
    };

    var optionFiles = {
        data: {
            type: "remote",
            source: {
                read: {
                    method: "GET",
                    url: ""
                }
            }
        },
        detail: {
            title: "Cargar Archivos",
            content: subTableFilesInit
        },
        pagination: false,
        columns: [
            {
                field: "code",
                title: "Código",
                width: 120
            },
            {
                field: "category",
                title: "Categoría",
                width: 120
            },
            {
                field: "description",
                title: "Descripción",
                width: 250
            }
        ]
    };

    var form = {
        show: {
            create: function () {
                $("#add_modal").modal("show");
                $("#add_modal").one("hidden.bs.modal",
                    function () {
                        form.reset.create();
                    });
            },
            detail: function (id, postFill) {
                $.ajax({
                    url: `/tutorado/sesiones/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#edit-form").get(0);
                    formElements["Edit_Id"].value = result.id;
                    $("#Edit_Date").val(result.date);
                    $("#Edit_Start").timepicker("setTime", result.start);
                    $("#Edit_End").timepicker("setTime", result.end);
                    $("#Edit_TutoringStudentIds").val(result.students).trigger("change");
                    $("#Edit_CampusId").val(result.campusId).trigger("change");
                    $("#Edit_Absent").val(result.absent ? "Asistió" : "Ausente");
                    $("#Edit_Grade").val(result.grade);
                    if (result.urlConference == null) {
                        $(".conference").hide();
                        $(".conference2").removeClass("m--hide").show();
                    }
                    else {
                        $(".conference").show();
                        $(".conference2").addClass("m--hide").hide();
                    }

                    $("#Edit_UrlConference").val(result.urlConference);
                    $("#Edit_PhoneTeacher").val(result.phoneTeacher);
                    buildingDefault = result.buildingId;
                    classroomDefault = result.classroomId;
                    $("#edit-form input").prop("disabled", true);
                    $("#edit-form select").prop("disabled", true);
                    $("#a-url-conference").attr('href', 'https://' + result.urlConference);
                    $("#btnEdit").hide();
                    $("#btnDelete").hide();
                    $("#btnSave").hide();
                    $("#btnCancelEdit").hide();
                    $("#separator").hide();
                    datatable.problems.init(id);
                    postFill();
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        },
        switch: {
            detailToEdit: function () {
                inDetail = false;
                $("#edit-form input").prop("disabled", false);
                $("#edit-form select").prop("disabled", false);
                $("#btnEdit").hide();
                $("#btnDelete").hide();
                $("#btnSave").show();
                $("#btnCancelEdit").show();
            },
            editToDetail: function () {
                inDetail = true;
                $("#btnCancelEdit").addLoader();
                $("#btnSave").prop("disabled", true);
                form.show.detail($("#Edit_Id").val(),
                    function () {
                        $("#btnCancelEdit").removeLoader();
                        $("#btnSave").prop("disabled", false);
                    });
            }
        }
    };

    var datatable = {
        problems: {
            init: function (sesionId) {
                optionFiles.data.source.read.url = `/tutorado/sesiones/${sesionId}/problemas/get`.proto().parseURL();
                problemsDatatable = $(".problems-datatable").mDatatable(optionFiles);
                this.initEvents();
            },
            initEvents: function () {
                problemsDatatable.on("click", ".btn-download", function () {
                    let id = $(this).data("id");
                    $.fileDownload(`${location.pathname}/archivos/${id}/descargar`.proto().parseURL())
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
                });
            },
            destroy: function () {
                if (problemsDatatable) {
                    problemsDatatable.destroy();
                    problemsDatatable = null;
                    $("#problems").html('<div class="problems-datatable"></div>');
                }
            }
        }
    };

    var events = {
        init: function () {
            $("#btnDownload").on("click",
                function () {
                    let id = $("#Edit_Id").val();
                    var btn = $(this);
                    btn.addLoader();
                    $.fileDownload(`/tutorado/sesiones/${id}/constancia`.proto().parseURL())
                        .always(function () {
                            btn.removeLoader();
                        })
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
                });
            $(".nav-link").on("shown.bs.tab", function (event) {
                //problemsDatatable.adjustCellsWidth();
            });
            $("#add_modal, #edit_modal").on("shown.bs.modal", function () {
                $(".select2-tutoring-students").select2({
                    placeholder: "Tutorados",
                    allowClear: true
                });
            });
        }
    }

    var select2 = {
        init: function () {
            this.campuses.initEvents();
            this.buildings.initEvents();
            this.campuses.init();
        },
        campuses: {
            init: function () {
                $(".select2-campus").prop("disabled", true);
                $.ajax({
                    url: "/api/sedes/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-campuses").prop("disabled", false);
                    $("#Add_CampusId").select2({
                        data: result.items,
                        placeholder: "Sede",
                        dropdownParent: $("#add_modal .modal-body")
                    });
                    $("#Edit_CampusId").select2({
                        data: result.items,
                        placeholder: "Sede",
                        dropdownParent: $("#edit_modal .modal-body")
                    });
                    $(".select2-campuses").trigger("change");
                });
            },
            initEvents: function () {
                $(".select2-campuses").on("change", function () {
                    let id = $(this).attr("id");
                    select2.buildings.init(id.replace("Campus", "Building"), this.value);
                });
            }
        },
        buildings: {
            init: function (id, value, defaultValue) {
                if (id) {
                    $(`#${id}`).prop("disabled", true);
                    $(`#${id}`).empty();
                }
                else {
                    $(".select2-buildings").prop("disabled", true);
                    $(".select2-buildings").empty();
                }
                if (!value) {
                    $(".select2-buildings").prop("disabled", false);
                    return;
                }
                $.ajax({
                    url: `/api/pabellones/get?campusId=${value}`.proto().parseURL()
                }).done(function (result) {
                    if (!inDetail) {
                        if (id) {
                            $(`#${id}`).prop("disabled", false);
                        }
                        else {
                            $(".select2-buildings").prop("disabled", false);
                        }
                    }
                    if (id) {
                        $(`#${id}`).select2({
                            data: result.items,
                            placeholder: "Pabellón",
                            dropdownParent: $(`#${id}`).closest(".modal-body")
                        });
                        if (result.items.length > 0 && defaultValue)
                            $(`#${id}`).val(defaultValue);
                        if (result.items.length > 0 && buildingDefault)
                            $(`#${id}`).val(buildingDefault);
                        $(`#${id}`).trigger("change");
                    }
                    else {
                        $("#Add_BuildingId").select2({
                            data: result.items,
                            placeholder: "Sede",
                            dropdownParent: $("#add_modal .modal-body")
                        });
                        $("#Edit_BuildingId").select2({
                            data: result.items,
                            placeholder: "Sede",
                            dropdownParent: $("#edit_modal .modal-body")
                        });
                        if (result.items.length > 0 && defaultValue)
                            $(".select2-buildings").val(defaultValue);
                        if (result.items.length > 0 && buildingDefault)
                            $(".select2-buildings").val(buildingDefault);
                        $(".select2-buildings").trigger("change");
                    }
                });
            },
            initEvents: function () {
                $(".select2-buildings").on("change", function () {
                    let id = $(this).attr("id");
                    select2.classrooms.init(id.replace("Building", "Classroom"), this.value);
                });
            }
        },
        classrooms: {
            init: function (id, value, defaultValue) {
                if (id) {
                    $(`#${id}`).prop("disabled", true);
                    $(`#${id}`).empty();
                }
                else {
                    $(".select2-classrooms").prop("disabled", true);
                    $(".select2-classrooms").empty();
                }
                if (!value) {
                    $(".select2-classrooms").prop("disabled", false);
                    return;
                }
                $.ajax({
                    url: `/api/aulas/get?buildingId=${value}`.proto().parseURL()
                }).done(function (result) {
                    if (!inDetail) {
                        if (id) {
                            $(`#${id}`).prop("disabled", false);
                        }
                        else {
                            $(".select2-classrooms").prop("disabled", false);
                        }
                    }
                    if (id) {
                        $(`#${id}`).select2({
                            data: result.items,
                            placeholder: "Aula",
                            dropdownParent: $(`#${id}`).closest(".modal-body")
                        });
                        if (result.items.length > 0 && defaultValue)
                            $(`#${id}`).val(defaultValue);
                        if (result.items.length > 0 && classroomDefault)
                            $(`#${id}`).val(classroomDefault);
                        $(`#${id}`).trigger("change");
                    }
                    else {
                        $("#Add_ClassroomId").select2({
                            data: result.items,
                            placeholder: "Aula",
                            dropdownParent: $("#add_modal .modal-body")
                        });
                        $("#Edit_ClassroomId").select2({
                            data: result.items,
                            placeholder: "Aula",
                            dropdownParent: $("#edit_modal .modal-body")
                        });
                        if (result.items.length > 0 && defaultValue)
                            $(".select2-classrooms").val(defaultValue);
                        if (result.items.length > 0 && classroomDefault)
                            $(".select2-classrooms").val(classroomDefault);
                        $(".select2-classrooms").trigger("change");
                    }
                });
            }
        }
    }

    var datepicker = {
        init: function () {
            var date = new Date();
            date.setDate(date.getDate());
            $(".date-picker").datepicker({
                startDate: date
            });
        }
    }

    var timepicker = {
        init: function () {
            $(".timepicker").timepicker().on("changeTime.timepicker", function (e) {
                var h = e.time.hours;
                var m = e.time.minutes;
                var mer = e.time.meridian;
                m += h * 60;
                if (mer === "AM") {
                    if (m === 360 || m === 405)
                        $(this).timepicker("setTime", "12:00 AM");
                    else if (m === 735 || m === 60)
                        $(this).timepicker("setTime", "7:00 AM");
                    else if (m > 180 && m < 420)
                        $(this).timepicker("setTime", "7:00 AM");
                    else if (m > 720 || m <= 180)
                        $(this).timepicker("setTime", "12:00 AM");
                }
            });
        }
    }

    return {
        init: function () {
            events.init();
            calendar.load();
            select2.init();
            datepicker.init();
            timepicker.init();
        }
    }
}();

$(function () {
    Tutorial.init();
});