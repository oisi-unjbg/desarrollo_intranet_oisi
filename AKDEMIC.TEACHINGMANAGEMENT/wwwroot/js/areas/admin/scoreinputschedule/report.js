var report = function () {

    var ScoreInputSchedule = $("#Id").val();

    var datatable = {
        report: {
            object: null,
            optionsByUnits: {
                pageLength: 15,
                ajax: {
                    url: `/admin/cronograma-de-ingreso-de-notas/componente-por-curso/${ScoreInputSchedule}/reporte/get`,
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $("#career_select").val();
                        data.curriculumId = $("#curriculum_select").val();
                        data.unit = $("#unit_select").val();
                        data.status = $("#status_select").val();
                        data.academicDepartmentId = $("#academic_department_select").val();
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Escuela",
                        data: "career",
                        orderable: false
                    },
                    {
                        title: "Curso",
                        orderable: false,
                        data: "course",
                    },
                    {
                        title: "Sección",
                        data: "section",
                        orderable: false
                    },
                    {
                        title: "Ciclo",
                        data: "cycle",
                        orderable: false
                    },
                    {
                        title: "Docente Principal",
                        data: "teachers",
                        orderable: false
                    },
                    {
                        title: "Unidad",
                        data: "component",
                        orderable: false
                    },
                    {
                        title: "Eva. con Notas / Total Eva.",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            return `${row.evaluationsWithGrades} / ${row.totalEvaluations}`;
                        }
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            if (row.allEvaluationWithGrades) {
                                if (row.wasLate) {
                                    return `<span class="m-badge m-badge--warning m-badge--wide">Tarde</span>`;
                                } else {
                                    return `<span class="m-badge m-badge--primary m-badge--wide">Cumplió</span>`;
                                }
                            } else {
                                if (row.timeIsUp) {
                                    return `<span class="m-badge m-badge--danger m-badge--wide">Incumplió</span>`;
                                } else {
                                    return `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                                }
                            }
                        }
                    },
                    {
                        orderable: false,
                        title: "Fec. Subida",
                        data: "lastGradeRegistration"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function (e, dt, node, config) {
                            var careerId = $("#career_select").val();
                            var curriculumId = $("#curriculum_select").val();
                            var unit = $("#unit_select").val();
                            var status = $("#status_select").val();
                            var academicProgram = $("#academic_department_select").val();
                            var url = `/admin/cronograma-de-ingreso-de-notas/componente-por-curso/${ScoreInputSchedule}/reporte/excel?careerId=${careerId}&curriculumId=${curriculumId}&unit=${unit}&status=${status}&academicDepartmentId=${academicProgram}`;
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            optionsByWeeks: {
                pageLength: 15,
                ajax: {
                    url: `/admin/cronograma-de-ingreso-de-notas/componente-por-curso/${ScoreInputSchedule}/reporte/get`,
                    type: "GET",
                    data: function (data) {
                        data.careerId = $("#career_select").val();
                        data.curriculumId = $("#curriculum_select").val();
                        data.unit = $("#unit_select").val();
                        data.status = $("#status_select").val();
                        data.academicDepartmentId = $("#academic_department_select").val();
                        data.searchValue = $("#search").val();
                        data.week = $("#week_select").val();
                    }
                },
                columns: [
                    {
                        title: "Escuela",
                        data: "career",
                        orderable: false
                    },
                    {
                        title: "Curso",
                        orderable: false,
                        data: "course",
                    },
                    {
                        title: "Sección",
                        data: "section",
                        orderable: false
                    },
                    {
                        title: "Ciclo",
                        data: "cycle",
                        orderable: false
                    },
                    {
                        title: "Docente Principal",
                        data: "teachers",
                        orderable: false
                    },
                    {
                        title: "Evaluación",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            return row.evaluation;
                        }
                    },
                    {
                        title: "Semana",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            if (row.evaluationWeek == null) {
                                return `Sin Asignar`;
                            } else {
                                return `SEMANA ${row.evaluationWeek}`;
                            }
                        }
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            if (row.hasGradeRegistration) {
                                if (row.TimeIsUp) {
                                    return `<span class="m-badge m-badge--primary m-badge--wide">Publicado</span>`;
                                } else {
                                    return `<span class="m-badge m-badge--warning m-badge--wide">Tarde</span>`;
                                }
                            } else {
                                if (row.registerOnClass) {
                                    return `<span class="m-badge m-badge--primary m-badge--wide">Evaluado</span>`;
                                } else {
                                    return `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                                }
                            }
                        }
                    },
                    {
                        title: "Fec. Subida",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            if (row.hasGradeRegistration) {
                                return row.lastGradeRegistration;
                            } else {
                                return "-";
                            }
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function (e, dt, node, config) {
                            var careerId = $("#career_select").val();
                            var curriculumId = $("#curriculum_select").val();
                            var unit = $("#unit_select").val();
                            var status = $("#status_select").val();
                            var academicProgram = $("#academic_department_select").val();
                            var url = `/admin/cronograma-de-ingreso-de-notas/componente-por-curso/${ScoreInputSchedule}/reporte/excel?careerId=${careerId}&curriculumId=${curriculumId}&unit=${unit}&status=${status}&academicDepartmentId=${academicProgram}`;
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                var byUnits = $("#ByUnits").val();

                if (byUnits == "True") {
                    this.object = $("#ajax_data").DataTable(this.optionsByUnits);
                } else {
                    this.object = $("#ajax_data").DataTable(this.optionsByWeeks);
                }
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var select = {
        career: {
            load: function () {
                $("#career_select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
            },
            events: {
                onChange: function () {
                    $("#career_select").on("change", function () {
                        var id = $(this).val();
                        select.curriculum.load(id);
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        academicDepartment: {
            load: function () {
                $("#academic_department_select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/get-departamentos-academicos`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
            },
            events: {
                onChange: function () {
                    $("#academic_department_select").on("change", function () {
                        datatable.report.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        units: {
            load: function () {
                $("#unit_select").select2({
                    placeholder: "Unidaes",
                    minimumResultsForSearch: -1
                });
            },
            events: {
                onChange: function () {
                    $("#unit_select").on("change", function () {
                        datatable.report.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        status: {
            load: function () {
                $("#status_select").select2({
                    placeholder: "Estado",
                    minimumResultsForSearch: -1
                });
            },
            events: {
                onChange: function () {
                    $("#status_select").on("change", function () {
                        datatable.report.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        curriculum: {
            load: function (careerId) {
                $.ajax({
                    url: `/planes2?careerId=${careerId}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#curriculum_select").empty();

                        $("#curriculum_select").select2({
                            disabled: false,
                            data: e,
                            placeholder: "Selecciona plan"
                        });

                        $("#curriculum_select").val(null).trigger("change");
                    });
            },
            events: {
                onChange: function () {
                    $("#curriculum_select").on("change", function () {
                        datatable.report.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#curriculum_select").select2({
                    disabled: true,
                    placeholder: "Selecciona plan"
                });
                this.events.init();
            }
        },
        weeks: {
            load: function () {
                $.ajax({
                    url: `/periodos/${$("#TermId").val()}/semanas/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#week_select").select2({
                            data: e.items,
                            placeholder: "Seleccionar semana"
                        })
                    })
            },
            events: {
                onChange: function () {
                    $("#week_select").on("change", function () {
                        datatable.report.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            this.career.init();
            this.units.init();
            this.status.init();
            this.academicDepartment.init();
            this.curriculum.init();
            this.weeks.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    };
}();

$(() => {
    report.init();
});