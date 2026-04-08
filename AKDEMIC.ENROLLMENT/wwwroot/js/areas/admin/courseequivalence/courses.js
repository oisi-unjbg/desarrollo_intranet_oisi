var EquivalenceTable = function () {
    var datatable = {
        courses: {
            object: null,
            optionsNew: {
                ajax: {
                    url: `/admin/equivalencia/cursos/get/${$("#CurriculumId").val()}`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        //delete data.columns;
                        data.programId = $(".select2-programs").val();
                    }
                },
                serverSide: false,
                orderable: false,
                //paging: false,
                columns: [
                    {
                        data: null,
                        title: "Ciclo",
                        width: "50px",
                        render: function (data) {
                            if (data.duplicated) return "";
                            return data.academicYear;
                        }
                    },
                    {
                        data: null,
                        title: "Cod.",
                        render: function (data) {
                            if (data.duplicated) {
                                return "";
                            }
                            return data.code;
                        }
                    },
                    {
                        data: null,
                        title: "Curso",
                        render: function (data) {
                            if (data.duplicated) {
                                return "";
                            }
                            return data.name;
                        }
                    },
                    {
                        data: null,
                        title: "Programa Academico",
                        render: function (data) {
                            if (data.duplicated) {
                                return "";
                            }
                            return data.academicProgram;
                        }
                    },
                    {
                        data: null,
                        title: " ",
                        className: "text-center",
                        render: function (data) {
                            if (data.duplicated) {
                                return "";
                            }
                            return '<button data-id="' + data.id + '" class="btn btn-info btn-sm m-btn m-btn--icon equivalence"><span><i class="la la-plus"></i><span> Equivalencia </span></span></button>';
                        }
                    },
                    {
                        data: "oldCode",
                        title: "Cod."
                    },
                    {
                        data: null,
                        title: "Curso",
                        render: function (data) {

                            if (data.replace) {
                                return data.oldName + `<span class="m--font-danger"> (RE)</span>`;
                            }

                            return data.oldName;
                        }
                    },
                    {
                        data: null,
                        title: "Ciclo",
                        width: "50px",
                        render: function (data) {
                            if (data.oldAcademicYear === -1) return " ";
                            else return data.oldAcademicYear;
                        }
                    },
                    {
                        data: null,
                        title: " ",
                        width: "50px",
                        className: "text-center",
                        render: function (data) {
                            if (data.oldAcademicYear == -1) return " ";
                            else return '<button data-id="' + data.equivalenceId + '" class="btn btn-sm btn-danger m-btn m-btn--icon m-btn--icon-only delete"><i class="la la-trash"></i></button>';
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Generar Reporte PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            window.open(`/admin/equivalencia/cursos/get/${$("#CurriculumId").val()}/pdf?programId=${$(".select2-programs").val()}`.proto().parseURL());
                            $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                        }
                    }
                ]
            },
            optionsNoNew: {
                orderable: false,
                pagination: false,
                ajax: {
                    url: `/admin/equivalencia/cursos/get/${$("#CurriculumId").val()}`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.programId = $(".select2-programs").val();
                    }
                },
                columns: [
                    {
                        data: null,
                        title: "Cod.",
                        render: function (data) {
                            if (data.duplicated) {
                                return "";
                            }
                            return data.code;
                        }
                    },
                    {
                        data: null,
                        title: "Curso",
                        render: function (data) {
                            if (data.duplicated) {
                                return "";
                            }
                            return data.name;
                        }
                    },
                    {
                        data: null,
                        title: "Ciclo",
                        width: "50px",
                        render: function (data) {
                            if (data.duplicated) {
                                return "";
                            }
                            return data.academicYear;
                        }
                    },
                    {
                        data: "oldCode",
                        title: "Cod."
                    },
                    {
                        data: "oldName",
                        title: "Curso"
                    },
                    {
                        data: null,
                        title: "Ciclo",
                        width: "50px",
                        render: function (row) {
                            if (row.oldAcademicYear === -1) return " ";
                            else return row.oldAcademicYear;
                        }
                    }
                ]
            },
            init: function () {
                if ($("#NewCurriculumIsNew").val() === "True" || $("#ActiveCurriculum").val() === "True") {
                    this.object = $("#course-datatable").DataTable(this.optionsNew);

                    this.object
                        .on("click", ".equivalence", function () {
                            $("#AcademicYearCourseId").val($(this).data("id"));

                            $("#equivalence_modal").modal("show");
                        })
                        .on("click", ".delete", function () {
                            var id = $(this).data("id");
                            deleteConfirmation(id);
                        });
                } else {
                    this.object = $("#course-datatable").DataTable(this.optionsNoNew);
                }
            },
            reload: function () {
                this.object.ajax.reload(null, false);
            }
        }
    };

    var select = {
        academicProgram: {
            init: function () {
                $.ajax({
                    url: `/admin/equivalencia/cursos/${$("#CurriculumId").val()}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {

                    $(".select2-programs").empty();

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $(".select2-programs").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        disabled: false
                    });

                    select.academicProgram.events();

                });
            },
            events: function () {
                $(".select2-programs").on("change", function () {
                    datatable.courses.reload();
                });
            }
        },
        curriculums: {
            init: function () {
                $.ajax({
                    url: `/admin/equivalencia/cursos/${$("#CurriculumId").val()}/planes-anteriores/get`.proto().parseURL()
                }).done(function (data) {

                    $(".select2-curriculums").empty();

                    $(".select2-curriculums").select2({
                        placeholder: "Seleccione un plan",
                        data: data.items,
                        disabled: false
                    });
                });
            }
        },
    };


    var deleteConfirmation = function (id) {
        swal({
            title: "¿Está seguro?",
            text: "Se removera la equivalencia de curso",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Si, removerla",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar"
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    url: "/admin/equivalencia/cursos/eliminar".proto().parseURL(),
                    type: "POST",
                    data: {
                        id: id
                    },
                    success: function () {
                        datatable.courses.reload();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }
                });
            }
        });
    }

    return {
        init: function () {
            datatable.courses.init();
            select.academicProgram.init();
            select.curriculums.init();
        },
        reload: function () {
            datatable.courses.reload();
        }
    };
}();

var EquivalenceForm = function () {
    var form;
    var select2Initializer = function () {
        $.ajax({
            url: ("/admin/equivalencia/cursos/prev/get/" + $("#CurriculumId").val()).proto().parseURL()
        }).done(function (data) {
            console.log(data);
            $("#OldAcademicYearCourseId").select2({
                placeholder: "Seleccione un curso",
                dropdownParent: $("#equivalence_modal"),
                data: data.items
            });
        });
    }

    var formInitializer = function () {
        form = $("#create-form").validate({
            submitHandler: function (e) {
                $(".btn-submit").addLoader();

                $.ajax({
                    url: $(e).attr("action"),
                    type: "POST",
                    data: $(e).serialize()
                }).done(function () {
                    $("#equivalence_modal").modal("hide");
                    EquivalenceTable.reload();

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (error) {
                    if (error.responseText !== null && error.responseText !== "") $("#create_msg_txt").html(error.responseText);
                    else $("#create_msg_txt").html(_app.constants.toastr.message.error.task);

                    $("#create_msg").removeClass("m--hide").show();
                }).always(function () {
                    $(".btn-submit").removeLoader();
                });
            }
        });

        $("#equivalence_modal").on("hidden.bs.modal", function () {
            $("#create_msg").addClass("m--hide");
            form.resetForm();
            $("#OldAcademicYearCourseId").val(null).trigger("change");
        });
    }

    return {
        init: function () {
            select2Initializer();
            formInitializer();
        }
    }
}();

var ActivateCurriculumForm = function () {

    return {
        init: function () {
            $("#submit_form_activatecurriculum").click(function () {
                Swal.fire({
                    title: '¿Desea continuar?',
                    text: "Al activar la malla, todas las demás se desactivarán.",
                    type: 'info',
                    showCancelButton: true,
                    confirmButtonText: 'Continuar !',
                    cancelButtonText: 'No !'
                }).then((result) => {
                    if (result.value) {
                        $("#form_activatecurriculum").submit();
                    }
                });
            });
        }
    };
}();

var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/equivalencia/alumnos/get/${$("#CurriculumId").val()}`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                order: [[1, "asc"]],
                pageLength: 25,
                columns: [
                    {
                        data: "code"
                    },
                    {
                        data: "name"
                    },
                    {
                        data: "academicYear"
                    },
                    {
                        data: "curriculum"
                    },
                    {
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section"><button type="button" data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title=""><i class="la la-plus"></i> Procesar</button></div>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#students_table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $('#students_table').on('click', '.btn-detail', function (e) {
                    var student = $(this).data("id");

                    form.create.show(student);
                    //swal({
                    //    title: "Procesar estudiante",
                    //    text: "Se procesará el estudiante seleccionado y se convalidarán los cursos. Una vez convalidado el plan de estudios del estudiante pasará a ser el activo.",
                    //    type: "warning",
                    //    showCancelButton: true,
                    //    confirmButtonText: "Procesar",
                    //    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                    //    cancelButtonText: "Cancelar",
                    //    showLoaderOnConfirm: true,
                    //    preConfirm: () => {
                    //        return new Promise((resolve) => {

                    //            $(".btn-submit").addLoader();
                    //            $("#customFile").prop("disabled", true);
                    //            //mApp.block("#upload_modal .modal-content", {})
                    //            //var formData = new FormData($(e)[0]);

                    //            $.ajax({
                    //                url: `/admin/equivalencia/alumnos/procesar`.proto().parseURL(),
                    //                type: "POST",
                    //                data: {
                    //                    id: student
                    //                }
                    //            }).done(function () {
                    //                swal({
                    //                    title: "Proceso satisfactorio",
                    //                    text: "Se han convalidado los cursos satisfactoriamente y se actualizó el plan de estudios.",
                    //                    type: "success",
                    //                    confirmButtonText: "Entendido"
                    //                });
                    //                //toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    //            }).fail(function (error) {
                    //                //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);

                    //                if (e.responseText !== null && e.responseText !== "")
                    //                    swal({
                    //                        title: "Proceso fallido",
                    //                        text: e.responseText,
                    //                        type: "error",
                    //                        confirmButtonText: "Entendido"
                    //                    });
                    //                else {
                    //                    swal.close();
                    //                    toastr.error(_app.constants.toastr.message.error.task, "Error");
                    //                }
                    //            }).always(function () {
                    //                $(".btn-submit").removeLoader();
                    //                $("#customFile").prop("disabled", false);

                    //                //mApp.unblock("#upload_modal .modal-content", {})

                    //                $("#upload_modal").modal("hide");

                    //                $("#fileLabel").html("Buscar archivo...");
                    //                $("#uploadForm").resetForm();

                    //            });
                    //        });
                    //    },
                    //    allowOutsideClick: () => !swal.isLoading()
                    //});
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                console.log("Buscando");
                datatable.students.reload();
            });
        }
    }

    var createForm = null;

    var form = {
        create: {
            show: function (student) {
                $("#process_modal").modal("show");
                $("#process_modal").one("hidden.bs.modal", function () {
                    form.create.reset();
                });

                $("#studentId").val(student);
            },
            submit: function (formElement) {

                mApp.block("#process_modal .modal-content");

                var formData = new FormData($(formElement)[0]);

                $.ajax({
                    url: $(formElement).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#process_modal").modal("hide");
                        datatable.students.reload();
                        form.create.reset();

                    })
                    .fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#proccess-msg-txt").html(error.responseText);
                        else $("#proccess-msg-txt").html(_app.constants.toastr.message.error.task);

                        $("#proccess-msg").removeClass("m--hide").show();
                    })
                    .always(function () {
                        mApp.unblock("#process_modal .modal-content");
                    });
            },
            reset: function () {
                createForm.resetForm();
                $("#proccess-msg").addClass("m--hide").hide();
                $("#fileLabel").text("Buscar archivo...")
            }
        }
    };

    var validate = {
        init: function () {
            createForm = $("#create-process-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.create.submit(formElement);
                }
            });
        }
    };
    return {
        init: function () {
            search.init();
            if ($("#NewCurriculumIsNew").val() === "True" || $("#ActiveCurriculum").val() === "True") {
                datatable.students.init();
            }
            validate.init();
        }
    };
}();

$(function () {
    EquivalenceTable.init();
    EquivalenceForm.init();
    ActivateCurriculumForm.init();
    //StudentsForm.init();
    InitApp.init();
});