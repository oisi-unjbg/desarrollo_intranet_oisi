var reportcompliance = function () {
    var termId = $("#TermId").val();

    var datatable = {
        courses: {
            object: null,
            options: {
                pageLength: 10,
                ajax: {
                    url: `/admin/curso-silabo/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = termId;
                        data.careerId = tabs[1].object.find(".select2-areacareers").val();
                        data.status = tabs[1].object.find(".select2-status").val();
                        data.curriculumId = tabs[1].object.find(".select2-plans").val();
                        data.cycle = $(".select2-cyccles").val();
                        data.searchValue = $("#search").val();
                    }
                },
                rowCallback: function (row, data, index) {
                    if (data.syllabus != null && data.syllabus.outOfDate) {
                        $(row).closest("tr").css("background-color", "rgb(255 145 145 / 65%)");
                    } else {
                        $(row).closest("tr").css("background-color", "");
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código",
                    },
                    {
                        data: "name",
                        title: "Curso"
                    },
                    {
                        data: "curriculum",
                        title: "Plan de Estudio",
                        orderable: false
                    },
                    {
                        data: "career",
                        orderable: false,
                        title: "Escuela Profesional"
                    },
                    {
                        data: "cycle",
                        orderable: false,
                        title: "Ciclo"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            switch (row.syllabusStatus) {
                                case 0:
                                    return '<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>';
                                case 1:
                                    return '<span class="m-badge m-badge--info m-badge--wide">En proceso</span>';
                                case 2:
                                    return '<span class="m-badge m-badge--primary m-badge--wide">Presentado</span>';
                                case 3:
                                    return '<span class="m-badge m-badge--warning m-badge--wide">Con observaciones</span>';
                                case 4:
                                    return '<span class="m-badge m-badge--secondary m-badge--wide">En validación</span>';
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: 200,
                        render: function (row) {
                            var tpm = "";
                            if (row.syllabus === null) {
                                if (!onlyView) {
                                    if (row.onlyDigital) {
                                        tpm += `<button data-requestid='${row.requestId}' data-courseid='${row.courseId}' data-curriculumid='${row.curriculumId}' class="btn btn-primary btn-sm m-btn m-btn--icon btn-attach-only-digital" title="Silabo"><span><i class="la la-edit"></i><span>Registrar Silabo</span></span></button> `;
                                    } else {
                                        tpm += `<button data-requestid='${row.requestId}' data-courseid='${row.courseId}' data-curriculumid='${row.curriculumId}' class="btn btn-primary btn-sm m-btn m-btn--icon btn-attach" title="Silabo"><span><i class="la la-edit"></i><span>Silabo</span></span></button> `;
                                    }
                                } else {
                                    tpm += "-";
                                }

                            } else {
                                if (row.syllabus.isDigital) {
                                    tpm += `<a target='_blank' href='/admin/curso-silabo/curso/${row.courseId}/periodo/${termId}/plan/${row.curriculumId}/silabo' class="btn btn-primary btn-sm m-btn m-btn--icon-only" title="Ir Silabo"><span><i class="la la-eye"></i></a> `;
                                } else {
                                    tpm += `<a target='_blank' href='/admin/silabo/descargar/silabo/${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon-only" title="Descargar Silabo"><span><i class="la la-download"></i></a> `;

                                    if (canValidate && enabledValidation && row.syllabusStatus == 4) {
                                        tpm += `<button data-requestid='${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon-only btn-validate-syllabus" title="Validar Sílabo"><span><i class="la la-check"></i></button> `;
                                    }
                                }

                                if (!row.onlyDigital) {
                                    if (!onlyView) {
                                        tpm += `<button data-courseid='${row.courseId}' class="btn btn-primary btn-sm m-btn m-btn--icon-only btn-remake" title="Rehacer"><span><i class="la la-refresh"></i></button> `;
                                    }
                                }

                                tpm += `<button data-requestid='${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon-only btn-detail-request" title="Detalles de Entrega"><span><i class="la la-user"></i></button> `;

                            }
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (this.object === null) {
                    this.object = $("#ajax_data").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        },
        byteacher: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/curso-silabo/get-profesores-cumplimiento`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = termId;
                        //data.careerId = tabs[2].object.find(".select2-areacareers").val();
                        data.academicDepartmentId = $(".select2-academic-department").val();
                        data.teacherSearch = $("#teacher_coordinator_search").val();
                    }
                },
                columns: [
                    {
                        data: "courseCode",
                        title: "Código",
                    },
                    {
                        data: "courseName",
                        title: "Curso"
                    },
                    {
                        data: "curriculum",
                        title: "Plan de Estudio",
                    },
                    {
                        data: "coordinator",
                        title: "Coordinador",
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            switch (row.syllabusStatus) {
                                case 0:
                                    return '<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>';
                                case 1:
                                    return '<span class="m-badge m-badge--info m-badge--wide">En proceso</span>';
                                case 2:
                                    return '<span class="m-badge m-badge--primary m-badge--wide">Presentado</span>';
                                case 3:
                                    return '<span class="m-badge m-badge--warning m-badge--wide">Con observaciones</span>';
                                case 4:
                                    return '<span class="m-badge m-badge--secondary m-badge--wide">En validación</span>';
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";

                            if (row.syllabus === null) {
                                if (!onlyView) {
                                    if (row.onlyDigital) {
                                        tpm += `<button data-requestid='${row.requestId}' data-courseid='${row.courseId}' data-curriculumid='${row.curriculumId}' class="btn btn-primary btn-sm m-btn m-btn--icon btn-attach-only-digital" title="Silabo"><span><i class="la la-edit"></i><span>Registrar Silabo</span></span></button> `;
                                    } else {
                                        tpm += `<button data-requestid='${row.requestId}' data-courseid='${row.courseId}' data-curriculumid='${row.curriculumId}' class="btn btn-primary btn-sm m-btn m-btn--icon btn-attach" title="Silabo"><span><i class="la la-edit"></i><span>Silabo</span></span></button> `;
                                    }
                                } else {
                                    tpm += "-";
                                }
                            } else {
                                if (row.syllabus.isDigital) {
                                    tpm += `<a target='_blank' href='/admin/curso-silabo/curso/${row.courseId}/periodo/${termId}/plan/${row.curriculumId}/silabo' class="btn btn-primary btn-sm m-btn m-btn--icon-only" title="Ir Silabo"><span><i class="la la-eye"></i></a> `;
                                } else {
                                    tpm += `<a target='_blank' href='/admin/silabo/descargar/silabo/${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon-only" title="Descargar Silabo"><span><i class="la la-download"></i></a> `;

                                    if (canValidate && enabledValidation && row.syllabusStatus == 4) {
                                        tpm += `<button data-requestid='${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon-only btn-validate-syllabus" title="Validar Sílabo"><span><i class="la la-check"></i></button> `;
                                    }

                                }

                                if (!row.onlyDigital) {
                                    tpm += `<button data-courseid='${row.courseId}' class="btn btn-primary btn-sm m-btn m-btn--icon-only btn-remake" title="Rehacer"><span><i class="la la-refresh"></i></button> `;
                                }

                                if (!onlyView) {
                                    tpm += `<button data-requestid='${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon-only btn-detail-request" title="Detalles de Entrega"><span><i class="la la-user"></i></a> `;
                                }

                            }
                            return tpm;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function (e, dt, node, config) {
                            var academicDepartment = $(".select2-academic-department").val();
                            if (academicDepartment === null || academicDepartment === undefined || academicDepartment === "") {
                                toastr.info("Debe seleccionar el departamento académico.", "Información");
                                return;
                            }
                            window.location.href = `/admin/curso-silabo/reporte-docente-cumplimiento-excel?termId=${termId}&academicDepartmentId=${academicDepartment}`.proto().parseURL();
                        }
                    }
                ]
            },
            reload: function () {
                if (tabs[2].object.find(".select2-academic-department").val() !== null) {
                    if (this.object === null) {
                        this.object = $("#report_teacher_data").DataTable(this.options);
                    } else {
                        this.object.ajax.reload();
                    }
                }
            }
        },
        syllabusOutOfDate: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/curso-silabo/get-silabos-fuera-fecha`,
                    type: "GET",
                    data: function (data) {
                        data.termId = termId;
                        data.careerId = tabs[4].object.find(".select2-areacareers").val();
                        data.curriculumId = tabs[4].object.find(".select2-plans").val();
                    }
                },
                columns: [
                    {
                        data: "course",
                        title : "Curso"
                    },
                    {
                        data: "career",
                        title :"Carrera"
                    },
                    {
                        data: "curriculum",
                        title : "Plan"
                    },
                    {
                        data: "teacher",
                        title :"Docente"
                    },
                    {
                        data: "presentationDate",
                        title : "Fec. Presentación"
                    }
                ]
            },
            reload: function () {
                if (this.object === null) {
                    this.object = $("#report_syllabus_out_of_date").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var tabs = {
        1: {
            object: $("#m_courses")
        },
        2: {
            object: $("#m_report_by_teacher")
        },
        3: {
            object: $("#m_compliance_report")
        },
        4: {
            object: $("#m_compliance_out_of_date_report")
        },
        5: {
            object: $("#m_compliance_report_by_academic_department")
        }
    };

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/get-periodos-solicitud-silabo",
                    type : "GET"
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            placeholder: "Seleccionar periodo",
                            data: e
                        });

                        $("#term_select").val(termId).trigger("change");

                        $("#term_select").on("change", function () {

                            mApp.block(".m-content", {
                                message: "Cargando información..."
                            });
                            var id = $(this).val();
                            window.location.href = `/admin/curso-silabo/cumplimiento/${id}`;
                        })
                    })
            },
            init: function () {
                this.load();
            }
        },
        careers: {
            load: function () {
                $(".select2-areacareers").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
            },
            onChange: function () {
                tabs[1].object.find(".select2-areacareers").on("change", function () {
                    var id = $(this).val();
                    var curriculumObject = tabs[1].object.find(".select2-plans");

                    if (id === _app.constants.guid.empty || id === null) {
                        select.curriculum.empty(curriculumObject);
                        $("#btn_export").addClass("d-none");
                        select.cycles.empty();
                    } else {
                        select.curriculum.load(curriculumObject,id);
                    }
                });

                tabs[2].object.find(".select2-areacareers").on("change", function () {
                    $(".select2-teachers").val(null).trigger("change");
                });

                tabs[4].object.find(".select2-areacareers").on("change", function () {
                    var id = $(this).val();
                    var curriculumObject = tabs[4].object.find(".select2-plans");

                    if (id === _app.constants.guid.empty || id === null) {
                        select.curriculum.empty(curriculumObject);
                    } else {
                        select.curriculum.load(curriculumObject, id);
                    }
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        curriculum: {
            load: function ($object,careerId) {
                $object.empty();
                $.ajax({
                    url: `/planes-estudio/v2/programas-academicos/get?careerId=${careerId}`.proto().parseURL()
                }).done(function (data) {
                    //data.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                    $object.select2({
                        minimumResultsForSearch: -1,
                        data: data,
                        disabled: false
                    }).trigger("change");
                });
            },
            onChange: function () {
                $(".select2-plans").on("change", function () {
                    var id = $(this).val();
                    if (id === _app.constants.guid.empty) {
                        $("#btn_export").addClass("d-none");
                        select.cycles.empty();
                    } else {
                        select.cycles.load(id);
                        $("#btn_export").removeClass("d-none");
                    }
                });
            },
            empty: function ($object) {
                $object.empty();
                $object.select2({
                    placeholder: "Seleccione un programa",
                    disabled: true
                });
            },
            init: function () {
                $(".select2-plans").select2({
                    placeholder: "Seleccione un programa",
                    disabled: true
                });
                this.onChange();
            }
        },
        cycles: {
            load: function (curriculumId) {
                $(".select2-cyccles").empty();
                $.ajax({
                    url: `/planes-estudio/${curriculumId}/niveles/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                    $(".select2-cyccles").select2({
                        minimumResultsForSearch: -1,
                        data: data.items,
                        disabled: false
                    }).trigger("change");
                });
            },
            empty: function () {
                $(".select2-cyccles").empty();
                $(".select2-cyccles").select2({
                    placeholder: "Seleccione un ciclo",
                    disabled: true
                });
            },
            init: function () {
                $(".select2-cyccles").select2({
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccione un ciclo",
                    disabled: true
                });
            }
        },
        teachers: {
            load: function () {
                $(".select2-teachers").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/profesores/por-escuela/v2/get`).proto().parseURL(),
                        data: function (params) {
                            var query = {
                                searchValue: params.term,
                                page: params.page,
                                careerId: tabs[2].object.find(".select2-areacareers").val()
                            };
                            return query;
                        },
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
            },
            init: function () {
                this.load();
            }
        },
        faculties: {
            load: function () {
                $.ajax({
                    url: "/facultades/v3/get",
                    type: "GET"
                })
                    .done(function (e) {
                        e.items.unshift({ id: _app.constants.guid.empty, text: "Todas", selected: true });
                        $(".select2-faculties").select2({
                            placeholder: "Seleccionar facultad",
                            data: e.items
                        });
                    });
            },
            onChange: function () {
                $(".select2-faculties").on("change", function () {
                    chart.report_compliance.load();
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        academicDepartment: {
            load: function () {
                $(".select2-academic-department").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/get-departamentos-academicos`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione departamento académico"
                });
            },
            onChange: function () {
                tabs[5].object.find(".select2-academic-department").on("change", function () {
                    chart.report_compliance_v2.load();
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        status: {
            load: function () {
                $(".select2-status").select2({
                    placeholder: "Seleccionar estado",
                    minimumResultsForSearch: -1
                });
            },
            onChange: function () {
                $(".select2-status").on("change", function () {
                    datatable.courses.reload();
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        init: function () {
            select.term.init();
            select.teachers.init();
            select.cycles.init();
            select.careers.init();
            select.faculties.init();
            select.curriculum.init();
            select.academicDepartment.init();
            select.status.init();
        }
    };

    var events = {
        onSearchCourses: function () {
            tabs[1].object.find(".search_button").on("click", function () {
                datatable.courses.reload();
            });

            tabs[2].object.find(".search_button").on("click", function () {
                var academicDepartmentId = tabs[2].object.find(".select2-academic-department").val();
                if (academicDepartmentId === null) {
                    toastr.error("Es necesario seleccionar el departamento académico", "Error");
                    return;
                }
                datatable.byteacher.reload();
            });

            tabs[4].object.find(".search_button").on("click", function () {
                datatable.syllabusOutOfDate.reload();
            });
        },
        onChangeDigital: function () {
            modal.uploadForm.object.find("[name='isDigital']").on("change", function () {
                if ($(this).is(":checked")) {
                    $("#collpase-file").collapse("hide");
                    $("#btnSaveSyllabus").text("Ir al Silabo Digital");

                    $("#File").rules("remove");

                } else {
                    $("#collpase-file").collapse("show");

                    $("#File").rules("add", {
                        required: true
                    });

                    $("#btnSaveSyllabus").text("Subir");
                }
            });
        },
        onUploadSyllabus: function () {
            $("#main_container").on('click', '.btn-attach', function () {
                modal.uploadForm.object.find("[name='CourseId']").val($(this).data("courseid"));
                modal.uploadForm.object.find("[name='CurriculumId']").val($(this).data("curriculumid"));

                modal.uploadForm.object.modal("show");
            });

            $("#main_container").on("click", ".btn-attach-only-digital", function () {
                var $btn = $(this);
                $btn.addLoader();
                var courseId = $(this).data("courseid");
                var curriculumId = $(this).data("curriculumid");
                var syllabusRequestId = $("#SyllabusRequestId").val();

                var formData = new FormData();
                formData.append("TermId", termId);
                formData.append("CourseId", courseId);
                formData.append("CurriculumId", curriculumId);
                formData.append("SyllabusRequestId", syllabusRequestId);

                $.ajax({
                    type: "POST",
                    url: "/admin/curso-silabo/subir-silabo",
                    contentType: false,
                    processData: false,
                    data: formData
                })
                    .done(function (e) {
                        datatable.byteacher.reload();
                        datatable.courses.reload();
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Sílabo agregado satisfactoriamente.",
                            confirmButtonText: "Excelente"
                        });
                    })
                    .fail(function (e) {
                        $btn.removeLoader();
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: e.responseText
                        });
                    });
            });
        },
        onValidateSyllabusRequest: function () {
            $("#main_container").on("click", ".btn-validate-syllabus",function () {
                var syllabusRequestId = $(this).data("requestid");

                swal({
                    title: "¿Está seguro?",
                    text: "La solicitud será aprobada.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, validar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/curso-silabo/confirmar-silabo?syllabusTeacherId=${syllabusRequestId}`,
                                type: "POST"
                            })
                                .done(function (e) {
                                    datatable.byteacher.reload();
                                    datatable.courses.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La solicitud ha sido confirmada con éxito.",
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
                        });
                    }
                });

            })
        },
        onRemake: function () {
            $("#main_container").on("click", ".btn-remake", function () {
                var courseId = $(this).data("courseid");

                swal({
                    title: "¿Está seguro?",
                    text: "La solicitud será eliminada y podrá volver a cargar el sílabo.",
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
                                url: `/admin/curso-silabo/rehacer?courseId=${courseId}&termId=${termId}`,
                                type: "GET"
                            })
                                .done(function (e) {
                                    datatable.byteacher.reload();
                                    datatable.courses.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La solicitud ha sido eliminada con éxito.",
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
                        });
                    }
                });
            });
        },
        onViewDetails: function () {
            $("#main_container").on("click", ".btn-detail-request", function () {
                var id = $(this).data("requestid");
                modal.requestSyllabusDetail.show(id);
            });
        },
        onExportSyllabus: function () {
            $("#btn_export").click(function () {
                var curriculumId = tabs[1].object.find(".select2-plans").val();
                var careerId = tabs[1].object.find(".select2-areacareers").val();
                if (curriculumId === null || curriculumId === undefined || curriculumId === "") {
                    toastr.info("Debe seleccionar el plan de estudio.", "Información"); s
                    return;
                }
                window.open(`/admin/curso-silabo/exportar-silabos-zip?termId=${termId}&careerId=${careerId}&curriculumId=${curriculumId}`, "_blank");
            });
        },
        onGenerateExcel: function () {
            $("#generate_excel").on("click", function () {
                var careerId = tabs[1].object.find(".select2-areacareers").val();
                var curriculumId = tabs[1].object.find(".select2-plans").val();
                var cycle = $(".select2-cyccles").val();
                var status = $(".select2-status").val();

                var url = `/admin/curso-silabo/exportar-excel-cumplimiento?termId=${termId}&careerId=${careerId}&curriculumId=${curriculumId}&cycle=${cycle}&status=${status}`;
                window.open(url, "_blank");
            });
        },
        init: function () {
            modal.uploadForm.object.find("[name='File']").on('change', function () {
                let fileName = $(this).val();
                $(this).next().next().html(fileName);
            });

            modal.uploadForm.object.on('hidden.bs.modal', function (e) {
                modal.uploadForm.object.find("[name='File']").val(null).trigger("change");
                $(".custom-file-label").html("Seleccionar un archivo");
            });
            this.onSearchCourses();
            this.onUploadSyllabus();
            this.onChangeDigital();
            this.onRemake();
            this.onViewDetails();
            this.onValidateSyllabusRequest();
            this.onExportSyllabus();
            this.onGenerateExcel();
        }
    };

    var modal = {
        uploadForm: {
            object: $("#syllabus_modal"),
            form: {
                object: null,
                validate: function () {
                    modal.uploadForm.form.object = $("#syllabus_form").validate({
                        ignore : ":hidden",
                        submitHandler: function (formElement, e) {
                            $("#btnSaveSyllabus").addLoader();
                            var formData = new FormData(formElement);

                            $.ajax({
                                url: "/admin/curso-silabo/subir-silabo",
                                type: "POST",
                                contentType: false,
                                processData: false,
                                data: formData
                            })
                                .done(function () {
                                    var isChecked = $("#add-form").find("[name='isDigital']").is(":checked");
                                    if (isChecked) {
                                        var courseId = $("#CourseId").val();
                                        var termId = $("#TermId").val();
                                        var curriculumId = $("#CurriculumId").val();
                                        window.location.href = `/admin/curso-silabo/curso/${courseId}/periodo/${termId}/plan/${curriculumId}/silabo`;
                                    } else {
                                        datatable.courses.reload();
                                        datatable.byteacher.reload();
                                        modal.uploadForm.object.modal("hide");
                                        $("#btnSaveSyllabus").removeLoader();
                                        modal.uploadForm.object.find(".custom-file-label").html("Seleccionar archivo");
                                        modal.uploadForm.object.find("[name='File']").val(null);
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Sílabo agregado satisfactoriamente",
                                            confirmButtonText: "Excelente"
                                        });
                                    }

                                })
                                .fail(function (e) {
                                    $("#btnSaveSyllabus").removeLoader();
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: e.responseText
                                    });
                                });

                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            init: function () {
                this.form.init();
            }
        },
        requestSyllabusDetail: {
            object: $("#syllabus_request_detail"),
            show: function (requestId) {
                this.object.modal("show");

                modal.requestSyllabusDetail.object.find("[name='Teacher']").val("");
                modal.requestSyllabusDetail.object.find("[name='Status']").val("");
                modal.requestSyllabusDetail.object.find("[name='PresentationDate']").val("");

                modal.requestSyllabusDetail.object.find("[name='Teacher']").attr("disabled", true);
                modal.requestSyllabusDetail.object.find("[name='Status']").attr("disabled", true);
                modal.requestSyllabusDetail.object.find("[name='PresentationDate']").attr("disabled", true);

                $.ajax({
                    url: "/admin/curso-silabo/get-profesor-solicitud-detalle?syllabyusTeacherId=" + requestId,
                    type: "GEt"
                })
                    .done(function (e) {
                        modal.requestSyllabusDetail.object.find("[name='Teacher']").attr("disabled", false);
                        modal.requestSyllabusDetail.object.find("[name='Status']").attr("disabled", false);
                        modal.requestSyllabusDetail.object.find("[name='PresentationDate']").attr("disabled", false);
                        modal.requestSyllabusDetail.object.find("[name='Teacher']").val(e.teacher);
                        modal.requestSyllabusDetail.object.find("[name='Status']").val(e.status);
                        modal.requestSyllabusDetail.object.find("[name='PresentationDate']").val(e.presentationDate);
                        if (!e.insideRange) {
                            modal.requestSyllabusDetail.object.find("[name='PresentationDate']").css("color", "red");
                        } else {
                            modal.requestSyllabusDetail.object.find("[name='PresentationDate']").css("color", "blue");
                        }
                    })
                    .fail(function () {
                        toastr.error("No se encontró la solicitud seleccionada", "Error");
                    });
            }
        },
        init: function () {
            this.uploadForm.init();
        }
    };

    var chart = {
        report_compliance: {
            load: function () {
                mApp.block("#container_chart", {
                    message: "Cargando gráficos..."
                });

                $.ajax({
                    url: `/admin/curso-silabo/reporte-cumplimiento-grafica?facultyId=${$(".select2-faculties").val()}&termId=${termId}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $(".highcharts-data-table").remove();

                        Highcharts.chart('report_chart', {
                            chart: {
                                type: 'column'
                            },
                            credits: {
                                text: '',
                                href: ''
                            },
                            title: {
                                text: 'Reporte de Cumplimiento de Silabo'
                            },
                            xAxis: {
                                categories: e.categories,
                                crosshair: true
                            },
                            yAxis: {
                                min: 0,
                                title: {
                                    text: 'Cantidad'
                                }
                            },
                            tooltip: {
                                headerFormat: '<span style="font-size:10px">{point.key}</span><table>',
                                pointFormat: '<tr><td style="color:{series.color};padding:0">{series.name}: </td>' +
                                    '<td style="padding:0"><b>{point.y}</b></td></tr>',
                                footerFormat: '</table>',
                                shared: true,
                                useHTML: true
                            },
                            plotOptions: {
                                column: {
                                    pointPadding: 0.2,
                                    borderWidth: 0
                                }
                            },
                            series: e.data,
                            exporting: {
                                showTable: true,
                                chartOptions: {
                                    exporting: {
                                        showTable: false
                                    }
                                },
                                buttons: {
                                    contextButton: {
                                        menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                                    }
                                }
                            },
                        });
                        mApp.unblock("#container_chart");
                    });
            },
            init: function () {
                this.load();
            }
        },
        report_compliance_v2: {
            load: function () {
                mApp.block("#container_chart_v2", {
                    message: "Cargando gráficos..."
                });

                var academicDepartmentId = $("#container_chart_v2").find(".select2-academic-department").val();

                $.ajax({
                    url: `/admin/curso-silabo/reporte-cumplimiento-grafica-v2?academicDepartmentId=${academicDepartmentId}&termId=${termId}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $(".highcharts-data-table").remove();

                        Highcharts.chart('report_chart_v2', {
                            chart: {
                                type: 'column'
                            },
                            credits: {
                                text: '',
                                href: ''
                            },
                            title: {
                                text: 'Reporte de Cumplimiento de Silabo'
                            },
                            xAxis: {
                                categories: e.categories,
                                crosshair: true
                            },
                            yAxis: {
                                min: 0,
                                title: {
                                    text: 'Cantidad'
                                }
                            },
                            tooltip: {
                                headerFormat: '<span style="font-size:10px">{point.key}</span><table>',
                                pointFormat: '<tr><td style="color:{series.color};padding:0">{series.name}: </td>' +
                                    '<td style="padding:0"><b>{point.y}</b></td></tr>',
                                footerFormat: '</table>',
                                shared: true,
                                useHTML: true
                            },
                            plotOptions: {
                                column: {
                                    pointPadding: 0.2,
                                    borderWidth: 0
                                }
                            },
                            series: e.data,
                            exporting: {
                                showTable: true,
                                chartOptions: {
                                    exporting: {
                                        showTable: false
                                    }
                                },
                                buttons: {
                                    contextButton: {
                                        menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
                                    }
                                }
                            },
                        });
                        mApp.unblock("#container_chart_v2");
                    });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.report_compliance.init();
            this.report_compliance_v2.init();
        }
    };

    return {
        init: function () {
            select.init();
            modal.init();
            events.init();
            chart.init();
        }
    };
}();

$(() => {
    reportcompliance.init();
});