var FinishedTutoringSession = function () {

    var sessionsDatatable = null;
    var problemsDatatable = null;
    var problemsForm = null;
    var sendForm = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/tutor/sesiones-finalizadas/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.typeSection = $("#type-section").val();
                d.search = $("#search").val().toUpperCase();
                d.term = $("#select_term").val();
            }
        },
        order: [[0, 'desc']],
        columns: [
            { title: "Fecha", data: "date" },
            { 
                title: "Hora", 
                data: null,
                render: function (data, type, row) {
                    var hour = Math.floor(row.duration);
                    var minutes = row.duration % 1;
                    var tmp = "De " + row.startTime + "</br>a " + row.endTime + ((minutes === 0) ? (" (" + hour + "h)") : ("</br>(" + hour + "h " + minutes * 60 + "m)"));
                    return tmp;
                }
            },
            { title: "Sede", data: "classroom.building.campus.name" },
            { title: "Pabellón", data: "classroom.building.name" },
            {
                title: "Aula",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    return `${row.classroom.description} (${row.classroom.classroomType.name})`
                }
            },
            {
                title: "Tipo",
                data: "isMultiple",
                orderable: false,
                render: function (data) {
                    return data ? "Grupal" : "Individual";
                }
            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.isMultiple) {
                        if (!row.up) {
                            tmp += `<a href="/tutor/sesiones-finalizadas/${row.id}/editar" class="btn btn-primary btn-sm m-btn m-btn--icon">`;
                            tmp += `<span><i class="la la-edit"></i><span>Asistencia y Valoración</span></span></a> `;
                        }
                        else {
                            tmp += `<span>Aún no inicia la sesión</a> `;
                        }
                    }
                    else {
                        if (!row.up) {
                            tmp += `<a href="/tutor/sesiones-finalizadas/${row.id}/editar" class="btn btn-primary btn-sm m-btn m-btn--icon">`;
                            tmp += `<span><i class="la la-edit"></i><span>Asistencia y Observaciones</span></span></a> `;
                            tmp += `<button data-id="${row.id}" data-refe="${row.canBeReferred}" class="btn btn-info btn-sm m-btn m-btn--icon btn-problems">`;
                            tmp += `<span><i class="la la-list"></i><span>Problemas</span></span></button> `;
                        }
                        else {
                            tmp += `<span>Aún no inicia la sesión</a> `;
                        }
                    }

                    //if (row.canBeReferred) {
                    //    tmp += `<button data-id="${row.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-send">`;
                    //    tmp += `<span><i class="la la-paper-plane"></i><span>Referir</span></span></button> `;
                    //}
                    return tmp;
                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: ""
        },
        columns: [
            { title: "Código", data: "code" },
            { title: "Categoría", data: "category" },
            { title: "Descripción", data: "description" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (sessionsDatatable === null) {
                sessionsDatatable = $(".sessions-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                sessionsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            sessionsDatatable.on("click", ".btn-problems", function () {
                var id = $(this).data("id");
                var canBeReferred = $(this).data("refe");
                form.problems.show(id, canBeReferred);
                form.send.show(id);
            });
            sessionsDatatable.on("click", ".btn-send", function () {
                var id = $(this).data("id");
                form.send.show(id);
            });
        },
        problems: {
            init: function (id) {
                options2.ajax.url = `/tutor/sesiones-finalizadas/${id}/problemas/get`.proto().parseURL();
                if (problemsDatatable != null) {
                    problemsDatatable.destroy();
                }
                problemsDatatable = $(".problems-datatable").DataTable(options2);
                this.initEvents();
            },
            reload: function () {
                problemsDatatable.ajax.reload();
            },
            destroy: function () {
                problemsDatatable.destroy();
                $(".problems-datatable").empty();
                problemsDatatable = null;
            },
            initEvents: function () {
                problemsDatatable.on("click", ".btn-delete", function () {
                    var sessionId = $("#problems-form input[name='TutoringSessionId']").val();
                    var problemId = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El problema será eliminado de la sesión de tutoría",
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
                                    url: `/tutor/sesiones-finalizadas/${sessionId}/problemas/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        problemId: problemId
                                    },
                                    success: function (result) {
                                        problemsDatatable.ajax.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El problema de la sesión de tutoría ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al eliminar al problema de la sesión de tutoría"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            }
        }
    };

    var form = {
        problems: {
            show: function (id, canBeReferred) {
                $("#canBeReferred").hide();
                if (canBeReferred)
                    $("#canBeReferred").show();
                $("#problems-modal").modal("show");
                $("#problems-modal input[name='TutoringSessionId']").val(id);
                $("#problems-modal").one("shown.bs.modal", function () {
                    datatable.problems.init(id);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/tutor/sesiones-finalizadas/${$("#TutoringSessionId").val()}/problemas/crear/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        problemsDatatable.ajax.reload();
                        form.problems.reset();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#problems-msg-txt").html(e.responseText);
                        else $("#problems-msg-txt").html(_app.constants.ajax.message.error);
                        $("#problems-msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                let saveId = $("#TutoringSessionId").val();
                problemsForm.resetForm();
                $("#referir-msg").addClass("m--hide").hide();
                $("#problems-msg").addClass("m--hide").hide();
                $("#TutoringSessionId").val(saveId).trigger("change");
                $(".select2-categories").prop("selectedIndex", 0).trigger("change");
            }
        },
        send: {
            show: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/tutor/sesiones-finalizadas/${id}/referido/get`.proto().parseURL()
                }).always(function () {
                    mApp.unblockPage();
                }).done(function (result) {
                    $("#TutoringSessionSendId").val(id);
                    $("#SupportOfficeId").val(result.supportOfficeId).trigger("change");
                    //$("#send-modal").modal("show");
                }).fail(function (e) {
                    //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#referir-msg-txt").html(e.responseText);
                    else $("#referir-msg-txt").html(_app.constants.ajax.message.error);
                    $("#referir-msg").removeClass("m--hide").show();
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/tutor/sesiones-finalizadas/${$("#TutoringSessionSendId").val()}/referido/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        form.send.reset();
                        $("#problems-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#send-msg-txt").html(e.responseText);
                        else $("#send-msg-txt").html(_app.constants.ajax.message.error);
                        $("#send-msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                let saveId = $("#TutoringSessionSendId").val();
                $("#send-msg").addClass("m--hide").hide();
                $("#problems-msg").addClass("m--hide").hide();
                $("#referir-msg").addClass("m--hide").hide();
                $("#TutoringSessionSendId").val(saveId).trigger("change");
            }
        }
    }

    var select2 = {
        init: function () {
            this.term.init();
            this.type.init();
            this.categories.init();
            this.supportOffices.init();
        },
        term: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#select_term").select2({
                        data: result.items
                    });
                    if (result.selected !== null) $("#select_term").val(result.selected).trigger("change.select2");
                    $("#select_term").on("change", function () {
                        datatable.init();
                    }).trigger("change");
                });
            }
        },
        categories: {
            init: function () {
                $(".select2-categories")
                    .on("change", function () {
                        select2.problems.init($(this).val());
                    })
                    .select2({
                        minimumResultsForSearch: -1
                    }).trigger("change");
            }
        },
        problems: {
            init: function (id) {
                $(".select2-problems").empty();
                $.ajax({
                    url: `/api/problemas/get?category=${id}`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-problems").select2({
                        data: result.items,
                        dropdownParent: $("#problems-modal .modal-body")
                    });
                });
            }
        },
        supportOffices: {
            init: function () {
                $.ajax({
                    url: "/api/oficinas-de-apoyo/get".proto().parseURL()
                }).done(function (result) {
                    $("#SupportOfficeId").select2({
                        data: result.items,
                        dropdownParent: $("#problems-modal .modal-body")
                    });
                });
            }
        },
        type: {
            init: function () {
                $("#type-section")
                    .on("change", function () {
                        datatable.init();
                    })
                    .select2({
                    });
            }
        }
    };

    var validate = {
        init: function () {
            problemsForm = $("#problems-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.problems.submit(formElement);
                }
            });
            sendForm = $("#send-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.send.submit(formElement);
                }
            });
        }
    }

    var events = {
        init: function () {
            $("#problems-modal").on("hidden.bs.modal", function () {
                form.problems.reset();
                datatable.problems.destroy();
            });
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };
    return {
        init: function () {
            search.init();
            //datatable.init();
            select2.init();
            validate.init();
            events.init();
        }
    }
}();

$(function () {
    FinishedTutoringSession.init();
});