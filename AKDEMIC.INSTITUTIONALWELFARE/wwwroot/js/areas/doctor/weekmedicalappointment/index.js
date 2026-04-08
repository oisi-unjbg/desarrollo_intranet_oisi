var InitApp = function () {
    var datetimePicker = {
        init: function () {
            $("#exportModal input[name=SearchDateTimeInit]").datetimepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });

            $("#exportModal input[name=SearchDateTimeEnd]").datetimepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };
    var report = {
        init: function () {
            this.excel.init();
        },
        excel: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#btnExportExcel").on("click", function () {
                    report.excel.download();
                })
            },
            download: function () {
                $("#btnExportExcel").addLoader();
                $.fileDownload(`/doctor/horario-citas/citas-programadas/get-excel`.proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        searchDateTimeInit: $("#exportModal input[name=SearchDateTimeInit]").val(),
                        searchDateTimeEnd: $("#exportModal input[name=SearchDateTimeEnd]").val(),
                    }
                })
                .done(function () {
                    $("#btnExportExcel").removeLoader();
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                })
                .fail(function (e) {
                    $("#btnExportExcel").removeLoader();
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                });
            },
        },
    };



    var fullCalendar;
    var dateToday = new Date();
    var select = {
        init: function () {
            this.users.init();
            this.usersType.init();
        },
        usersType: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/tiposdeusuario/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#add-form .userTypeSelect").select2({
                        data: result
                    });

                    $("#edit-form .userTypeSelect").select2({
                        data: result
                    });

                });
            },
            events: function () {
                $("#add-form .userTypeSelect").on("change", function () {
                    $('#add-form select[name="UserId"]').empty();
                });

                $("#edit-form .userTypeSelect").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por codigo , estamos inicializando
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    $('#edit-form select[name="UserId"]').empty();
                });
            }
        },
        users: {
            init: function () {
                $('#add-form select[name="UserId"]').select2({
                    allowClear: true,
                    placeholder: "Buscar..",
                    ajax: {
                        type: 'GET',
                        url: ("/usuarios/get").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term,
                                page: params.page || 1,
                                userType: $("#add-form .userTypeSelect").val()
                            };
                        },
                        minimumInputLength: 1
                    }
                });

                $('#edit-form select[name="UserId"]').select2({
                    allowClear: true,
                    placeholder: "Buscar..",
                    ajax: {
                        type: 'GET',
                        url: ("/usuarios/get").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term,
                                page: params.page || 1,
                                userType: $("#edit-form .userTypeSelect").val()
                            };
                        },
                        minimumInputLength: 1
                    }
                });
            }
        }
    };
    var datepicker = {
        init: function () {
            $("#DateMedicalCare").datepicker({
                defaultDate: "+0d",
                startDate: dateToday
            }).val(moment().format('DD/MM/YYYY'));
            $("#DateMedicalCare2").datepicker({ defaultDate: "+0d", startDate: dateToday, });

            $("#StartTimeMedicalCare").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
            $("#EndTimeMedicalCare").timepicker({ minuteStep: 5 }).timepicker("setTime", "8:00 AM");
            $("#StartTimeMedicalCare2").timepicker({ minuteStep: 5 });
            $("#EndTimeMedicalCare2").timepicker({ minuteStep: 5 });
        }
    };

    var calendar = {
        init: function () {
            fullCalendar = $(".m-calendar__container").fullCalendar(calendar.defaultSettings);
        },
        defaultSettings: {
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
                    //element.data("content");
                    element.data("placement", "top");
                    mApp.initPopover(element);
                } else if (element.hasClass("fc-time-grid-event")) {
                    element.find(".fc-title").append("<div class=\"fc-description\"></div>");


                } else if (element.find(".fc-list-item-title").length !== 0) {
                    element.find(".fc-list-item-title").append("<div class=\"fc-description\"></div>");

                }

                var fc_title = element.find(".fc-title").clone().children().remove().end().text();
                element.find(".fc-description");


                //element.find(".fc-description").append(`<button data-id='${event.id}' style='height: 13px;width: 22px;float: right;' class='btn btn-danger delete'><i style='font-size: 7px;' class='fa fa-trash'></i></button>
                //<button data-id='${event.id}' style='height: 13px;width: 22px;float: right;margin-right: 3px;' class='btn btn-info edit'><i style='font-size: 7px;' class='fa fa-edit'></i></button>
                //`);
                element.css("border-color", "#" + fc_title.proto().toRGB()).css("border-width", "2px");
                element.find(".fc-content").css('cursor', 'pointer');
            },
            events: {
                className: "m-fc-event--primary",
                error: function () {
                    toastr.error("Ocurrió un problema con el servidor", "Error");
                },
                url: ("/doctor/horario-citas/get").proto().parseURL()
            },
            eventAfterAllRender: function () {
                $(".fc-prev-button").prop("disabled", false);
                $(".fc-next-button").prop("disabled", false);
                mApp.unblock(".m-calendar__container");
            },
            eventClick: function (calEvent, jsEvent, view) {
                //mApp.blockPage();
                if (calEvent.attended)
                    toastr.warning("La cita ha sido atendida", _app.constants.toastr.title.warning);
                else if (calEvent.dateFinish)
                    toastr.warning("La cita no fue atendida", _app.constants.toastr.title.warning);
                else {
                    //mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
                    modal.medicalAppointment.load(calEvent.id);
                }
            },
            firstDay: 1,
            header: {
                left: "prev,next today",
                center: "title"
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
            slotDuration: "00:10:00",
            timeFormat: "h(:mm)A"
        }
    };

    var modal = {
        init: function () {
            this.medicalAppointment.init();
        },
        medicalAppointment: {
            init: function () {
                this.create.events();
                this.events();
            },
            create: {
                object: $("#add-form").validate({
                    submitHandler: function (formElement, e) {
                        $("#btnSave").addLoader();
                        e.preventDefault();
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: $(formElement).serialize()
                        }).done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);                            
                            if (fullCalendar !== null) {
                                $(fullCalendar).fullCalendar("destroy");
                                fullCalendar = null;
                            }
                            fullCalendar = $(".m-calendar__container").fullCalendar(calendar.defaultSettings);
                            $("#btnSave").removeLoader();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnSave").removeLoader();
                        }).always(function () {

                        });
                    }
                }),
                clear: function () {
                    this.object.resetForm();
                    $('#add-form .userTypeSelect').val(-1).trigger("change");;
                    $("#DateMedicalCare").datepicker({
                        defaultDate: "+0d",
                        startDate: dateToday
                    }).val(moment().format('DD/MM/YYYY'));
                    $('#DateMedicalCare').datepicker('update');
                    $("#StartTimeMedicalCare").timepicker({ minuteStep: 5 }).timepicker("setTime", "7:00 AM");
                    $("#EndTimeMedicalCare").timepicker({ minuteStep: 5 }).timepicker("setTime", "8:00 AM");
                },
                events: function () {
                    $("#add-modal").on("hidden.bs.modal", function () {
                        modal.medicalAppointment.create.clear();
                    });
                },
            },
            load: function (id) {
                $.ajax({
                    type: 'GET',
                    url: `/doctor/horario-citas/obtener/${id}`.proto().parseURL(),
                }).done(function (data) {
                    $("#edit-modal").modal('show');
                    $("#edit-form select[name='UserId']").append(new Option(`${data.fullName}`, `${data.userId}`, true, true));
                    $("#edit-form .userTypeSelect").val(data.userType).trigger("change", [true]);;
                    $("#edit-form input[name='Id']").val(data.id);
                    $("#edit-form input[id='DateMedicalCare2']").val(data.datemedicalcare);
                    $("#userIdDefault").val(data.userId);

                    $("#edit-form input[id='StartTimeMedicalCare2']").timepicker("setTime", data.starttimemedicalcare);
                    $("#edit-form input[id='EndTimeMedicalCare2']").timepicker("setTime", data.endtimemedicalcare);


                    if (data.isPossibleMedicalAtention) {
                        $("#btnAttend").css("display", "block");
                    } else {
                        $("#btnAttend").css("display", "none");
                    }

                });
            },
            edit: {
                object: $("#edit-form").validate({
                    submitHandler: function (formElement, e) {
                        $("#btnUpdate").addLoader();
                        e.preventDefault();
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: $(formElement).serialize()
                        }).done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            /*toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.update);*/
                            if (fullCalendar !== null) {
                                $(fullCalendar).fullCalendar("destroy");
                                fullCalendar = null;
                            }
                            fullCalendar = $(".m-calendar__container").fullCalendar(calendar.defaultSettings);
                            $("#btnUpdate").removeLoader();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnUpdate").removeLoader();
                        }).always(function () {

                        });
                    }
                }),
            },
            delete: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "La cita será eliminada permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/doctor/horario-citas/eliminar/${id}`.proto().parseURL(),
                                type: "POST",
                                success: function (result) {
                                    $(".modal").modal("hide");
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La cita se eliminó correctamente",
                                        confirmButtonText: "Excelente"
                                    });
                                    if (fullCalendar !== null) {
                                        $(fullCalendar).fullCalendar("destroy");
                                        fullCalendar = null;
                                    }
                                    fullCalendar = $(".m-calendar__container").fullCalendar(calendar.defaultSettings);
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "No se pudo eliminar la cita"
                                    });
                                }
                            });
                        })
                    }
                });
            },
            events: function () {
                $("#btnDelete").on("click", function () {
                    let id = $("#edit-form input[name='Id']").val();
                    modal.medicalAppointment.delete(id);
                });

                $("#btnAttend").on("click", function () {
                    $("#btnAttend").addLoader();
                    let id = $("#edit-form input[name='Id']").val();
                    $("#btnAttend").removeLoader();
                    window.location.href = `/doctor/horario-citas/detalle-historico/${id}`;
                });
            }
        }
    };
    return {
        init: function () {
            modal.init();
            datepicker.init();
            select.init();
            calendar.init();
            report.init();
            datetimePicker.init();
        }
    }
}();


$(function () {
    InitApp.init();
});