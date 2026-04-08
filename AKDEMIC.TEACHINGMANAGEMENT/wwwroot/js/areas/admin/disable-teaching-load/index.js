var index = function () {

    var datatable = {
        sections: {
            object: null,
            options: {
                ajax: {
                    url: '/admin/inhabilitar-carga/get-secciones-datatable',
                    type: "GET",
                    data: function (data) {
                        data.termId = $(".select2-terms").val();
                        data.careerId = $(".select2-careers").val();
                        data.curriculumId = $(".select2-curriculums").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: 'code',
                        title: "Sección"
                    },
                    {
                        data: "courseCode",
                        title: "Código"
                    },
                    {
                        data: "courseName",
                        title: "Curso"
                    },
                    {
                        data: "enrolled",
                        title: "Matriculados"
                    },
                    //{
                    //    data: null,
                    //    title: "Docente(s)",
                    //    render: function (row) {
                    //        return row.teacherSections.map(u => u.fullName).join("; ");
                    //    }
                    //},
                    {
                        data: null,
                        title: "Estado",
                        render: function (row) {
                            if (row.teachingLoadEnabled) {
                                return `<span class="m-badge m-badge--primary m-badge--wide">Habilitado</span>`;
                            } else {
                                return `<span class="m-badge m-badge--danger m-badge--wide">Inhabilitado</span>`;
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            if (row.teachingLoadEnabled) {
                                return `<button type='button' data-id="${row.id}" class="btn-change-status btn btn-danger btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-close"></i><span>Inhabilitar</span></span></button>`;
                            } else {
                                return `<button type='button' data-id="${row.id}" class="btn-change-status btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-check"></i><span>Habilitar</span></span></button>`;
                            }
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.sections.object == null) {
                    datatable.sections.object = $("#sections_datatable").DataTable(datatable.sections.options);
                } else {
                    datatable.sections.object.ajax.reload();
                }
            }
        }
    }

    var select = {
        career: {
            load: function () {
                $(".select2-careers").on("change", function () {
                    select.curriculum.load($(this).val());
                })

                $.ajax({
                    url: '/carreras/get'
                })
                    .done(function (e) {
                        $(".select2-careers").select2({
                            data: e.items
                        });
                    })
            },
            init: function () {
                this.load();
            }
        },
        curriculum: {
            load: function (careerId) {
                console.log(careerId);
                if (careerId) {

                    $(".select2-curriculums").empty();

                    $.ajax({
                        url: '/planes2',
                        data: {
                            careerId: careerId,
                            onlyActive: true
                        }
                    })
                        .done(function (e) {
                            e.unshift({
                                id: '-',
                                text: 'Todos'
                            });

                            $(".select2-curriculums").select2({
                                data: e,
                                placeholder: 'Seleccionar plan de estudio'
                            }).trigger('change');
                        })
                }
            },
            init: function () {
                $(".select2-curriculums").select2({
                    placeholder: 'Seleccionar plan de estudio'
                });

                $(".select2-curriculums").on("change", function () {
                    datatable.sections.reload();
                })
            }
        },
        term: {
            load: function () {

                $(".select2-terms").on("change", function () {
                    datatable.sections.reload();
                })

                $.ajax({
                    url: '/periodos/get'
                })
                    .done(function (e) {
                        $(".select2-terms").select2({
                            data: e.items
                        });

                        if (e.selected != null) {
                            $(".select2-terms").val(e.selected).trigger("change");
                        }
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.career.init();
            select.term.init();
            select.curriculum.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.sections.reload();
            })
        },
        onChangeStatus: function () {
            $("#sections_datatable").on("click", ".btn-change-status", function () {
                var id = $(this).data("id");
                swal({
                    type: "warning",
                    title: "¿Está seguro?",
                    text: 'La sección será inhabilitada y los horarios no formarán parte de la carga académica.',
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                type: "POST",
                                url: `/admin/inhabilitar-carga/inhabilitar`.proto().parseURL(),
                                data: {
                                    sectionId: id
                                }
                            })
                                .done(function (data) {
                                    datatable.sections.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Registro actualizado.",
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
                        });
                    }
                });
            });
        },
        init: function () {
            this.onChangeStatus();
            this.onSearch();
        }
    }

    return {
        init: function () {
            events.init();
            select.init();
        }
    }

}();

$(function () {
    index.init();
})