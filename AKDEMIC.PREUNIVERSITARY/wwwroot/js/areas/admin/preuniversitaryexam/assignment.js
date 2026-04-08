var assignment = function () {

    var ExamId = $("#Id").val();

    var datatable = {
        classroom: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/gestion-examanes/aulas/get-datatable",
                    data: function (data) {
                        data.preuniversitaryExamId = ExamId;
                    }
                },
                columns: [
                    {
                        data: "classroom",
                        title: "Aula",
                    },
                    {
                        data: "vacancies",
                        title: "Vacantes",
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button title="Editar" data-object="${data.proto().encode()}" type="button" class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<button title="Eliminar" data-id="${data.id}" type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#classroom_datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.classroom.edit.show(data);
                    })
                },
                onDelete: function () {
                    $("#classroom_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        url: "/admin/gestion-examanes/aulas/eliminar".proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (e) {
                                            datatable.classroom.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado con éxito.",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.classroom.object.ajax.reload();
            },
            init: function () {
                datatable.classroom.object = $("#classroom_datatable").DataTable(datatable.classroom.options);
                datatable.classroom.events.init();
            }
        },
        teacher: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/gestion-examanes/docentes/get-datatable",
                    data: function (data) {
                        data.preuniversitaryExamId = ExamId;
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title: "Usuario",
                    },
                    {
                        data: "fullName",
                        title: "Nombre Completo",
                    },
                    {
                        data: "classroom",
                        title: "Aula",
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button title="Eliminar" data-id="${data.id}" type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onDelete: function () {
                    $("#teacher_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        url: "/admin/gestion-examanes/docentes/eliminar".proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (e) {
                                            datatable.teacher.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado con éxito.",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.teacher.object.ajax.reload();
            },
            init: function () {
                datatable.teacher.object = $("#teacher_datatable").DataTable(datatable.teacher.options);
                datatable.teacher.events.init();
            }
        },
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/gestion-examanes/postulantes/get-datatable",
                    data: function (data) {
                        data.preuniversitaryExamId = ExamId;
                    }
                },
                columns: [
                    {
                        data: "fullName",
                        title: "Nombre Completo",
                    },
                    {
                        data: "document",
                        title: "Documento",
                    },
                    {
                        data: "classroom",
                        title: "Aula",
                    }
                ]
            },
            reload: function () {
                datatable.postulants.object.ajax.reload();
            },
            init: function () {
                datatable.postulants.object = $("#postulants_datatable").DataTable(datatable.postulants.options);

            }
        },
        init: function () {
            datatable.classroom.init();
            datatable.teacher.init();
            datatable.postulants.init();
        }
    };

    var modal = {
        classroom: {
            object: $("#classroom_modal"),
            form: {
                object: $("#classroom_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        formData.append("PreuniversitaryExamId", ExamId);

                        modal.classroom.object.find(":input").attr("disabled", true);

                        var message = $("#classroom_form").data("message");

                        $.ajax({
                            url: $("#classroom_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.classroom.object.modal("hide");
                                datatable.classroom.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: message,
                                    confirmButtonText: "Excelente"
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.classroom.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    $("#add_classroom").on("click", function () {
                        modal.classroom.object.find(".modal-title").text("Agregar Aula");
                        $("#classroom_form").attr("action", "/admin/gestion-examanes/aulas/agregar");
                        $("#classroom_form").attr("data-message", "Registro agregado con éxito");
                        modal.classroom.object.modal("show");
                    })
                },
                init: function () {
                    this.show();
                }
            },
            edit: {
                show: function (data) {
                    modal.classroom.object.find(".modal-title").text("Editar Aula");
                    $("#classroom_form").attr("action", "/admin/gestion-examanes/aulas/editar");
                    $("#classroom_form").attr("data-message", "Registro actualizado con éxito");

                    modal.classroom.object.find("[name='Id']").val(data.id);
                    modal.classroom.object.find("[name='Vacancies']").val(data.vacancies);

                    if (modal.classroom.object.find("[name='ClassroomId']").find("option[value='" + data.classroomId + "']").length) {
                        modal.classroom.object.find("[name='ClassroomId']").val(data.classroomId).trigger('change');
                    } else {
                        var newOption = new Option(data.classroom, data.classroomId, true, true);
                        modal.classroom.object.find("[name='ClassroomId']").append(newOption).trigger('change');
                    }

                    modal.classroom.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.classroom.object.on('hidden.bs.modal', function (e) {
                        modal.classroom.form.object.resetForm();
                        modal.classroom.object.find("[name='ClassroomId']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.classroom.add.init();
                modal.classroom.events.init();
            }
        },
        teacher: {
            object: $("#teacher_modal"),
            form: {
                object: $("#teacher_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        formData.append("PreuniversitaryExamId", ExamId);

                        modal.teacher.object.find(":input").attr("disabled", true);

                        var message = $("#teacher_form").data("message");

                        $.ajax({
                            url: $("#teacher_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.teacher.object.modal("hide");
                                datatable.teacher.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: message,
                                    confirmButtonText: "Excelente"
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.teacher.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    $("#add_teacher").on("click", function () {
                        modal.teacher.object.find(".modal-title").text("Agregar Supervisores");
                        $("#teacher_form").attr("action", "/admin/gestion-examanes/docentes/agregar");
                        $("#teacher_form").attr("data-message", "Registro agregado con éxito");
                        modal.teacher.object.modal("show");
                    })
                },
                init: function () {
                    this.show();
                }
            },
            events: {
                onHidden: function () {
                    modal.teacher.object.on('hidden.bs.modal', function (e) {
                        modal.teacher.form.object.resetForm();
                        modal.teacher.object.find("[name='UserId']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.teacher.add.init();
                modal.teacher.events.init();
            }
        },
        init: function () {
            modal.classroom.init();
            modal.teacher.init();
        }
    };

    var select = {
        classroom: {
            init: function () {
                modal.classroom.object.find("[name='ClassroomId']").select2({
                    ajax: {
                        url: "/select2/aulas/v2",
                        delay: 300
                    },
                    dropdownParent: modal.classroom.object,
                    placeholder: 'Seleccione aula',
                    allowClear: true
                })
            }
        },
        teachers: {
            init: function () {
                $.ajax({
                    url: "/select2/profesores-preuniversitarios",
                    type: "GET"
                })
                    .done(function (e) {
                        console.log(e);
                        modal.teacher.object.find("[name='UsersId']").select2({
                            data: e.items,
                            placeholder: "Seleccionar supervisores"
                        });
                    })


            }
        },
        init: function () {
            select.classroom.init();
            select.teachers.init();
        }
    }

    var events = {
        onAssignTeachers: function () {
            $(".btn-asign-teachers").on("click", function () {
                $(".btn-asign-teachers").addLoader();
                $.ajax({
                    url: "/admin/gestion-examanes/docentes/asignar-docentes-aleatoriamente",
                    type: "POST",
                    data: {
                        preuniversitaryExamId: ExamId
                    },
                })
                    .done(function () {
                        toastr.success("Supervisores asignados con éxito", "Hecho");
                        datatable.teacher.reload();
                    })
                    .fail(function (e) {
                        toastr.error(e.responseText, "Error");
                    })
                    .always(function () {
                        $(".btn-asign-teachers").removeLoader();
                    })
            })

        },
        onAssignPostulants: function () {
            $(".btn-asign-postulants").on("click", function () {
                $(".btn-asign-postulants").addLoader();
                $.ajax({
                    url: "/admin/gestion-examanes/postulantes/asignar-postulantes-aulas-aleatoriamente",
                    type: "POST",
                    data: {
                        preuniversitaryExamId: ExamId
                    },
                })
                    .done(function () {
                        toastr.success("Postulantes asignados con éxito", "Hecho");
                        datatable.postulants.reload();
                    })
                    .fail(function (e) {
                        toastr.error(e.responseText, "Error");
                    })
                    .always(function () {
                        $(".btn-asign-postulants").removeLoader();
                    })
            })
        },
        init: function () {
            this.onAssignTeachers();
            this.onAssignPostulants();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    assignment.init();
})
