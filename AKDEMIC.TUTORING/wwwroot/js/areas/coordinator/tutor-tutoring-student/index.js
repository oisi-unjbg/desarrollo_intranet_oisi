var TutorTutoringStudent = function () {
    var careerId = $("#careerIdDefault").val();
    var tutorId = null;
    var tutorsDatatable = null;
    var tutorTutoringDatatable = null;
    var tutorTutoringForm = null;
    var create = null;
    var isCoordinatorAdmin = $("#isCoordinatorAdmin").val() == 1 ? true: false;

    var optionsAdmin = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [1, 'asc'],
        ajax: {
            url: "/admin/tutores/datatable/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.type = $("#type-filter").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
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
            { title: "Nombre", data: "fullName" },
            { title: "DNI", data: "dni" },
            { title: "Escuela Profesional", data: "career" },
            { title: "Usuario", data: "userName" },
            { title: "Tipo", data: "type" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.userId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-users"></i><span>Tutorados</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [1, 'asc'],
        ajax: {
            url: "/coordinador/tutores/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.type = $("#type-filter").val();
                d.hastutoring = $("#hastutoring-filter").val();
                d.termId = $("#select_term2").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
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
            { title: "Nombre", data: "fullName" },
            { title: "DNI", data: "dni" },
            { title: "Escuela Profesional", data: "career" },
            { title: "Usuario", data: "userName" },
            { title: "Tipo", data: "type" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.userId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-users"></i><span>Tutorados</span></span></button> `;
                    tmp += `<button data-id="${row.userId}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var report = {
        excel: function (tutorId) {
            $.fileDownload(`/coordinador/asignaciones/${tutorId}/tutorados/get/${$("#TermId").val()}/reporte-excel`.proto().parseURL(), {
                httpMethod: 'GET',
                successCallback: function (url) {
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                },
                failCallback: function (responseHtml, url) {
                    toastr.error("No se pudo descargar el archivo", "Error");
                }
            });
        }
    };

    var studentsOptions = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [1, 'asc'],
        ajax: {
            url: "",
            data: function (d) {
                delete d.columns;
            }
        },
        rowCallback: function (row, data, index) {
            if (data.disapproved) {
                //$(row).closest("tr").addClass("m-table__row--warning");
                $(row).closest("tr").css("background-color", "#ffb8226e");
            }
            if (data.risk) {
                //$(row).closest("tr").addClass("m-table__row--danger");
                $(row).closest("tr").css("background-color", "#f4516c9e");
            }
        },
        dom: 'Bfrtip',
        bFilter: false,
        buttons: [
            {
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                action: function (e, dt, node, config) {
                    let tutorId = $("#students-form input[name='TutorId']").val();
                    report.excel(tutorId);
                }
            },
        ],
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.studentPicture)
                        tmp += `<img src="${"/imagenes/" + row.studentPicture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "fullName" },
            { title: "DNI", data: "dni" },
            { title: "Usuario", data: "userName" },
            { title: "Escuela Profesional", data: "studentCareer" },
            { title: "Período de Ingreso", data: "admissionTerm" },
            { title: "Correo", data: "email" },
            { title: "Teléfono", data: "phoneNumber" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.studentId}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (tutorsDatatable === null) {
                if(isCoordinatorAdmin)
                    tutorsDatatable = $(".tutors-datatable").DataTable(optionsAdmin);
                else
                    tutorsDatatable = $(".tutors-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                tutorsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            tutorsDatatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                tutorId = id;
                $("#students-modal").modal("show");
                $("#students-modal input[name='TutorId']").val(id);
            });
            tutorsDatatable.on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El tutor será eliminado permanentemente",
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
                                url: `/coordinador/tutores/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    tutorsDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El tutor ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: errormessage.responseText
                                    });
                                }
                            });
                        });
                    }
                });
            });
        },
        tutoringStudents: {
            init: function (id) {
                studentsOptions.ajax.url = `/coordinador/asignaciones/${id}/tutorados/get/${$("#TermId").val()}`.proto().parseURL();
                if (tutorTutoringDatatable != null) {
                    tutorTutoringDatatable.destroy();
                }
                tutorTutoringDatatable = $(".students-datatable").DataTable(studentsOptions);
                this.initEvents();
            },
            reload: function () {
                tutorTutoringDatatable.ajax.reload();
            },
            destroy: function () {
                tutorTutoringDatatable.destroy();
                $(".students-datatable").empty();
                tutorTutoringDatatable = null;
            },
            initEvents: function () {
                tutorTutoringDatatable.on("click", ".btn-delete", function () {
                    var studentId = $(this).data("id");
                    var termId = $("#TermId").val();
                    swal({
                        title: "¿Está seguro?",
                        text: "El tutorado será retirado de la asignación con el tutor",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, retirarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: `/coordinador/asignaciones/${tutorId}/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        tutoringStudentId: studentId,
                                        term: termId
                                    },
                                    success: function (result) {
                                        tutorTutoringDatatable.ajax.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La asignación del tutorado ha sido retirada con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                        form.reset.students();
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: errormessage.responseText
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
        create: {
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $("#create-existing-form").find(".btn-submit").addLoader();
                $("#create-existing-form").attr("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: "/coordinador/asignaciones/crear/post".proto().parseURL()
                })
                    .always(function () {
                        $("#create-existing-form").find(".btn-submit").removeLoader();
                        $("#create-existing-form select").attr("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task,
                            _app.constants.toastr.title.success);
                        $("#addModal").modal("hide");
                        tutorsDatatable.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            }
        },
        submit: {
            students: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/coordinador/asignaciones/${tutorId}/asignar/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        tutorTutoringDatatable.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#students-msg-txt").html(e.responseText);
                        else $("#students-msg-txt").html(_app.constants.ajax.message.error);
                        $("#students-msg").removeClass("m--hide").show();
                    });
            }
        },
        reset: {
            tutors: function (){
                create.resetForm();
                $("#createAlert").addClass("m--hide").hide();
                $("#CareerId").prop("selectedIndex", 0).trigger("change");
                $("#TeacherId").prop("selectedIndex", -1).trigger("change");
                $("#CareerId").prop("disabled", true);

                $("#TeacherId").val("").trigger("change");
                $("#student-div").hide();
                $("#teacher-div").show();
                $("#career-div").hide();
                $("#academicDepartment-div").show();
                $(".select2-teachers").prop('required', true);
                $(".select2-students").prop('required', true);
            },
            students: function () {
                $(".select2-tutoring-students").val(null).trigger("change");
                select2.tutoringStudents.init();
            }
        }
    };

    var select2 = {
        init: function () {
            this.careers.init();
            this.term.init();
            this.condition.init();
            this.type.init();
            this.academicyear.init();
            this.academicDepartments.init();
            this.students.init();
            this.tutoringStudents.init();
        },
        careers: {
            init: function () {
                $("#CareerId").select2();
            }
        },
        teachers: {
            init: function (id) {
                $(".select2-teachers").select2({
                    ajax: {
                        data: function (params) {
                            var data = {
                                search: params.term || params.q || "",
                                query: params.q || params.term || "",
                                type: params._type,
                                page: params.page || 1
                            };
                            return data;
                        },
                        delay: 250,
                        type: "GET",
                        url: `/api/profesores/departamento-academico/${id}/select2/get`.proto().parseURL()
                    },
                    placeholder: "Profesor",
                    dropdownParent: $("#addModal"),
                    processResults: function (data, params) {
                        var result = {
                            results: data.items
                        };
                        return result;
                    }
                });
            }
        },
        students: {
            init: function () {
                $(".select2-students").select2({
                    ajax: {
                        data: function (params) {
                            var data = {
                                search: params.term || params.q || "",
                                query: params.q || params.term || "",
                                type: params._type,
                                page: params.page || 1
                            };
                            return data;
                        },
                        delay: 250,
                        type: "GET",
                        url: `/api/alumnos/carreras/${careerId}/select2/get`.proto().parseURL()
                    },
                    placeholder: "Alumno",
                    dropdownParent: $("#addModal"),
                    processResults: function (data, params) {
                        var result = {
                            results: data.items
                        };
                        return result;
                    }
                });


            }
        },
        academicDepartments: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/departamento-academico/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-academicDepartment").select2({
                        data: result.items,
                        dropdownParent: $("#addModal")
                    });
                });
            },
            events: function () {
                $(".select2-academicDepartment").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por codigo , estamos inicializando
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    //Si estado es falso , cambio por UI
                    let id = $(this).val();
                    select2.teachers.init(id);
                });
            }
        },
        academicyear: {
            init: function () {
                $("#select_academicyear").select2();
            },
            clear() {
                $("#select_academicyear").empty();
                $("#select_academicyear").html(`<option value="-99" selected>Todos</option>`);
            },
            load: function () {
                $.ajax({
                    url: `/coordinador/asignaciones/semestre/get`.proto().parseURL(),
                    data: {
                        tutorId: tutorId
                    }
                }).done(function (data) {
                    select2.academicyear.clear();
                    $("#select_academicyear").select2({
                        data: data.items,
                    });

                });
            }
        },
        condition: {
            init: function () {
                $("#select_condition").select2();
            }
        },
        tutoringStudents: {
            init: function () {
                $(".select2-tutoring-students").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        url: `/api/tutorados/no-asignados/getall`.proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                q: params.term, // search term
                                page: params.page,
                                term: $("#TermId").val(),
                                academicYear: $("#select_academicyear").val(),
                                condition: $("#select_condition").val()
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3,
                    dropdownParent: $(".select2-tutoring-students").closest(".modal-body"),
                });
            }
        },
        type: {
            init: function () {
                $("#type-filter").select2();
                this.events();
            },
            events: function () {
                $("#type-filter").on("change", function () {
                    datatable.init();
                });
            }
        },
        term: {
            init: function () {
                this.events();
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#TermId").select2({
                        data: result.items,
                        dropdownParent: $("#students-modal")
                    });
                    if (result.selected !== null) {
                        $("#TermId").val(result.selected).trigger("change", [true]);
                    } 
                });
            },
            events: function () {
                $("#TermId").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por codigo , estamos inicializando
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    //Si estado es falso , cambio por UI
                    datatable.tutoringStudents.init(tutorId);
                });
            }
        },
    };

    var validate = {
        init: function () {
            tutorTutoringForm = $("#students-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.students(formElement);
                }
            });
            create = $("#create-existing-form").validate({
                ignore: ":not(:visible)",
                submitHandler: function (element, e) {
                    e.preventDefault();
                    form.create.submit(element);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#addModal").on("hidden.bs.modal", function () {
                form.reset.tutors();
            });

            $("#addModal").on("shown.bs.modal", function () {
                $("#teacher-div").show();
                $("#student-div").hide();
                $("#career-div").hide();
                $("#academicDepartment-div").show();
                $(".select2-academicDepartment").val(0).trigger("change");
                $(".select2-teachers").prop('required', true);
                $(".select2-students").prop('required', false);
            });

            $("#students-modal").on("hidden.bs.modal", function () {
                form.reset.students();
                datatable.tutoringStudents.destroy();
            });
            $("#students-modal").on("shown.bs.modal", function () {
                select2.academicyear.load();
                datatable.tutoringStudents.init(tutorId);
            });

            $(".select2-teachers").select2({
                placeholder: "Profesor",
                dropdownParent: $("#addModal"),
            });

            $(".select2-teachers").prop('required', true);

            $('input[type=radio][name=Type]').change(function () {
                if (this.value == '1') {
                    $("#teacher-div").show();
                    $("#student-div").hide();
                    $("#career-div").hide();
                    $("#academicDepartment-div").show();
                    $(".select2-teachers").prop('required', true);
                    $(".select2-students").prop('required', false);

                }
                else if (this.value == '2') {
                    $("#teacher-div").hide();
                    $("#student-div").show();
                    $("#career-div").show();
                    $("#academicDepartment-div").hide();
                    $(".select2-teachers").prop('required', false);
                    $(".select2-students").prop('required', true);
                }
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
            select2.init();
            search.init();
            datatable.init();
            validate.init();
            events.init();
        }
    }
}();

$(function () {
    TutorTutoringStudent.init();
});