var TutoringStudent = function () {

    var studentsDatatable = null;
    var problemsDatatable = null;
    var sendForm = null;
    var attendanceForm = null;
    var historyDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [[8, 'desc']],
        ajax: {
            url: "/tutoria/tutorados-referidos/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#term_filter").val();
                d.search = $("#search").val().toUpperCase();
                d.careerId = $("#career-filter").val();
                delete d.columns;
            }
        },
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                titleAttr: "CSV"
            },
            {
                extend: "excel",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                titleAttr: "Excel"
            },
            {
                extend: "pdf",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-pdf-o'></i><span>PDF</span>",
                titleAttr: "PDF"
            }
        ],
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.picture)
                        tmp += `<img src="${"/imagenes/" + row.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "name" },
            { title: "DNI", data: "dni" },
            { title: "Telefono", data: "phone" },
            { title: "Usuario", data: "userName" },
            //{ title: "Sede", data: "campus" },
            { title: "Escuela Profesional", data: "career" },
            { title: "Ciclo", data: "currentAcademicYear" },
            //{ title: "Período de Ingreso", data: "admissionTerm" },
            { title: "Horario de Sesión", data: "session" },
            //{ title: "Aula", data: "location" },
            { title: "Referido por", data: "tutor" },
            { title: "Referido el", data: "datetime" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.studentId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Perfil</span></span></button> `;
                    tmp += `<button data-sessionid="${row.sessionId}" data-studentid="${row.studentId}" class="btn btn-success btn-sm m-btn m-btn--icon btn-session">`;
                    tmp += `<span><i class="la la-edit"></i><span>Atender</span></span></button> `;
                    tmp += `<button data-sessionid="${row.sessionId}" data-studentid="${row.studentId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-history-refe">`;
                    tmp += `<span><i class="la la-list"></i><span>Historial</span></span></button> `;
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
            {
                title: "Categoría",
                data: null,
                render: function (data, type, row) {
                    return row.category;
                }
            },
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

    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [[4, 'desc']],
        ajax: {
            url: ""
        },
        columns: [
            { title: "Referido por", data: "nameAttend" },
            { title: "Horario de Sesión", data: "session" },
            { title: "Observación", data: "observation" },
            { title: "Problemas", data: "problems" },
            { title: "Referido el", data: "datetime", orderable: false },
            { title: "Referido a", data: "supportOffice", orderable: false },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail2">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                studentsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            studentsDatatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                form.load.load(id);
            });
            studentsDatatable.on("click", ".btn-session", function () {
                var sessionId = $(this).data("sessionid");
                var studentId = $(this).data("studentid");
                form.session.show(sessionId, studentId);
            });
            studentsDatatable.on("click", ".btn-send", function () {
                var sessionId = $(this).data("sessionid");
                var studentId = $(this).data("studentid");
                form.send.show(sessionId, studentId);
            });
            studentsDatatable.on("click", ".btn-history-refe", function () {
                var sessionId = $(this).data("sessionid");
                var studentId = $(this).data("studentid");
                form.history.show(sessionId, studentId);
            });
        },
        problems: {
            init: function (id) {
                options2.ajax.url = `/tutoria/tutorados-referidos/${id}/problemas/get`.proto().parseURL();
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
                    var attendanceId = $("#problems-form input[name='TutoringSessionId']").val();
                    var problemId = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El problema será eliminado",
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
                                    url: `/tutoria/tutorados-referidos/${attendanceId}/problemas/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        problemId: problemId
                                    },
                                    success: function (result) {
                                        problemsDatatable.ajax.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El problema de la atención de tutoría ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al eliminar al problema de la atención de tutoría"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            },
        },
        history: {
            init: function (sessionId, studentId) {
                options3.ajax.url = `/tutoria/tutorados-referidos/${sessionId}/${studentId}/history/get`.proto().parseURL();
                if (historyDatatable != null) {
                    historyDatatable.destroy();
                }
                else {
                    historyDatatable = $(".history-datatable").DataTable(options3);
                    this.initEvents();
                }
            },
            initEvents: function () {
                historyDatatable.on("click", ".btn-detail2", function () {
                    var id = $(this).data("id");
                    form.history.detail(id);
                });
            },
            reload: function () {
                historyDatatable.ajax.reload();
            },
            destroy: function () {
                historyDatatable.destroy();
                $(".history-datatable").empty();
                historyDatatable = null;
            }
        }
    };

    var form = {
        add: {
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        attendanceDatatable.ajax.reload();
                        $("#add-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                createForm.resetForm();
                $("#createAlert").addClass("m--hide").hide();
            }
        },
        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/tutoria/atenciones/${id}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Edit_Id"].value = id;
                        formElements["Edit_Observation"].value = result.observation;
                        $("#Edit_TutoringStudentId").val(result.tutoringStudentId).trigger("change");
                        defaultTutorId = result.tutorId;
                        $("#edit-modal").modal("show");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        attendanceDatatable.ajax.reload();
                        $("#edit-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#editAlertText").html(e.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);
                        $("#editAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                editForm.resetForm();
                $("#editAlert").addClass("m--hide").hide();
            }
        },
        problems: {
            show: function (id) {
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
                    url: `/tutoria/tutorados-referidos/${$("#TutoringSessionId").val()}/problemas/crear/post`.proto().parseURL()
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
                $("#problems-msg").addClass("m--hide").hide();
                $("#TutoringSessionId").val(saveId).trigger("change");
                $(".select2-categories").prop("selectedIndex", 0).trigger("change");
            }
        },
        session: {
            show: function (sessionId, studentId) {
                $("#attendance-modal").modal("show");
                $("#attendance-modal input[name='TutoringSessionId']").val(sessionId);
                $("#attendance-modal input[name='TutoringStudentId']").val(studentId);
                $("#attendance-modal").one("shown.bs.modal", function () {
                    datatable.problems.init(sessionId);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/tutoria/tutorados-referidos/${$("#TutoringSessionId").val()}/${$("#TutoringStudentId").val()}/atender/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#attendance-modal").modal("hide");
                        studentsDatatable.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#attendance-msg-txt").html(e.responseText);
                        else $("#attendance-msg-txt").html(_app.constants.ajax.message.error);
                        $("#attendance-msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                let saveId = $("#TutoringSessionId").val();
                problemsForm.resetForm();
                $("#attendance-msg").addClass("m--hide").hide();
                $("#TutoringSessionId").val(saveId).trigger("change");
            }
        },
        send: {
            show: function (sessionId, studentId) {
                mApp.blockPage();
                $.ajax({
                    url: `/tutoria/tutorados-referidos/${sessionId}/${studentId}/referido/get`.proto().parseURL()
                }).always(function () {
                    mApp.unblockPage();
                }).done(function (result) {
                    $("#TutoringSessionSendId").val(sessionId);
                    $("#TutoringStudentSendId").val(studentId);
                    $("#SupportOfficeId").val(result.supportOfficeId).trigger("change");
                    $("#send-modal").modal("show");
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/tutoria/tutorados-referidos/${$("#TutoringSessionSendId").val()}/${$("#TutoringStudentSendId").val()}/referido/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        form.send.reset();
                        $("#send-modal").modal("hide");
                        studentsDatatable.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#send-msg-txt").html(e.responseText);
                        else $("#send-msg-txt").html(_app.constants.ajax.message.error);
                        $("#send-msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                let saveId1 = $("#TutoringSessionSendId").val();
                let saveId2 = $("#TutoringStudentSendId").val();
                $("#send-msg").addClass("m--hide").hide();
                $("#TutoringSessionSendId").val(saveId1).trigger("change");
                $("#TutoringStudentSendId").val(saveId2).trigger("change");
            }
        },

        history: {
            show: function (sessionId, studentId) {
                $("#history-modal").one("shown.bs.modal", function () {
                    datatable.history.init(sessionId, studentId);
                });
                $("#history-modal").modal("show");
            },
            detail: function (id) {
                location.href = `/tutoria/tutorados-referidos/${id}/history/detail`.proto().parseURL();
            }
        },
        load: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/tutoria/tutorados-referidos/${id}/${$("#term_filter").val()}/detalle`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {

                        if (result.pictureUrl != null)
                            $("#current-picture").attr("src", `/imagenes/${result.pictureUrl}`);
                        else
                            $("#current-picture").attr("src", `/images/demo/user.png`);


                        $("#CareerIdDefault").val(result.careerId);
                        $("#Name").val(result.name);
                        $("#MaternalSurname").val(result.maternalSurname);
                        $("#PaternalSurname").val(result.paternalSurname);
                        $("#Dni").val(result.dni);
                        $("#Email").val(result.email);
                        $("#PhoneNumber").val(result.phoneNumber);
                        $("#PictureUrl").val(result.pictureUrl);

                        var $radios = $('input:radio[name=Sex]');
                        if ($radios.is(':checked') === false) {
                            $radios.filter('[value=1]').prop('checked', true);
                        }
                        else {
                            $radios.filter('[value=2]').prop('checked', true);
                        }

                        $("#BirthDate").val(result.birthDate);
                        $("#Address").val(result.address);
                        $("#UserName").val(result.userName);
                        $("#CareerId").val(result.careerId).trigger("change");

                        $("#detail-modal").modal("show");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
            reset: function () {
            }
        }
    };

    var select2 = {
        init: function () {
            this.tutoringStudents.init();
            this.categories.init();
            this.careers.init();
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get/v2".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $("#term_filter").val(result.selected).trigger("change");
                    }
                    $("#term_filter").on("change", function () {
                        datatable.init();
                    });
                    $("#term_filter").trigger("change");
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items
                    });
                    $("#career-filter").on("change", function () {
                        datatable.init();
                    }).trigger("change");

                    $(".select2-careers")
                        .select2({
                            data: result.items
                        });
                    $(".select2-careers").val($("#CareerIdDefault").val()).trigger("change");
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
                    url: `/tutorias/problemas/get?category=${id}`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-problems").select2({
                        data: result.items,
                        dropdownParent: $("#attendance-modal .modal-body")
                    });
                });
            }
        },
        tutoringStudents: {
            init: function () {
                $.ajax({
                    url: "/tutorias/tutorados/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-tutoring-students").each(function (i, e) {
                        $(e).on("change", function () {
                            select2.tutors.init($(this).attr("id").replace("TutoringStudent", "Tutor"), $(this).val());
                        })
                            .select2({
                                data: result.items,
                                dropdownParent: $(e).closest(".modal-body")
                            }).trigger("change");
                    });
                });
            }
        },
        tutors: {
            init: function (selectorId, tutoringStudentId) {
                if (selectorId) {
                    $(`#${selectorId}`).empty();
                }
                else {
                    $(".select2-tutors").empty();
                }
                $.ajax({
                    url: `/tutorias/tutorados/${tutoringStudentId}/tutores/get`.proto().parseURL()
                }).done(function (result) {
                    if (selectorId) {
                        $(`#${selectorId}`).select2({
                            data: result.items,
                            dropdownParent: $(`#${selectorId}`).closest(".modal-body")
                        });
                    }
                    else {
                        $(".select2-tutors").each(function (i, e) {
                            $(e).select2({
                                data: result.items,
                                dropdownParent: $(e).closest(".modal-body")
                            });
                        });
                    }
                    if (defaultTutorId) {
                        if (selectorId) {
                            $(`#${selectorId}`).val(defaultTutorId).trigger("change");
                        }
                        else {
                            $(".select2-tutors").val(defaultTutorId).trigger("change");
                        }
                        defaultTutorId = null;
                    }
                });
            }
        }
    }

    var events = {
        init: function () {
            $("#attendance-modal").on("hidden.bs.modal", function () {
                form.session.reset();
                datatable.problems.destroy();
            });

            $("#history-modal").on("hidden.bs.modal", function () {
                datatable.history.destroy();
            });
        }
    };

    var validate = {
        init: function () {
            createForm = $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.add.submit(formElement);
                }
            });

            editForm = $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.edit.submit(formElement);
                }
            });

            problemsForm = $("#problems-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.problems.submit(formElement);
                }
            });
            attendanceForm = $("#attendance-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.session.submit(formElement);
                }
            });
            sendForm = $("#send-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.send.submit(formElement);
                }
            });
            detailForm = $("#attendance-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.session.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#add-modal").on("hidden.bs.modal", function () {
                form.add.reset();
            });
            $("#edit-modal").on("hidden.bs.modal", function () {
                form.edit.reset();
            });
            $("#detail-modal").on("hidden.bs.modal", function () {
                form.load.reset();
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
            datatable.init();
            select2.init();
            validate.init();
            events.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});