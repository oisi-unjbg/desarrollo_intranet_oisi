var TutoringAttendance = function () {

    var attendanceDatatable = null;
    var problemsDatatable = null;
    var createForm = null;
    var editForm = null;
    var problemsForm = null;
    var defaultTutorId = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        searching: false,
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'Descargar Excel',
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/tutoria/atenciones/get-excel`.proto().parseURL(),
                        {
                            httpMethod: 'GET',
                            data: {
                                termId: $("#term_filter").val(),
                                careerId: $("#career-filter").val(),
                                search: $("#search").val().toUpperCase(),
                            },
                            successCallback: function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            }
                        }
                    ).done(function () {
                        //toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    })
                        .fail(function () {
                            toastr.error("Error al descargar el archivo", "Error");
                        })
                        .always(function () {
                            $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                        });
                }
            },
        ],
        ajax: {
            url: "/tutoria/atenciones/get".proto().parseURL(),
            data: function (d) {
                d.termId = $("#term_filter").val();
                d.careerId = $("#career-filter").val();
                d.search = $("#search").val().toUpperCase();
                delete d.columns;
            }
        },
        columns: [
            { title: "Nombre", data: "tutoringStudent.student.user.fullName" },
            { title: "DNI", data: "tutoringStudent.student.user.dni" },
            { title: "Usuario", data: "tutoringStudent.student.user.userName" },
            { title: "Escuela Profesional", data: "tutoringStudent.student.career.name" },
            { title: "Ciclo", data: "tutoringStudent.student.currentAcademicYear" },
            { title: "Fecha", data: "parsedCreatedAt" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-problems">`;
                    tmp += `<span><i class="la la-list"></i><span>Problemas</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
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

    var datatable = {
        init: function () {
            if (attendanceDatatable === null) {
                attendanceDatatable = $(".attendance-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                attendanceDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            attendanceDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });

            attendanceDatatable.on("click", ".btn-problems", function () {
                let id = $(this).data("id");
                form.problems.show(id);
            });

            attendanceDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La atención será eliminada permanentemente",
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
                                url: `/tutoria/atenciones/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    attendanceDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La atención ha sido eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar la atención"
                                    });
                                }
                            });
                        });
                    }
                });
            });
        },
        problems: {
            init: function (id) {
                options2.ajax.url = `/tutoria/atenciones/${id}/problemas/get`.proto().parseURL();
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
                    var attendanceId = $("#problems-form input[name='TutoringAttendanceId']").val();
                    var problemId = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El problema será eliminado de la atención de tutoría",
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
                                    url: `/tutoria/atenciones/${attendanceId}/problemas/eliminar/post`.proto().parseURL(),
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
                $("#problems-modal input[name='TutoringAttendanceId']").val(id);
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
                    url: `/tutoria/atenciones/${$("#TutoringAttendanceId").val()}/problemas/crear/post`.proto().parseURL()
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
                let saveId = $("#TutoringAttendanceId").val();
                problemsForm.resetForm();
                $("#problems-msg").addClass("m--hide").hide();
                $("#TutoringAttendanceId").val(saveId).trigger("change");
                $(".select2-categories").prop("selectedIndex", 0).trigger("change");
            }
        },
        send: {
            show: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/tutoria/atenciones/${id}/referido/get`.proto().parseURL()
                }).always(function () {
                    mApp.unblockPage();
                }).done(function (result) {
                    $("#TutoringAttendanceId").val(id);
                    $("#SupportOfficeId").val(result.supportOfficeId).trigger("change");
                    //$("#send-modal").modal("show");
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
                    url: `/tutoria/atenciones/${$("#TutoringAttendanceId").val()}/referido/post`.proto().parseURL()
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
                let saveId = $("#TutoringAttendanceId").val();
                $("#send-msg").addClass("m--hide").hide();
                $("#TutoringAttendanceId").val(saveId).trigger("change");
            }
        }
    };

    var select2 = {
        init: function () {
            this.tutoringStudents.init();
            this.categories.init();
            this.supportOffices.init();
            this.terms.init();
            this.careers.init();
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
                    });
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
                        dropdownParent: $("#problems-modal .modal-body")
                    });
                });
            }
        },
        supportOffices: {
            init: function () {
                $.ajax({
                    url: "/tutorias/oficionas-de-apoyo/get".proto().parseURL()
                }).done(function (result) {
                    $("#SupportOfficeId").select2({
                        data: result.items,
                        dropdownParent: $("#problems-modal .modal-body")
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

            sendForm = $("#send-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.send.submit(formElement);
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
            events.init();
            validate.init();
            select2.init();
        }
    };
}();

$(function () {
    TutoringAttendance.init();
});