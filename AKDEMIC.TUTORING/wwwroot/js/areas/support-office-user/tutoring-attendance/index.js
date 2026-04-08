var InitApp = function () {
    var datatable = {
        studentAttendances: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/oficina-apoyo/atenciones/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.termId = $("#term_filter").val();
                        data.careerId = $("#career-filter").val();
                        data.search = $("#search").val().toUpperCase();
                        delete data.columns;
                    }
                },
                pageLength: 25,
                orderable: [],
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
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $(".attendance-datatable").DataTable(this.options);
                    this.events();
                } else {
                    this.object.ajax.reload();
                }
            },
            events: function () {
                $(".attendance-datatable").on("click", ".btn-edit", function () {
                    let id = $(this).data("id");
                    form.edit.load(id);
                });

                $(".attendance-datatable").on("click", ".btn-problems", function () {
                    let id = $(this).data("id");
                    form.problems.show(id);
                });

                $(".attendance-datatable").on("click", ".btn-delete", function () {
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
                                    url: `/oficina-apoyo/atenciones/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        datatable.studentAttendances.reload();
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
            }
        },
        problems: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: ``.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 25,
                orderable: [],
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
                ],
            },
            reload: function (id) {
                this.options.ajax.url = `/oficina-apoyo/atenciones/${id}/problemas/get`.proto().parseURL();
                if (this.object == null) {
                    this.object = $(".problems-datatable").DataTable(this.options);
                    this.events();
                } else {
                    this.object.ajax.reload();
                }
            },
            events: function () {
                $(".problems-datatable").on("click", ".btn-delete", function () {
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
                                    url: `/oficina-apoyo/atenciones/${attendanceId}/problemas/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        problemId: problemId
                                    },
                                    success: function (result) {
                                        datatable.problems.reload(attendanceId);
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
    var select2 = {
        init: function () {
            this.terms.init();
            this.careers.init();
            this.tutoringstudents.init();
            this.categories.init();
            this.supportOffices.init();
            this.tutors.init();
        },
        categories: {
            init: function () {
                $(".select2-categories").select2();
                this.events();
            },
            events: function () {
                $(".select2-categories").on("change", function () {
                    var id = $(this).val();
                    select2.problems.load(id);
                });
            }
        },
        problems: {
            init: function () {
                $("#problems-modal .select2-problems").select2();
            },
            load: function (id) {
                $("#problems-modal .select2-problems").empty();
                $("#problems-modal .select2-problems").prop("disabled", false);
                $("#problems-modal .select2-problems").html(`<option value="0" disabled selected>Seleccione un Problema</option>`);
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
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#term_filter").select2({
                        data: result.items
                    });

                    if (result.selected != null) {
                        $("#term_filter").val(result.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#term_filter").on("change", function () {
                    datatable.studentAttendances.reload();
                });
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $("#career-filter").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#career-filter").on("change", function () {
                    datatable.studentAttendances.reload();
                });
            }
        },
        tutoringstudents: {
            init: function () {
                this.events();
                $("#add-form .select2-tutoring-students").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    dropdownParent: $("#add-modal"),
                    ajax: {
                        url: "/api/tutorados/busqueda/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                $("#edit-form .select2-tutoring-students").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    dropdownParent: $("#edit-modal"),
                    ajax: {
                        url: "/api/tutorados/busqueda/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            },
            events: function () {
                $('#add-form .select2-tutoring-students .select2-results__option').on('keydown', function (e) {
                    if (e.keyCode === 13) {
                        alert('Enter key');
                    }
                });

                $('#add-form .select2-tutoring-students').on('change', function (e) {
                    var studentId = $(this).val();
                    select2.tutors.load(studentId);
                });

                $('#edit-form .select2-tutoring-students .select2-results__option').on('keydown', function (e) {
                    if (e.keyCode === 13) {
                        alert('Enter key');
                    }
                });

                $('#edit-form .select2-tutoring-students').on('change', function (e) {
                    var studentId = $(this).val();
                    select2.tutors.load(studentId);
                });
            }
        },
        tutors: {
            init: function () {
                $("#add-form .select2-tutors").select2();
                $("#edit-form .select2-tutors").select2();
            },
            reset: function () {
                $("#add-form .select2-tutors").empty();
                $("#add-form .select2-tutors").html('<option value="0" disabled selected>Seleccione un Tutor</option>');

                $("#edit-form .select2-tutors").empty();
                $("#edit-form .select2-tutors").html('<option value="0" disabled selected>Seleccione un Tutor</option>');
            },
            load: function (studentId) {
                this.reset();
                $.ajax({
                    url: `/api/tutorados/${studentId}/tutores/get`.proto().parseURL()
                }).done(function (result) {

                    $("#add-form .select2-tutors").select2({
                        data: result.items,
                        dropdownParent: $("#add-modal")
                    });


                    $("#edit-form .select2-tutors").select2({
                        data: result.items,
                        dropdownParent: $("#edit-modal")
                    });
                });
            },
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
                        datatable.studentAttendances.reload();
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
                $("#add-form .select2-tutoring-students").empty();
                $("#add-form .select2-tutors").empty();
                $("#add-form .select2-tutors").html('<option value="0" disabled selected>Seleccione un Tutor</option>');
                $("#createAlert").addClass("m--hide").hide();
            }
        },
        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/oficina-apoyo/atenciones/${id}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Edit_Id"].value = id;
                        formElements["Edit_Observation"].value = result.observation;
                        $("#Edit_TutoringStudentId").html(`<option value="${result.studentId}"selected>${result.student}</option>`);
                        $("#Edit_TutorId").html(`<option value="${result.tutorId}"selected>${result.tutor}</option>`);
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
                        datatable.studentAttendances.reload();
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
                    datatable.problems.reload(id);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/oficina-apoyo/atenciones/${$("#TutoringAttendanceId").val()}/problemas/crear/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.problems.reload($("#TutoringAttendanceId").val());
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
                    url: `/oficina-apoyo/atenciones/${id}/referido/get`.proto().parseURL()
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
                    url: `/oficina-apoyo/atenciones/${$("#TutoringAttendanceId").val()}/referido/post`.proto().parseURL()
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
                datatable.studentAttendances.reload();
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
    InitApp.init();
});