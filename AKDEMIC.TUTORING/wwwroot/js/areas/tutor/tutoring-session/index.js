var Tutorial = function () {
    var fullCalendar;
    var createValidateForm;
    var editValidateForm;
    var studentsDatatable;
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
        },
        updateEvents: function (event, delta, revertFunc) {
            if (event.start.date() !== event.end.date()) {
                if (event.end.hours() !== 0 && event.end.minutes() !== 0) {
                    toastr.error("Rango de horas inválido", _app.constants.toastr.title.error);
                    revertFunc();
                    return;
                }
            }
            var startHour = event.start.hours();
            var startMin = event.start.minutes();
            var endHour = event.end.hours();
            var endMin = event.end.minutes();
            startMin += startHour * 60;
            endMin += endHour * 60;
            if (startMin > 0 && startMin < 420 || endMin > 0 && endMin < 420) {
                toastr.error("Rango de horas inválido", _app.constants.toastr.title.error);
                revertFunc();
                return;
            }
            mApp.block(".m-calendar__container", { type: "loader", message: "Cargando..." });
            $.ajax({
                url: "/tutor/sesiones/editar-tiempo/post".proto().parseURL(),
                type: "POST",
                data: {
                    date: event.start.format(_app.constants.formats.datepickerJsMoment),
                    start: event.start.format(_app.constants.formats.timepickerJsMoment),
                    end: event.end.format(_app.constants.formats.timepickerJsMoment),
                    id: event.id
                }
            }).done(function () {
                mApp.unblock(".m-calendar__container");
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            }).fail(function (error) {
                mApp.unblock(".m-calendar__container");
                if (error.responseText)
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                else
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                revertFunc();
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
            url: "/tutor/sesiones/get".proto().parseURL()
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
                datatable.load(calEvent.id);
                $("#edit_modal").modal("show");
                $("#edit_modal").one("hidden.bs.modal",
                    function () {
                        inDetail = false;
                        $("#tabContent a").removeClass("active").removeClass("show");
                        $(".tab-pane").removeClass("active").removeClass("show");
                        datatable.destroy();
                    });
            });
        },
        eventResize: calendar.updateEvents,
        eventDrop: calendar.updateEvents,
        firstDay: 1,
        header: {
            center: "agendaWeek"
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
            url: "/tutor/sesiones/get".proto().parseURL()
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
                datatable.load(calEvent.id);
                $("#edit_modal").modal("show");
                $("#edit_modal").one("hidden.bs.modal",
                    function () {
                        inDetail = false;
                        $("#tabContent a").removeClass("active").removeClass("show");
                        $(".tab-pane").removeClass("active").removeClass("show");
                        datatable.destroy();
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
            url: "/tutor/sesiones/get".proto().parseURL()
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
                datatable.load(calEvent.id);
                $("#edit_modal").modal("show");
                $("#edit_modal").one("hidden.bs.modal",
                    function () {
                        inDetail = false;
                        $("#tabContent a").removeClass("active").removeClass("show");
                        $(".tab-pane").removeClass("active").removeClass("show");
                        datatable.destroy();
                    });
            });
        },
        eventResize: calendar.updateEvents,
        eventDrop: calendar.updateEvents,
        firstDay: 1,
        height: 600,
        header: {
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

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: "/tutor/sesiones/asistencias/get".proto().parseURL()
                }
            }
        },
        pagination: false,
        columns: [
            {
                field: "code",
                title: "Código",
                width: 120
            },
            {
                field: "name",
                title: "Nombre Completo",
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
                    url: `/tutor/sesiones/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#edit-form").get(0);
                    formElements["Edit_Id"].value = result.id;
                    $("#Edit_Date").datepicker("setDate", result.date);
                    $("#Edit_Start").timepicker("setTime", result.start);
                    $("#Edit_End").timepicker("setTime", result.end);
                    $("#Edit_TutoringStudentIds").val(result.students).trigger("change");
                    $("#Edit_CampusId").val(result.campusId).trigger("change");
                    $("#Edit_UrlConference").val(result.urlConference);
                    $("#Edit_EditableLink").val(result.editableLink);
                    buildingDefault = result.buildingId;
                    classroomDefault = result.classroomId;
                    $("#edit-form input").prop("disabled", true);
                    $("#edit-form select").prop("disabled", true);
                    if (result.editable) {
                        $("#btnEdit").show();
                        $("#btnDelete").show();
                        $("#btnSave").hide();
                        $("#btnCancelEdit").hide();
                        $("#separator").show();
                        $("#btnEditLink").hide();
                    }
                    else {
                        if (result.editableLink) {
                            $("#btnEdit").hide();
                            $("#btnEditLink").show();

                            $("#btnDelete").hide();
                            $("#btnSave").hide();
                            $("#btnCancelEdit").hide();
                            $("#separator").show();
                        }
                        else {
                            $("#btnEditLink").hide();
                            $("#btnEdit").hide();
                            $("#btnDelete").hide();
                            $("#btnSave").hide();
                            $("#btnCancelEdit").hide();
                            $("#separator").hide();
                        }

                    }
                    postFill();
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        },
        submit: {
            create: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("#btnCreate").addLoader();
                $(formElement).find("input").prop("disabled", true);
                $(formElement).find("select").prop("disabled", true);

                $.ajax({
                    url: $(formElement).attr("action"),
                    type: "POST",
                    data: data
                })
                    .always(function () {
                        $(formElement).find("#btnCreate").removeLoader();
                        $(formElement).find("input").prop("disabled", false);
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#add_modal").modal("hide");
                        calendar.reload();
                    }).fail(function (e) {
                        if (e.responseText != null) {
                            toastr.error(e.responseText, _app.constants.toastr.title.error);
                            $("#add_form_msg_txt").html(e.responseText);
                        }
                        else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        } 
                        $("#add_form_msg").removeClass("m--hide").show();
                    });
            },
            edit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("#btnSave").addLoader();
                $(formElement).find("#btnCancelEdit").addLoader();
                $(formElement).find("input").prop("disabled", true);
                $(formElement).find("select").prop("disabled", true);

                $.ajax({
                    url: $(formElement).attr("action"),
                    type: "POST",
                    data: data
                })
                    .always(function () {
                        $(formElement).find("#btnSave").removeLoader();
                        $(formElement).find("#btnCancelEdit").removeLoader();
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        form.switch.editToDetail();
                        $("#edit_modal").modal("hide");
                        calendar.reload();
                    }).fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
                        else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_form_msg").removeClass("m--hide").show();
                    });
            }
        },
        reset: {
            create: function () {
                createValidateForm.resetForm();
                var currentTime = moment();
                var roundMinutes = Math.ceil(currentTime.minute() / 15) * 15;
                var formated = currentTime.minute(roundMinutes).format(_app.constants.formats.timepickerJsMoment);
                $("#Add_Start").timepicker("setTime", formated);
                $("#Add_End").timepicker("setTime", formated);
                $("#Add_CampusId").prop("selectedIndex", 0).trigger("change");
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
            detailToEditLink: function () {
                $("#Edit_Id").prop("disabled", false);
                $("#Edit_UrlConference").prop("disabled", false);
                $("#Edit_EditableLink").prop("disabled", false);
                $("#btnEditLink").hide();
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
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La sesión de tutoría será eliminada permanentemente",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: "/tutor/sesiones/eliminar/post".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                $("#edit_modal").modal("hide");
                                calendar.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La sesión de tutoría ha sido eliminada con éxito",
                                    confirmButtonText: "Excelente"
                                });
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "Ocurrió un error al intentar eliminar la sesión de tutoría"
                                });
                            }
                        });
                    });
                }
            });
        }
    };

    var datatable = {
        load: function (id) {
            options.data.source.read.url = `/tutor/sesiones/${id}/asistencias/get`.proto().parseURL();
            studentsDatatable = $(".students-datatable").mDatatable(options);
        },
        destroy: function () {
            studentsDatatable.destroy();
            studentsDatatable = null;
        }
    }

    var events = {
        init: function () {
            $("#btnAdd").on("click",
                function () {
                    form.show.create();
                });

            $("#btnEdit").on("click",
                function () {
                    form.switch.detailToEdit();
                });
            $("#btnEditLink").on("click",
                function () {
                    form.switch.detailToEditLink();
                });
            $("#btnCancelEdit").on("click",
                function () {
                    form.switch.editToDetail();
                });
            $("#btnDelete").on("click",
                function () {
                    form.delete($("#Edit_Id").val());
                });
            $(".nav-link").on("shown.bs.tab", function (event) {
                studentsDatatable.adjustCellsWidth();
            });
            $("#add_modal, #edit_modal").on("shown.bs.modal", function () {
                $(".select2-tutoring-students").select2({
                    placeholder: "Tutorados",
                    allowClear: true
                });
            });

            $("#add-form input[name=AllTutoringStudents]").on("click", function () {
                if ($("#add-form input[name=AllTutoringStudents]").is(':checked')) {
                    $("#Add_TutoringStudentIds > option").prop("selected", true);
                    $("#Add_TutoringStudentIds").trigger("change");
                } else {
                    $("#Add_TutoringStudentIds > option").prop("selected", false);
                    $("#Add_TutoringStudentIds").trigger("change");
                }
            });

            $("#edit-form input[name=AllTutoringStudents]").on("click", function () {
                if ($("#edit-form input[name=AllTutoringStudents]").is(':checked')) {
                    $("#Edit_TutoringStudentIds > option").prop("selected", true);
                    $("#Edit_TutoringStudentIds").trigger("change");
                } else {
                    $("#Edit_TutoringStudentIds > option").prop("selected", false);
                    $("#Edit_TutoringStudentIds").trigger("change");
                }
            });

        }
    }

    var select2 = {
        init: function () {
            this.campuses.initEvents();
            this.buildings.initEvents();
            this.campuses.init();
            this.tutoringStudents.init();
            $("#Add_ClassroomId").select2({
                dropdownParent: $("#add_modal .modal-body")
            });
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
                    //$(".select2-campuses").trigger("change");

                    if (result.items.find(x => x.text == 'Sin Asignar'))
                        $('.select2-campuses').val(result.items.find(x => x.text == 'Sin Asignar').id).trigger('change');
                    else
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
        //classrooms2: {
        //    init: function (id, value, defaultValue) {
        //        if (id) {
        //            $(`#${id}`).prop("disabled", true);
        //            $(`#${id}`).empty();
        //        }
        //        else {
        //            $(".select2-classrooms").prop("disabled", true);
        //            $(".select2-classrooms").empty();
        //        }
        //        if (!value) {
        //            $(".select2-classrooms").prop("disabled", false);
        //            return;
        //        } 
        //        $(".select2-classrooms").select2({

        //            ajax: {
        //                data: function (params) {
        //                    console.log(params);
        //                    var data = {
        //                        search: params.term || params.q || "",
        //                        query: params.q || params.term || "",
        //                        type: params._type,
        //                        page: params.page || 1
        //                    };
        //                    return data;
        //                },
        //                delay: 200,
        //                type: "GET",
        //                url: `/api/aulas/get/campus-aulas?buildingId=${value}`.proto().parseURL()
        //            },
        //            placeholder: "Profesor",
        //            dropdownParent: $(".select2-classrooms").closest(".modal-body"),
        //            processResults: function (data, params) {
        //                var result = {
        //                    results: data.items
        //                };
        //                return result;
        //            }
        //        });
        //    }
        //},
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
        },
        //classrooms: {
        //    init: function (id, value, defaultValue) {
        //        if (id) {
        //            $(`#${id}`).prop("disabled", true);
        //            $(`#${id}`).empty();
        //        }
        //        else {
        //            $(".select2-classrooms").prop("disabled", true);
        //            $(".select2-classrooms").empty();
        //        }
        //        if (!value) {
        //            $(".select2-classrooms").prop("disabled", false);
        //            return;
        //        } 
        //        $.ajax({
        //            url: `/api/aulas/get?buildingId=${value}`.proto().parseURL()
        //        }).done(function (result) {
        //            if (!inDetail) {
        //                if (id) {
        //                    $(`#${id}`).prop("disabled", false);
        //                }
        //                else {
        //                    $(".select2-classrooms").prop("disabled", false);
        //                }
        //            }
        //            if (id) {
        //                $(`#${id}`).select2({
        //                    data: result.items,
        //                    placeholder: "Aula",
        //                    dropdownParent: $(`#${id}`).closest(".modal-body")
        //                });
        //                if (result.items.length > 0 && defaultValue)
        //                    $(`#${id}`).val(defaultValue);
        //                if (result.items.length > 0 && classroomDefault)
        //                    $(`#${id}`).val(classroomDefault);
        //                $(`#${id}`).trigger("change");
        //            }
        //            else {
        //                $("#Add_ClassroomId").select2({
        //                    data: result.items,
        //                    placeholder: "Aula",
        //                    dropdownParent: $("#add_modal .modal-body")
        //                });
        //                $("#Edit_ClassroomId").select2({
        //                    data: result.items,
        //                    placeholder: "Aula",
        //                    dropdownParent: $("#edit_modal .modal-body")
        //                });
        //                if (result.items.length > 0 && defaultValue)
        //                    $(".select2-classrooms").val(defaultValue);
        //                if (result.items.length > 0 && classroomDefault)
        //                    $(".select2-classrooms").val(classroomDefault);
        //                $(".select2-classrooms").trigger("change");
        //            }
        //        });
        //    }
        //},
        tutoringStudents: {
            init: function () {
                $.ajax({
                    url: `/api/tutorados/propios/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-tutoring-students").select2({
                        data: result.items,
                        placeholder: "Tutorados",
                        allowClear: true
                    });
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

    var validate = {
        init: function () {
            createValidateForm = $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.create(formElement);
                }
            });

            editValidateForm = $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit(formElement);
                }
            });

            editlinkValidateForm = $("#editlink-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit(formElement);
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
            validate.init();
        }
    }
}();

$(function () {
    Tutorial.init();
});