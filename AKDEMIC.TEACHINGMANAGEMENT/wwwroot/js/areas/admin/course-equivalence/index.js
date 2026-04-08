var index = function () {

    var CurrentCourseId = null;

    var select = {
        career: {
            load: function () {
                $("#modal_courses").find("[name='CareerId']").on("change", function () {
                    var careerId = $(this).val();
                    select.curriculum.load_modal(careerId);
                })

                $("#select_career").on("change", function () {
                    select.curriculum.load($(this).val());
                })

                $.ajax({
                    url: '/carreras/get',
                    type: "GET",
                }).done(function (data) {
                    $("#select_career").select2({
                        data: data.items,
                        placeholder: "Seleccionar escuela profesional",
                        allowClear: true
                    }).val(null).trigger("change");

                    $("#modal_courses").find("[name='CareerId']").select2({
                        data: data.items,
                        placeholder: "Seleccionar escuela profesional",
                        dropdownParent: $('#modal_courses')
                    }).trigger("change");
                })
            },
            init: function () {
                this.load();
            }

        },
        curriculum: {
            load: function (careerId) {
                $("#select_curriculum").empty();
                if (careerId) {
                    $.ajax({
                        url: `/planes2`,
                        type : "GET",
                        data: {
                            careerId : careerId
                        }
                    })
                        .done(function (e) {
                            $("#select_curriculum").select2({
                                data: e,
                                disabled : false,
                                placeholder: "Seleccionar plan de estudio"
                            })  .val(null).trigger("change");
                        })

                } else {
                    $("#select_curriculum").select2({
                        disabled: true,
                        placeholder: "Seleccionar plan de estudios"
                    }).val(null).trigger("change");
                }
               
            },
            load_modal: function (careerId) {

                $("#modal_courses").find("[name='CurriculumId']").empty();

                $.ajax({
                    url: `/planes2?careerId=${careerId}&onlyActive=true`
                })
                    .done(function (data) {

                        $("#modal_courses").find("[name='CurriculumId']").select2({
                            placeholder: "Seleccionar Plan de Estudio",
                            data: data,
                            dropdownParent: $('#modal_courses')
                        }).trigger("change");
                    })
            },
            init: function () {

                $("#modal_courses").find("[name='CurriculumId']").on("change", function () {
                    var curriculumId = $(this).val();
                    select.course.load(curriculumId);
                })

                $("#select_curriculum").on("change", function () {
                    datatable.courses.reload();
                })

            }
        },
        course: {
            load: function (curriculumId) {

                $("#modal_courses").find("[name='EquivalenceCoureId']").empty();

                $.ajax({
                    url: `/cursos-por-planestudio-programa?curriculumId=${curriculumId}`
                })
                    .done(function (data) {

                        $("#modal_courses").find("[name='EquivalenceCoureId']").select2({
                            placeholder: "Seleccionar curso",
                            dropdownParent: $('#modal_courses'),
                            data: data,
                        }).trigger("change");
                    });
            }
        },
        init: function () {
            select.career.init();
            select.curriculum.init();
        }
    }

    var datatable = {
        courses: {
            object : null,
            options: {
                ajax: {
                    url: '/admin/cursos-equivalentes/get-cursos-datatable',
                    type: "GET",
                    data: function (data) {
                        data.careerId = $("#select_career").val();
                        data.search = $("#search").val();
                        data.curriculumId = $("#select_curriculum").val();
                    }
                },
                columns: [
                    {
                        data: 'code',
                        title :'Código'
                    },
                    {
                        data: 'name',
                        title : 'Nombre'   
                    },
                    {
                        title: 'Escuela - Plan',
                        data: null,
                        render: function (row) {
                            var tpm = "<ul>";
                            $.each(row.careerAndCurriculums, function (i, v) {
                                tpm += `<li>${v}</li>`;
                            })

                            tpm += `</ul>`;

                            return tpm;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<div style='display:flex;'>`;
                            tpm += `<button data-course='${row.code} - ${row.name}' data-id='${row.id}' type='button' title='Gestionar' class="mr-1 btn-management-courses btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-cogs"></i></button>`;
                            tpm += `<button data-id='${row.id}'  type='button' title='Generar Secciones' class="btn btn-generate-sections btn-secondary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-archive"></i><span>Generar Secciones</span></span></a>`;
                            tpm += '</div>';
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.courses.object == null) {
                    datatable.courses.object = $("#ajax_data").DataTable(datatable.courses.options);
                } else {
                    datatable.courses.object.ajax.reload();
                }
            },
            events: {
                onGenerateSections: function () {
                    $("#ajax_data").on("click", ".btn-generate-sections", function () {
                        var id = $(this).data("id");

                        swal({
                            type: "warning",
                            title: "¿Desea continuar?",
                            text: 'Se crearán las secciones',
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {

                                    mApp.block("#ajax_data", {
                                        message: 'Generando secciones...'
                                    });

                                    $.ajax({
                                        type: "POST",
                                        url: `/admin/cursos-equivalentes/generar-secciones`.proto().parseURL(),
                                        data: {
                                            courseId: id
                                        },
                                    })
                                        .done(function (data) {
                                            datatable.courses.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: data,
                                                confirmButtonText: "Aceptar"
                                            });
                                        })
                                        .fail(function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Aceptar",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
                                        })
                                        .always(function () {
                                            mApp.unblock("#ajax_data");
                                        });
                                });
                            }
                        });

                    })
                },

                init: function () {
                    this.onGenerateSections();
                }
            },
            init: function () {
                datatable.courses.events.init();
            }
        },
        course_equivalence: {
            object: null,
            options: {
                ajax: {
                    url: '/admin/cursos-equivalentes/get-cursos-equivalentes-datatable',
                    type: "GET",
                    data: function (data) {
                        data.courseId = CurrentCourseId;
                    }
                },
                columns: [
                    {
                        data: 'code',
                        title: 'Código'
                    },
                    {
                        data: 'name',
                        title: 'Nombre'
                    },
                    {
                        title: 'Escuela - Plan',
                        data: null,
                        render: function (row) {
                            var tpm = "<ul>";
                            $.each(row.careerAndCurriculums, function (i, v) {
                                tpm += `<li>${v}</li>`;
                            })

                            tpm += `</ul>`;

                            return tpm;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<div style='display:flex;'>`;
                            tpm += `<button data-id='${row.id}' type='button' title='Eliminar' class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            tpm += '</div>';
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.course_equivalence.object == null) {
                    datatable.course_equivalence.object = $("#course_equivalence_table").DataTable(datatable.course_equivalence.options);
                } else {
                    datatable.course_equivalence.object.ajax.reload();
                }
            },
            events: {
                onDelete: function () {
                    $("#course_equivalence_table").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var $btn = $(this);

                        $btn.addLoader();

                        $.ajax({
                            url: '/admin/cursos-equivalentes/eliminar-equivalencia',
                            type: "POST",
                            data: {
                                id: id
                            }
                        })
                            .done(function () {
                                datatable.course_equivalence.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            })
                            .fail(function (error) {
                                toastr.success(error.responseText, _app.constants.toastr.title.success);
                            })
                            .always(function () {
                                $btn.removeLoader();
                            });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            init: function () {
                datatable.course_equivalence.events.init();
            }
        },
        init: function () {
            datatable.course_equivalence.init();
            datatable.courses.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.courses.reload();
            });
        },
        onManagementCourses: function () {
            $("#ajax_data").on("click", ".btn-management-courses", function () {
                CurrentCourseId = $(this).data("id");
                var course = $(this).data("course");

                $("#modal_courses").find("[name='CourseId']").val(CurrentCourseId);
                $("#course_name_selected").text(course);

                datatable.course_equivalence.reload();
                $("#modal_courses").modal("show");
            })
        },
        init: function () {
            this.onSearch();
            this.onManagementCourses();
        }
    }

    var form = {
        courseEquivalence: $("#form_course_equivalence").validate({
            submitHandler: function (e) {
                mApp.block("#form_course_equivalence", {
                    message : 'Guardando datos...'
                });

                $.ajax({
                    url: '/admin/cursos-equivalentes/agregar-equivalencia',
                    type: "POST",
                    data: $(e).serialize()
                })
                    .done(function () {
                        datatable.course_equivalence.reload();
                        $("#modal_courses").find("[name='EquivalenceCoureId']").val(null).trigger("change");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    })
                    .fail(function (error) {
                        toastr.success(error.responseText, _app.constants.toastr.title.success);
                    })
                    .always(function () {
                        mApp.unblock("#form_course_equivalence");
                    });
            }
        })
    }

    return {
        init: function () {
            select.init();
            events.init();
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});