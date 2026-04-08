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
            url: "/matricula/alumno/horario".proto().parseURL(),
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
    };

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
                info: false,
                serverSide: false,
                filter: false,
                ordering: false,
                ajax: {
                    url: `/matricula/alumno/cursos`.proto().parseURL(),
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
                    },
                    {
                        data: null,
                        title: " ",
                        width: "50px",
                        className: "text-center",
                        render: function (data) {
                            if (data.confirmed) {
                                return "--";
                            }
                            return '<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + data.id + '"><i class="la la-trash"></i></button>';
                        }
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
            options: {
                ajax: {
                    url: null,
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                serverSide: false,
                columns: [
                    {
                        data: null,
                        width: "40px",
                        render: function (data) {
                            if (!data.active && data.vacancies <= 0) return " Llena ";
                            if (!data.active && data.intersection) return " Cruce ";
                            return '<input type="radio" name="id" value="' + data.value + '" ' + (data.active ? "checked" : "") + ">";
                        }
                    },
                    {
                        data: "section",
                        width: "70px"
                    },
                    {
                        data: "schedules"
                    },
                    {
                        data: "teachers"
                    },
                    {
                        width: "40px",
                        data: "vacancies"
                    }
                ],
                paging: false,
                ordering: false
            },
            load: function (id) {

                var url = `/matricula/curso/secciones/${id}`.proto().parseURL();

                if (datatable.schedules.object !== undefined && datatable.schedules.object !== null) {
                    $("#schedules_table").DataTable().clear().draw();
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
                info:false,
                serverSide: false,
                paging: false,
                ordering: false,
                orderable: false,
                ajax: {
                    url: "/matricula/alumno/tramites".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                    },
                    dataSrc: ""
                },
                columns: [
                    {
                        data: "name",
                        title: "Compromiso de Pago"
                    },
                    {
                        data: "cost",
                        title: "Costo",
                        width: "70px",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ],
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();

                    // Total over all pages
                    total = api
                        .column(1)
                        .data()
                        .reduce(function (a, b) {
                            return a + b;
                        }, 0);

                    // Update footer
                    $(api.column(1).footer()).html("S/. " + total.toFixed(2));
                }
            },
            init: function () {
                if ($("#procedure-table").length) {
                    this.object = $("#procedure-table").DataTable(this.options);
                }
            },
            reload: function () {
                if (this.object !== null) {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var events = {
        init: function () {
            $(".course-term").on("click", function () {
                var id = $(this).data("id");

                $("#course-code").text($(this).data("code"));
                $("#course-name").text($(this).data("name"));
                $("#curriculum").text($(this).data("curriculum"));
                $("#academicyear").text($(this).data("year"));
                $("#credits").text($(this).data("credits"));
                $("#try").text($(this).data("try"));

                $("#schedules_modal").modal("show");

                //ajax.course.load(id);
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
                    url: `/matricula/curso/informacion/${id}`.proto().parseURL(),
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

        //if (CourseTable.selectedCredits() < 12) {
        //    //swal("Créditos insuficientes", "Debe seleccionar un mínimo de 12 créditos para proceder con la matrícula", "warning");
        //    swal({
        //        title: "Créditos insuficientes",
        //        text: "Debe seleccionar un mínimo de 12 créditos para proceder con la matrícula",
        //        type: "warning",
        //        confirmButtonText: "Entendido"
        //    });
        //    return;
        //}

        var messageText = "Será asignado a las secciones seleccionadas e indicará que esta de acuerdo con todos los términos y condiciones de la Universidad.";
        //var messageText = "Los estudiantes regulares, deben matricularse en los créditos de los cursos del ciclo que le corresponde de acuerdo al plan de estudios del programa de estudios según el articulo 35 del reglamento de matrícula. En caso exista incumplimiento de dicho articulo u otros que se encuentren en el reglamento de matrícula, el área académica puede realizar las modificaciones de oficio respectivas.";
        if (CourseTable.selectedCredits() < 12) {
            messageText = "Se han seleccionado menos de 12 créditos y la matrícula será considera especial. Al confirmar indicará que esta de acuerdo con todos los términos y condiciones de la Universidad. ¿Desea proceder con la matrícula?";
        }

        swal({
            title: "Confirmar matrícula",
            text: messageText,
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
                        $("#btn-pay-link").removeClass("m--hide");
                        $("#btn-undo").removeClass("m--hide");

                        $("#btnCreate").addClass("m--hide");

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
    tl.pg.init({
        pg_caption: "Guía virtual",
        ready_callback: function () {
            $(".tlypageguide_close").html("Cerrar");
        }
    });
});