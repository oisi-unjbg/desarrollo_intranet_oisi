var YearsPortlet = function () {
    var portlet;

    var initPortlet = function () {
        portlet = new mPortlet("m_portlet_years");

        $("#academicProgramModal").on("click", ".btn-filter-this", function () {
            var code = $(this).data("code");
            var _name = $(this).data("name");
            $("#academic_program_data_row").removeClass("d-none");
            $("#span_academic_program_name").text(_name);
            $("#current-program").val(code);
            $("#a_academic_program_download").attr("href",
                `/admin/plan-estudios/ciclos/reporte-pro?curriculumId=${$("#curriculum").val()}&academicProgramCode=${$("#current-program").val()}`);

            portlet.reload();

            $(".btn-show-all").removeClass("d-none");
            $("#academicProgramModal").modal("hide");
        });

        //$(".btn-filter-this").click(function () {
        //    var code = $(this).data("code");
        //    $("#current-program").val(code);
        //    portlet.reload();
        //    //btn-show-all
        //    $(".btn-show-all").removeClass("d-none");
        //    $("#academicProgramModal").modal("hide");
        //});

        $(".btn-show-all").click(function () {
            $("#current-program").val(null);
            $("#academic_program_data_row").addClass("d-none");
            $(".btn-show-all").addClass("d-none");
            portlet.reload();
        });

        portlet.on("reload", function (p) {
            mApp.block(p.getSelf(), {
                overlayColor: "#ffffff",
                type: "loader",
                state: "accent",
                opacity: 0.3,
                size: "lg"
            });

            $.ajax({
                type: "GET",
                url: "/admin/plan-estudios/ciclos/get",
                data: {
                    id: $("#curriculum").val(),
                    academicProgramCode: $("#current-program").val()
                },
                success: function (data) {
                    $("#academicyears_container").html(data);

                    $(".m-year-portlet").each(function (i) {
                        new mPortlet($(this).prop("id"));
                    });

                    $(".m-course-portlet").each(function (i) {
                        new mPortlet($(this).prop("id"));
                    });

                    $(".m-scrollable").each(function (i) {
                        //   mApp.initScroller($(this), {});
                    });

                },
                complete: function () {
                    mApp.unblock(portlet.getSelf());
                }
            });
        });

        portlet.reload();
    };

    // Delete Functions
    function deleteCourse(btn) {
        swal({
            title: "¿Está seguro?",
            text: "El curso será retirado del ciclo",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Si, removerlo",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar"
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    url: "/admin/plan-estudios/eliminar/curso",
                    type: "POST",
                    data: {
                        Id: $(btn).data("id")
                    },
                    success: function () {
                        $(btn).closest(".m-portlet").parent().remove();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        InitApp.reload();
                        InitApp.reloadPrograms();
                    },
                    error: function (e) {
                        console.log(e);
                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                    }
                });
            }
        });
    }
    function deleteAcademicYear(btn) {
        swal({
            title: "¿Está seguro?",
            text: "El ciclo y todos los cursos asignados seran eliminados",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Si, removerlo",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    url: "/admin/plan-estudios/eliminar/ciclo",
                    type: "POST",
                    data: {
                        Id: $(btn).data("id")
                    },
                    success: function () {
                        $(btn).closest(".m-portlet").remove();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (errormessage) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }
                });
            }
        });
    }
    function deleteRequisite(btn) {
        swal({
            title: "¿Está seguro?",
            text: "El curso será retirado de los pre-requisitos",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Si, removerlo",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    url: "/admin/plan-estudios/eliminar/prerequisito",
                    type: "POST",
                    data: {
                        Id: $(btn).data("id")
                    },
                    success: function (result) {
                        $(btn).closest(".alert").remove();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        InitApp.reload();
                    },
                    error: function (errormessage) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }
                });
            }
        });
    }

    return {
        init: function () {
            initPortlet();
        },
        reload: function () {
            portlet.reload();
        },
        deleteCourse: function (btn) {
            deleteCourse(btn);
        },
        deleteAcademicYear: function (btn) {
            deleteAcademicYear(btn);
        },
        deleteRequisite: function (btn) {
            deleteRequisite(btn);
        }
    };
}();

var Forms = function () {
    var form = {
        academicyear: {
            object: $("#academicyear-form").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        form.academicyear.ajax.success();
                    }).fail(function (error) {
                        form.academicyear.ajax.fail(error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            ajax: {
                success: function () {
                    $("#addAcademicYear").modal("hide");
                    $("#academicyear_msg").addClass("m--hide");

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    form.reset();
                },
                fail: function (e) {
                    if (e.responseText !== null && e.responseText !== "") $("#academicyear_msg_txt").html(e.responseText);
                    else $("#academicyear_msg_txt").html(_app.constants.ajax.message.error);

                    $("#academicyear_msg").removeClass("m--hide").show();
                }
            },
            reset: function () {
                form.academicyear.object.resetForm();
            }
        },
        requisite: {
            object: $("#requisite-form").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $("#addPreRequisite").modal("hide");
                        $("#requisite_msg").addClass("m--hide");
                        $("#cRequisiteSearch").val(null).trigger("change");
                        $("#cOptionalRequisiteSearch").val(null).trigger("change");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        InitApp.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#requisite_msg_txt").html(error.responseText);
                        else $("#requisite_msg_txt").html(_app.constants.ajax.message.error);

                        $("#requisite_msg").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            ajax: {
                success: function () {
                    $("#addPreRequisite").modal("hide");
                    $("#requisite_msg").addClass("m--hide");
                    $("#cRequisiteSearch").val(null).trigger("change");
                    $("#cOptionalRequisiteSearch").val(null).trigger("change");

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    InitApp.reload();
                },
                fail: function (e) {
                    if (e.responseText !== null && e.responseText !== "") $("#requisite_msg_txt").html(e.responseText);
                    else $("#requisite_msg_txt").html(_app.constants.ajax.message.error);

                    $("#requisite_msg").removeClass("m--hide").show();
                }
            },
            reset: function () {
                form.requisite.object.resetForm();
            }
        },
        editCourse: {
            object: $("#edit-course-form").validate({
                submitHandler: function (formElement, e) {

                    $(".btn-edit-course-submit").addLoader();

                    var formData = new FormData($(formElement)[0]);
                    console.log($("#edit-course-form").find("[name='IsElective']").is(":checked"));
                    formData.delete("IsElective");
                    formData.append("IsElective", $("#edit-course-form").find("[name='IsElective']").is(":checked"));
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        $("#addPreRequisite").modal("hide");
                        $("#requisite_msg").addClass("m--hide");
                        $("#cRequisiteSearch").val(null).trigger("change");
                        $("#cOptionalRequisiteSearch").val(null).trigger("change");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        InitApp.reload();
                        form.editCourse.object.resetForm();
                    }).fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: e.responseText
                        });

                    }).always(function () {
                        $(".btn-edit-course-submit").removeLoader();
                    });
                }
            })
        }
    };

    var events = {
        init: function () {
            events.modal();
        },
        modal: function () {
            $("#addPreRequisite").on("hidden.bs.modal",
                function () {
                    form.requisite.reset();
                    $("#requisite_msg").addClass("m--hide");
                    $("#credits-required-input").val(0);
                    $("#cRequisiteSearch").val(null).trigger("change");
                    $("#cOptionalRequisiteSearch").val(null).trigger("change");
                    $("#certificate-select").val(null).trigger("change");
                    $("#competencie-select").val(null).trigger("change");
                });
        }
    };

    var select = {
        init: function () {
            select.requisite.init();
            select.certificate.init();
        },
        requisite: {
            init: function () {
                $("#cRequisiteSearch").select2({
                    width: "100%",
                    dropdownParent: $("#addPreRequisite"),
                    placeholder: "Buscar un curso",
                    ajax: {
                        delay: 500,
                        url: "/admin/plan-estudios/pre-requisitos/get",
                        dataType: "json",
                        data: function (params) {
                            return {
                                curriculum: $("#curriculum").val(),
                                courseId: $("#text-courseid").val(),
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

                $("#cOptionalRequisiteSearch").select2({
                    width: "100%",
                    dropdownParent: $("#addPreRequisite"),
                    placeholder: "Buscar un curso",
                    ajax: {
                        delay: 500,
                        url: "/admin/plan-estudios/pre-requisitos/get",
                        dataType: "json",
                        data: function (params) {
                            return {
                                curriculum: $("#curriculum").val(),
                                courseId: $("#text-courseid").val(),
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
            }
        },
        certificate: {
            init: function () {
                $.ajax({
                    url: "/certificados-cursos/get"
                }).done(function (data) {

                    $("#certificate-select").select2({
                        dropdownParent: $("#addPreRequisite"),
                        placeholder: "Requisitos adicionales",
                        data: data.items
                    });

                    //if (result.selected) {
                    //    $(".select2-terms").val(result.selected).trigger("change");
                    //}
                });


            }
        }
    };

    return {
        init: function () {
            events.init();
            select.init();
        }
    };
}();

var EditCurriculum = function () {
    var form = {
        object: $("#curriculum-form").validate({
            submitHandler: function (e) {
                $(".btn-submit").addLoader();

                var formData = new FormData($(e)[0]);

                $.ajax({
                    url: $(e).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Entendido",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                }).always(function () {
                    $(".btn-submit").removeLoader();
                });

                return false;
            }
        }),
        reset: function () {
            form.object.resetForm();
        }
    };

    var select = {
        init: function () {
            select.studyRegime.init();

            select.faculty.init();
            select.career.init();
            select.academicProgram.init();
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/v3/get".proto().parseURL()
                }).done(function (data) {
                    $("#faculty").select2({
                        data: data.items,
                        placeholder: "Seleccione una facultad"
                    });

                    $("#faculty").val($("#facultyId").val()).trigger("change");

                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty").on("change",
                    function () {
                        $(this).valid();

                        var facultyId = $("#faculty").val();
                        select.career.load(facultyId);
                    });
            }
        },
        career: {
            init: function () {
                var faculty = $("#facultyId").val();

                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    $("#career").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        disabled: false
                    });

                    $("#career").val($("#careerId").val()).trigger("change");

                    select.career.events();

                });
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    $("#career").empty();

                    $("#career").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        disabled: false
                    });

                    $("#career").trigger("change");

                });
            },
            events: function () {
                $("#career").on("change",
                    function () {
                        $(this).valid();

                        select.academicProgram.load($("#career").val());
                    });
            }
        },
        academicProgram: {
            init: function () {
                var careerId = $("#careerId").val();

                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {

                    $("#academicProgram").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        disabled: false,
                        allowClear: true
                    });

                    $("#edit-course-form").find("[name='AcademicProgramId']").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        disabled: false,
                        allowClear: true
                    });

                    $("#academicProgram").val($("#academicProgramId").val()).trigger("change");

                    select.academicProgram.events();

                });

            },
            load: function (careerId) {
                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {

                    $("#academicProgram").empty();

                    $("#academicProgram").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        //minimumResultsForSearch: -1,
                        disabled: false,
                        allowClear: true
                    });

                    $("#edit-course-form").find("[name='AcademicProgramId']").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        disabled: false,
                        allowClear: true
                    });
                });
            },
            events: function () {
                $("#academicProgram").on("change", function () {
                    $(this).valid();
                });
            }
        },
        studyRegime: {
            init: function () {
                $("#regime").select2({
                    placeholder: "Seleccione un régimen",
                    minimumResultsForSearch: -1
                });
            }
        }
    }

    var datepicker = {
        init: function () {
            $("#ValidityStart").datepicker().on("changeDate", function (e) {
                $("#ValidityEnd").datepicker("setStartDate", e.date);
            });

            $("#ValidityEnd").datepicker().on("changeDate", function (e) {
                $("#ValidityStart").datepicker("setEndDate", e.date);
            });


            $("#CreationResolutionDate").datepicker({
                endDate: "0d"
            });

            $("#AprobeResolutionDate").datepicker({
                endDate: "0d"
            });

            $("#UniversityAssemblyResolutionDate").datepicker({
                endDate: "0d"
            });
        }
    }

    return {
        init: function () {
            select.init();
            datepicker.init();
        },
        resetForm: function () {
            form.reset();
        }
    };
}();

var AddCourseModal = function ()     {

    var form = {
        course: {
            object: $("#course-form").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        form.course.events.success();
                    }).fail(function (error) {
                        form.course.events.fail(error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            events: {
                success: function () {
                    $("#addCourse").modal("hide");
                    $("#course_msg").addClass("m--hide");
                    $("#new_course_msg").addClass("m--hide");
                    $("#cCourseSearch").val(null).trigger("change");

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                    InitApp.reload();
                    InitApp.reloadPrograms();
                },
                fail: function (e) {
                    if (e.responseText !== null && e.responseText !== "") $("#course_msg_txt").html(e.responseText);
                    else $("#course_msg_txt").html(_app.constants.ajax.message.error);

                    $("#course_msg").removeClass("m--hide").show();
                }
            },
            reset: function () {
                form.course.object.resetForm();
            }
        },
        newcourse: {
            object: $("#new-course-form").validate({
                submitHandler: function (e) {
                    var formData = new FormData($(e)[0]);

                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        form.newcourse.events.success();
                    }).fail(function (error) {
                        form.newcourse.events.fail(error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            events: {
                success: function () {
                    $("#addCourse").modal("hide");
                    $("#course_msg").addClass("m--hide");
                    $("#new_course_msg").addClass("m--hide");
                    $("#cCourseSearch").val(null).trigger("change");

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                    InitApp.reload();
                    InitApp.reloadPrograms();
                },
                fail: function (e) {
                    if (e.responseText !== null && e.responseText !== "") $("#new_course_msg_txt").html(e.responseText);
                    else $("#new_course_msg_txt").html(_app.constants.ajax.message.error);

                    $("#new_course_msg").removeClass("m--hide").show();
                }
            },
            reset: function () {
                form.newcourse.object.resetForm();
                $("#course_area").val(null).trigger("change");
                $("#program-container").addClass("m--hide");
                $("#academic_program").rules('remove', "required");
                $("#academic_program").val(null).trigger("change");
            }
        }
    };

    var select = {
        search: {
            init: function () {
                $("#cCourseSearch").select2({
                    width: "100%",
                    dropdownParent: $("#addCourse"),
                    placeholder: "Buscar un curso",
                    ajax: {
                        delay: 500,
                        url: "/admin/plan-estudios/cursos/v2/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                academicProgramId: $("#academicProgram").val(),
                                generalCourses : true,
                                searchValue: params.term,
                                page: params.page || 1
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    //minimumInputLength: 3
                });
            }
        },
        new: {
            init: function () {
                $.ajax({
                    url: "/admin/plan-estudios/tipo-cursos/get".proto().parseURL()
                }).done(function (data) {
                    $("#course_type").select2({
                        data: data.items,
                        placeholder: "Seleccione un tipo",
                        minimumResultsForSearch: -1
                    });

                    $("#edit-course-form").find("[name='TypeId']").select2({
                        data: data.items,
                        placeholder: "Seleccione un tipo",
                        minimumResultsForSearch: -1
                    });
                });

                $.ajax({
                    url: "/areas/get".proto().parseURL()
                }).done(function (data) {
                    $("#course_area").select2({
                        data: data.items,
                        placeholder: "Seleccione un área",
                        minimumResultsForSearch: -1,
                        allowClear: true
                    });

                    $("#edit-course-form").find("[name='AreaId']").select2({
                        data: data.items,
                        placeholder: "Seleccione un área",
                        minimumResultsForSearch: -1,
                        allowClear: true
                    });

                    $("#course_area").on("change", function () {
                        var data = $("#course_area").select2("data")[0];

                        var isSpecialty = data.specialty;

                        //if (isSpecialty) {
                        //  $("#program-container").removeClass("m--hide");
                        //  $('#academic_program').rules('add', { required: true });
                        //} else {
                        //$("#program-container").addClass("m--hide");
                        //$('#academic_program').rules('remove', "required");
                        //
                        //$("#academic_program").val(null).trigger("change");
                        //}
                    });
                });

                $.ajax({
                    url: "/componentes-por-curso".proto().parseURL()
                }).done(function (data) {
                    //if (data) {
                    //    data.unshift({ id: '', text: "Seleccionar componente..." });
                    //}
                    $("#course_component").select2({
                        data: data,
                        placeholder: "Seleccione un componente",
                        minimumResultsForSearch: -1
                    });

                    $("#edit-course-form").find("[name='ComponentId']").select2({
                        data: data,
                        placeholder: "Seleccione un componente",
                        minimumResultsForSearch: -1
                    });
                });
                $("#academic_program").val($("#academicProgram").val());
                //$.ajax({
                //    url: `/carrera/${$("#careerId").val()}/programas-academicos/get`.proto().parseURL()
                //}).done(function (data) {
                //    $("#academic_program").select2({
                //        data: data.items,
                //        placeholder: "Seleccione un programa académico",
                //        minimumResultsForSearch: -1
                //    });
                //});

                $(".m-select2").on("change", function () {
                    $(this).valid();
                });
            }
        },
        init: function () {
            select.search.init();
            select.new.init();
        }
    };

    var events = {
        init: function () {
            $(document).on("click", ".open-add-course", function () {
                var id = $(this).data("id");
                $("#cAcademicYear").val(id);
                $("#cAcademicYear2").val(id);
            });

            $("#addCourse").on("hidden.bs.modal",
                function () {
                    form.course.reset();
                    $("#course_msg").addClass("m--hide");
                    $("#cCourseSearch").val(null).trigger("change");

                    form.newcourse.reset();
                    $("#new_course_msg").addClass("m--hide");
                    $("#course_component").val(null).trigger("change");
                    $("#newcourse_year").val(null).trigger("change");
                });

            let typingTimer;
            const doneTypingInterval = 300;
            $("#new-course-form").find(".course-hours").on("keyup change", (e) => {
                let th = $("#new-course-form").find("[name='TheoreticalHours']").val();
                let ph = $("#new-course-form").find("[name='PracticalHours']").val();

                clearTimeout(typingTimer);
                if (th != "" || ph != "") {
                    typingTimer = setTimeout(() => {
                        let thInt = th != "" ? parseFloat(th) : 0;
                        let phInt = ph != "" ? parseFloat(ph) : 0;

                        let result = (thInt * 1.0) + (phInt / 2.0);
                        $("#new-course-form").find("[name='Credits']").val(result.toFixed(2));
                    }, doneTypingInterval);
                }
            });

            $("#edit-course-form").find(".course-hours").on("keyup change", (e) => {
                let th = $("#edit-course-form").find("[name='TheoreticalHours']").val();
                let ph = $("#edit-course-form").find("[name='PracticalHours']").val();

                clearTimeout(typingTimer);
                if (th != "" || ph != "") {
                    typingTimer = setTimeout(() => {
                        let thInt = th != "" ? parseFloat(th) : 0;
                        let phInt = ph != "" ? parseFloat(ph) : 0;

                        let result = (thInt * 1.0) + (phInt / 2.0);
                        $("#edit-course-form").find("[name='Credits']").val(result.toFixed(2));
                    }, doneTypingInterval);
                }
            });
        }
    };

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

var EditGrades = function () {

    var form = {
        grades: {
            object: $("#grades-form").validate({
                submitHandler: function (e) {
                    $("#grades-form").find("button[type='submit']").addLoader();

                    $.ajax({
                        url: `/admin/plan-estudios/editar-grados/0`,
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $("#grade_modal").modal("hide");
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Datos actualizados satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        })
                    }).fail(function (error) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    }).always(function () {
                        $("#grade_modal").find("button[type='submit']").removeLoader();
                    });
                }
            })
        }
    };

    return {

    }
}();

var EditCompetencies = function () {

    var CurriculumId = $("#Id").val();

    var events = {
        show: function () {
            $(".btn_edit_competencies").on("click", function () {
                var type = $(this).data("type");

                if (type == "1") {
                    $("#competencies_description_modal").find(".modal-title").text("Competencias Generales");
                } else {
                    $("#competencies_description_modal").find(".modal-title").text("Competencias Específicas");
                }

                $("#competencies_description_modal").modal("show");

                mApp.block("#competencies_container", {
                    message : "Cargando competencias..."
                });

                $.ajax({
                    url: `/admin/plan-estudios/obtener-competencias-vista?CurriculumId=${CurriculumId}&type=${type}`,
                    type : "GET"
                })
                    .done(function (e) {
                        $("#competencies_container").html(e);
                    })
            })
        },
        init: function () {
            this.show();
        }
    }

    var form = {
        object: $("#competencies-description-form").validate({
            submitHandler: function (e) {
                var formData = new FormData($(e)[0]);
                $("#competencies-description-form").find(":input").attr("disabled", true);

                formData.append("Id", CurriculumId);

                $.ajax({
                    url: `/admin/plan-estudios/editar-descripcion-competencias`,
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    $("#competencies_description_modal").modal("hide");
                }).fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Entendido",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                }).always(function () {
                    $("#competencies-description-form").find(":input").attr("disabled", false);
                });
            }
        })
    }

    return {
        init: function () {
            events.init();
        }
    }
}();

var InitApp = function () {
    var datatable = {
        courses: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/plan-estudios/${$("#Id").val()}/cursos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.academicProgramId = $("#academicPrograms").val();
                        data.competencieId = $("#competencies_filter").val();
                    }
                },
                serverSide: false,
                columns: [
                    {
                        title: "Ciclo",
                        orderable: false,
                        data: "yearCredits"
                    },
                    {
                        title: "Código",
                        orderable: false,
                        data: "code"
                    },
                    {
                        title: "Curso",
                        orderable: false,
                        data: "course"
                    },
                    {
                        title: "Programa Academico",
                        orderable: false,
                        data: "academicProgram"
                    },
                    {
                        title: "Cred.",
                        orderable: false,
                        data: "credits"
                    },
                    {
                        title: "Competencia",
                        orderable: false,
                        data: "competencie",
                        visible: EnabledCurriculumCompetencie
                    },
                    {
                        title: "Requisitos",
                        orderable: false,
                        data: "requisites"
                    },
                    {
                        title: "Opciones",
                        visible: canEditTable,
                        orderable: false,
                        data: null,
                        render: function (data) {
                            var template = "";

                            if (canEditReq) {
                                template += `<button class="btn btn-info m-btn btn-sm m-btn--icon open-add-requisite" data-id="${data.id}" data-object="${data.proto().encode()}"><span><i class="la la-edit"></i><span> Req. </span></span></button>`;
                            }

                            template += ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            return template;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: "yearCredits"
                },
                columnDefs: [{
                    targets: [0],
                    visible: false
                }],
                paging: false,
                createdRow: function (row, data, dataIndex) {
                    if (data.isElective) {
                        $(row).addClass('m--font-info');
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Plan de Estudios',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Plan de Estudios',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    }


                ]
            },
            init: function () {
                this.object = $("#courses-table").DataTable(this.options);

                $("#courses-table")
                    .on("click", ".open-add-requisite", function () {
                        var id = $(this).data("id");
                        var courseId = $(this).data("course");

                        var object = $(this).data("object");
                        object = object.proto().decode();
                        $("#IsElective").prop("checked", object.isElective);
                        $(".course-name-prerequisites").text(`-`);
                        $(".course-name-prerequisites").text(`${object.code}-${object.course}`);
                        $("#cRequisiteSearch").empty();
                        for (var i = 0; i < object.requisitesIds.length; i++) {
                            var item = object.requisitesIds[i].split("|");
                            var option = new Option(item[1], item[0], true, true);
                            $("#cRequisiteSearch").append(option);
                        }
                        $("#cRequisiteSearch").trigger("change");

                        $("#cOptionalRequisiteSearch").empty();
                        for (var i = 0; i < object.optionalRequisitesIds.length; i++) {
                            var item = object.optionalRequisitesIds[i].split("|");
                            var option = new Option(item[1], item[0], true, true);
                            $("#cOptionalRequisiteSearch").append(option);
                        }
                        $("#cOptionalRequisiteSearch").trigger("change");

                        $("#certificate-select").val(object.certificates).trigger("change");

                        $("#credits-required-input").val(object.requiredCredits);

                        if (object.isExonerable)
                            $('#IsExonerable').prop('checked', true);
                        else $('#IsExonerable').prop('checked', false);

                        $("#cAcademicYearCourse").val(id);
                        $("#text-courseid").val(courseId);

                        if (object.competencieId != null) {

                            if ($('#competencie-select').find("option[value='" + object.competencieId + "']").length) {
                                $('#competencie-select').val(object.competencieId).trigger('change');
                            } else {
                                var newOption = new Option(object.competencie, object.competencieId, true, true);
                                $('#competencie-select').append(newOption).trigger('change');
                            }
                        }

                        $("#addPreRequisite").modal("toggle");


                        //Editar Curso
                        $("#edit-course-form").find(":input").attr("disabled", true);

                        $.ajax({
                            url: `/admin/plan-estudios/get-plan-estudio-curso?academicYerCourseId=${id}`,
                            type: "GET"
                        })
                            .done(function (e) {
                                $("#edit-course-form").find("[name='AcademicYearCourseId']").val(id);
                                $("#edit-course-form").find("[name='ShortCode']").val(e.shortCode);
                                $("#edit-course-form").find("[name='Name']").val(e.name);
                                $("#edit-course-form").find("[name='PracticalHours']").val(e.practicalHours);
                                $("#edit-course-form").find("[name='TheoreticalHours']").val(e.theoreticalHours);
                                $("#edit-course-form").find("[name='SeminarHours']").val(e.seminarHours);
                                $("#edit-course-form").find("[name='VirtualHours']").val(e.virtualHours);
                                $("#edit-course-form").find("[name='Credits']").val(e.credits);
                                $("#edit-course-form").find("[name='RequiredCredits']").val(e.requiredCredits);
                                $("#edit-course-form").find("[name='AcademicYear']").val(e.academicYear).trigger("change");
                                $("#edit-course-form").find("[name='TypeId']").val(e.courseTypeId).trigger("change");
                                $("#edit-course-form").find("[name='IsElective']").prop("checked", e.isElective);
                                $("#edit-course-form").find("[name='AreaId']").val(e.areaId).trigger("change");
                                $("#edit-course-form").find("[name='ComponentId']").val(e.courseComponentId).trigger("change");
                                $("#edit-course-form").find("[name='AcademicProgramId']").val(e.academicProgramId).trigger("change");

                                if (e.anyCourseTerm) {
                                    $("#container_coursedit_alert").removeClass("d-none");
                                } else {
                                    $("#container_coursedit_alert").addClass("d-none");
                                    $("#edit-course-form").find(":input").attr("disabled", false);
                                }
                            })
                    });

                $("#courses-table")
                    .on("click", ".delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El curso será retirado del ciclo",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, removerlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    url: "/admin/plan-estudios/eliminar/curso",
                                    type: "POST",
                                    data: {
                                        Id: id
                                    },
                                    success: function () {
                                        datatable.courses.reload();
                                        datatable.elective.reload();

                                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    },
                                    error: function (e) {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                    }
                                });
                            }
                        });
                    });

                $("#courses-table")
                    .on("click", ".btn-certificates", function () {
                        var id = $(this).data("id");
                        var courseId = $(this).data("course");

                        //text-courseid
                        $("#cAcademicYearCourse").val(id);

                        $("#edit-modal").modal("toggle");

                    });

            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        elective: {
            object: null,
            options: {
                //serverSide: false,
                filter: false,
                lengthChange: false,
                //pageLength: 50,
                //paging: false,
                ajax: {
                    url: `/admin/plan-estudios/${$("#Id").val()}/cursos/electivos/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        title: "Ciclo",
                        data: "year"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "name"
                    },
                    {
                        title: "Cred.",
                        data: "credits"
                    },
                    {
                        title: "Req. 1",
                        data: "requisite1"
                    },
                    {
                        title: "Req. 2",
                        data: "requisite2"
                    },
                    {
                        title: "Req. 3",
                        data: "requisite3"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        visible: canEditTable,
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.elective.object = $("#elective-table").DataTable(datatable.elective.options);

                $("#elective-table")
                    .on("click", ".delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El curso será retirado del ciclo",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Si, removerlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    url: "/admin/plan-estudios/eliminar/curso",
                                    type: "POST",
                                    data: {
                                        Id: id
                                    },
                                    success: function () {
                                        $(`#${id}`).remove();
                                        datatable.courses.reload();
                                        datatable.elective.reload();

                                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    },
                                    error: function (e) {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                    }
                                });
                            }
                        });
                    });
            },
            reload: function () {
                datatable.elective.object.ajax.reload();
            }
        },
        academicPrograms: {
            object: null,
            options: {
                //serverSide: false,
                pageLength: 10,
                ajax: {
                    url: `/admin/plan-estudios/programas-academicos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.id = $("#Id").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Programa Académico",
                        data: "name"
                    },
                    {
                        data: null,
                        title: "-",
                        width: "180px",
                        orderable: false,
                        render: function (a, b, data) {
                            return `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-filter-this" data-code="${data.code}" data-name="${data.name}"><span><i class="la la-pencil"></i>
<span>Filtrar</span></span></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#academicprogram-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        certificates: {
            object: null,
            options: {
                //serverSide: false,
                pageLength: 10,
                ajax: {
                    url: `/admin/plan-estudios/programas-academicos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.id = $("#Id").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Programa Académico",
                        data: "name"
                    },
                    {
                        data: null,
                        title: "-",
                        width: "180px",
                        orderable: false,
                        render: function (a, b, data) {
                            return `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-filter-this" data-code="${data.code}" data-name="${data.name}"><span><i class="la la-pencil"></i>
<span>Filtrar</span></span></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#academicprogram-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        academicYearCredits: {
            object: null,
            options: {
                serverSide: false,
                paging: false,
                ajax: {
                    url: `/admin/plan-estudios/detalle/${$("#Id").val()}/creditos-ciclo/get`.proto().parseURL(),
                    type: "GET",
                    //data: function (data) {
                    //    delete data.columns;
                    //    //data.id = $("#Id").val();
                    //}
                    dataSrc: ""
                },
                columns: [
                    {
                        title: "Ciclo",
                        data: "academicYear",
                        className: "text-center",
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="academicYears[${meta.row}].AcademicYear" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Min. créditos",
                        data: "startCredits",
                        render: function (data, type, full, meta) {
                            var html = `<input class="form-control m-input text-right" name="academicYears[${meta.row}].StartCredits" value="${data}" type="number" min="0" step="0.1"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Max. créditos",
                        data: "endCredits",
                        render: function (data, type, full, meta) {
                            var html = `<input class="form-control m-input text-right" name="academicYears[${meta.row}].EndCredits" value="${data}" type="number" min="0" step="0.1"/>`;
                            return html;
                        }
                    },
                ]
            },
            options2: {
                serverSide: false,
                paging: false,
                ajax: {
                    url: `/admin/plan-estudios/detalle/${$("#Id").val()}/creditos-ciclo/get`.proto().parseURL(),
                    type: "GET",
                    dataSrc: ""
                },
                columns: [
                    {
                        title: "Ciclo",
                        data: "academicYear",
                        className: "text-center",
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="academicYears[${meta.row}].AcademicYear" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Créd. Matrícula",
                        data: "credits",
                        render: function (data, type, full, meta) {
                            var html = `<input class="form-control m-input text-right" name="academicYears[${meta.row}].Credits" value="${data}" type="number" min="0" step="0.1"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Min. créditos",
                        data: "startCredits",
                        render: function (data, type, full, meta) {
                            var html = `<input class="form-control m-input text-right" name="academicYears[${meta.row}].StartCredits" value="${data}" type="number" min="0" step="0.1"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Max. créditos",
                        data: "endCredits",
                        render: function (data, type, full, meta) {
                            var html = `<input class="form-control m-input text-right" name="academicYears[${meta.row}].EndCredits" value="${data}" type="number" min="0" step="0.1"/>`;
                            return html;
                        }
                    },
                ]
            },
            init: function () {
                if (enableCreditsConfiguration)
                    this.object = $("#academicyearcredits-table").DataTable(this.options2);
                else
                    this.object = $("#academicyearcredits-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
    };

    var select2 = {
        init: function () {
            this.academicPrograms.init();
            this.cicle.init();
            this.competencies.init();
        },
        cicle: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/ciclos-romanos/get`.proto().parseURL(),
                }).then(function (data) {
                    $("#course_year").select2({
                        data: data,
                        minimumResultsForSearch: -1,
                    });

                    $("#newcourse_year").select2({
                        data: data,
                        minimumResultsForSearch: -1,
                    });

                    $("#edit-course-form").find("[name='AcademicYear']").select2({
                        data: data,
                        minimumResultsForSearch: -1,
                    })
                });
            }
        },
        academicPrograms: {
            init: function () {
                this.load();
                $("#academicPrograms").on("change", function () {
                    datatable.courses.reload();
                });
                $("#az_academic_program_download").on("click", function () {
                    window.open(`/admin/plan-estudios/ciclos/reporte-pro?curriculumId=${$("#curriculum").val()}&academicProgramId=${$("#academicPrograms").val()}`, '_blank');
                });
            },
            load: function () {
                $.ajax({
                    url: `/programas-academico/get`.proto().parseURL(),
                    data: {
                        curriculumId: $("#curriculum").val(),
                        academicProgramId: $("academicPrograms").val()
                    }
                }).then(function (data) {
                    if (data.items.length <= 1) {
                        $("#filterAcademicProgramContainer").css("display", "none");
                        return;
                    } else {
                        $("#filterAcademicProgramContainer").css("display", "block");
                        $("#academicPrograms").select2({
                            data: data.items
                        });
                    }

                });
            }
        },
        competencies: {
            load: function () {
                $("#GeneralCompetencies").select2({
                    ajax: {
                        delay: 1000,
                        url: `/get-competencias`,
                        data: function (params) {
                            var query = {
                                search: params.term,
                                type: 1,
                                page: params.page || 1
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione competencias"
                });

                $("#SpecificCompetencies").select2({
                    ajax: {
                        delay: 1000,
                        url: `/get-competencias`,
                        data: function (params) {
                            var query = {
                                search: params.term,
                                type: 2,
                                page: params.page || 1
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione competencias"
                });

                $("#competencie-select").select2({
                    ajax: {
                        delay: 1000,
                        url: `/get-competencias`,
                        data: function (params) {
                            var query = {
                                search: params.term,
                                page: params.page || 1,
                                curriculumId: $("#curriculum").val()
                            };
                            return query;
                        }
                    },
                    dropdownParent: $('#addPreRequisite'),
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione competencias"
                });
            },
            getData: function () {
                var curriculumId = $("#curriculum").val();
                $("#GeneralCompetencies").attr("disabled", true);
                $("#SpecificCompetencies").attr("disabled", true);

                var generalOptions = [];
                var specificOptions = [];

                $.ajax({
                    url: `/admin/plan-estudios/get-competencias/${curriculumId}/${1}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $.each(e, function (i, v) {
                            if (!$('#GeneralCompetencies').find("option[value='" + v.id + "']").length) {
                                var option = new Option(v.name, v.id);
                                $("#GeneralCompetencies").append(option);
                            }

                            generalOptions[i] = v.id;
                        });

                        $("#GeneralCompetencies").val(generalOptions).trigger("change");
                        $("#GeneralCompetencies").attr("disabled", false);

                    });

                $.ajax({
                    url: `/admin/plan-estudios/get-competencias/${curriculumId}/${2}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $.each(e, function (i, v) {
                            if (!$('#SpecificCompetencies').find("option[value='" + v.id + "']").length) {
                                var option = new Option(v.name, v.id);
                                $("#SpecificCompetencies").append(option);
                            }

                            generalOptions[i] = v.id;
                        });

                        $("#SpecificCompetencies").val(generalOptions).trigger("change");
                        $("#SpecificCompetencies").attr("disabled", false);
                    });


                $("#competencies_filter").attr("disabled", true);
                $.ajax({
                    url: `/admin/plan-estudios/get-competencias-group/${curriculumId}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#competencies_filter").select2({
                            placeholder: "Seleccionar competencias",
                            data: e
                        });
                        $("#competencies_filter").attr("disabled", false);

                        $("#competencies_filter").on("change", function () {
                            datatable.courses.reload();
                        });
                    });
            },
            init: function () {
                this.getData();
                this.load();
            }
        }
    };

    var form = {
        academicYearCredits: {
            init: function () {
                $("#academicyearcredits-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#academic-year-credits-modal .modal-content");

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#academic-year-credits-modal").modal("hide");
                            $("#academicyearcredits-alert").addClass("m--hide");
                        }).fail(function (e) {
                            if (e.responseText !== null) $("#academicyearcredits-alert-txt").html(e.responseText);
                            else $("#academicyearcredits-alert-txt").html(_app.constants.ajax.message.error);

                            $("#academicyearcredits-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#academic-year-credits-modal .modal-content");
                        });
                    }
                });
            }
        },
    }

    return {
        init: function () {
            select2.init();
            datatable.courses.init();
            datatable.elective.init();
            datatable.academicPrograms.init();

            datatable.academicYearCredits.init();
            form.academicYearCredits.init();
        },
        reload: function () {
            datatable.courses.reload();
            datatable.elective.reload();
            datatable.academicYearCredits.reload();
        },
        reloadPrograms: function () {
            datatable.academicPrograms.reload();
        }
    };
}();

$(function () {
    Forms.init();
    EditCurriculum.init();
    AddCourseModal.init();
    InitApp.init();
    EditCompetencies.init();
});