var InitApp = function () {

    var datatable = {
        curriculum: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/apertura-grupos/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $("#career_select").val();
                        data.curriculumId = $("#curriculum_select").val();
                        data.cycle = $("#cycle_select").val();
                        data.group = $("#group_select").val();
                        data.academicProgramId = $("#academicProgram_select").val();
                        data.termId = $("#term_Select").val();
                    },
                    complete: function () {
                        $("#btn-save").attr("disabled", false);
                    }
                },
                columns: [
                    {
                        orderable: false,
                        title: "Código",
                        data: "code"
                    },
                    {
                        orderable: false,
                        title: "Nombre",
                        data: 'name'
                    },
                    {
                        orderable: false,
                        title: "Vacantes",
                        width: "100px",
                        data: null,
                        render: function (data) {
                            var tmp = '';

                            if (data.finished) {
                                tmp += `<div class="m-form m-form__group">
                                    <input class="form-control vacants-input" type="number" min="0" value="${data.vacancies}" type="number" readonly/>
                                </div>`;
                                $("#btn-save-div").hide();

                            }
                            else {
                                tmp += `<div class="m-form m-form__group">
                                    <input id="${data.courseId}" data-id="${data.courseId}" data-name="${data.name}" class="form-control vacants-input" name="${data.name}" type="number" min="0" value="${data.vacancies}" type="number"/>
                                </div>`;
                                $("#btn-save-div").show();

                            }

                            return tmp;
                        }
                    },
                    {
                        orderable: false,
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var tmp = '';
                            tmp = `<button data-id='${data.id}' data-code='${data.code}' data-name='${data.name}' class='btn btn-primary m-btn btn-sm m-btn--icon btn-detail'><span><i class='la la-eye'></i><span>Detalles</span></span></button>`;
                            return tmp;
                        }
                    }
                ],
                createdRow: function (row, data, dataIndex) {
                    if (data.isElective) {
                        $(row).addClass('m--font-info');
                    }
                },
            },
            events: {
                onDetail: function () {
                    $("#data-table").on("click", ".btn-detail", function () {
                        var code = $(this).data("code");
                        var name = $(this).data("name");
                        var id = $(this).data("id");
                        modal.events.show(code, name);
                        modal.events.getData(id);
                    });
                },
                init: function () {
                    this.onDetail();
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events.init();
            },
            reload: function () {
                $("#btn-save").attr("disabled", true);
                this.object.ajax.reload();
            }
        }
    };

    var modal = {
        object: $("#modal_detail"),
        events: {
            show: function (cod, title) {
                modal.object.modal("show");
                modal.object.find(".modal-title").text(`${cod}-${title}`);
            },
            getData: function (id) {

                modal.object.find("[name='AcademicProgram']").attr("disabled", true);
                modal.object.find("[name='Vacancies']").attr("disabled", true);
                modal.object.find("[name='NumberEnrolled']").attr("disabled", true);

                var termId = $("#term_Select").val();
                var groupCode = $("#group_select").val();

                $.ajax({
                    url: `/admin/apertura-grupos/obtener-detalle?id=${id}&groupCode=${groupCode}&termId=${termId}`
                })
                    .done(function (data) {
                        modal.object.find("[name='AcademicProgram']").val(data.name);

                        if (data.sectionDetail === null) {
                            modal.object.find("[name='Vacancies']").val("0");
                            modal.object.find("[name='NumberEnrolled']").val("-");
                        } else {
                            modal.object.find("[name='Vacancies']").val(data.sectionDetail.vacancies);
                            modal.object.find("[name='NumberEnrolled']").val(data.sectionDetail.enrolled);
                        }

                        modal.object.find("[name='AcademicProgram']").attr("disabled", false);
                        modal.object.find("[name='Vacancies']").attr("disabled", false);
                        modal.object.find("[name='NumberEnrolled']").attr("disabled", false);
                    });
            },
            onHide: function () {
                modal.object.on('hide.bs.modal', function (e) {
                    modal.object.find("[name='AcademicProgram']").val("");
                    modal.object.find("[name='Vacancies']").val("");
                    modal.object.find("[name='NumberEnrolled']").val("");
                });
            },
            init: function () {
                this.onHide();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: `/periodos/get`
                })
                    .done(function (data) {
                        $("#term_Select").select2({
                            placeholder: "Seleccione un periodo",
                            data: data.items,
                            disabled: false
                        });

                        if (data.selected !== null) {
                            $("#term_Select").val(data.selected).trigger("change");
                        }
                    });
            }
        },
        career: {
            init: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    $("#career_select").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        disabled: false
                    });

                    select.career.events();

                    $("#career_select").trigger("change");

                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    var careerId = $(this).val();
                    if (careerId === null || careerId === "" || careerId === undefined) {
                        $("#academicProgram_select").empty();
                        $("#cycle_select").empty();
                    }
                    else {
                        select.academicProgram.load(careerId);
                        select.cycle.load();
                    }
                });
            }
        },
        academicProgram: {
            init: function () {
                $("#academicProgram_select").select2({
                    placeholder: "Seleccione un programa",
                    disabled: true
                });

                select.academicProgram.events();
            },
            load: function (careerId) {
                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/v2/get`.proto().parseURL()
                }).done(function (data) {

                    $("#academicProgram_select").empty();

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $("#academicProgram_select").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        disabled: false
                    }).trigger("change");

                });
            },
            events: function () {
                $("#academicProgram_select").on("change", function () {
                    var academicProgramId = $(this).val();

                    if (academicProgramId === null || academicProgramId === "" || academicProgramId === undefined)
                        $("#curriculum_select").empty();
                    else {
                        select.curriculum.load(academicProgramId);
                    }
                });
            }
        },
        curriculum: {
            init: function () {

                $("#curriculum_select").select2({
                    placeholder: "Seleccione un plan",
                    disabled: true
                });

                select.curriculum.events();

            },
            load: function (academicProgramId) {
                $.ajax({
                    url: `/programa-academico/planes-estudio/get`.proto().parseURL(),
                    data: {
                        careerId: $("#career_select").val(),
                        onlyActive : true,
                        academicProgramId: academicProgramId
                    }
                }).done(function (data) {
                    $("#curriculum_select").empty();

                    $("#curriculum_select").select2({
                        placeholder: "Seleccione un plan",
                        data: data,
                        disabled: false
                    }).trigger("change");

                });
            },
            events: function () {
                $("#curriculum_select").on("change", function () {
                    //select.cycle.init();
                });
            }
        },
        cycle: {
            init: function () {
                $("#cycle_select").select2({
                    placeholder: "Seleccione un semestre",
                    disabled: true
                });
            },
            load: function () {
                var careerId = $("#career_select").val();

                $.ajax({
                    url: `/carreras/${careerId}/curriculumactivo/niveles/get`.proto().parseURL()
                }).done(function (data) {

                    $("#cycle_select").empty();
                    data.items.unshift({ id: '-', text: "Todos" });
                    $("#cycle_select").select2({
                        placeholder: "Seleccione un semestre",
                        data: data.items,
                        disabled: false
                    });
                });
            }
        },
        group: {
            init: function () {
                $.ajax({
                    url: `/secciones-codigo`.proto().parseURL()
                    //url: `/solo-carreras/v2/get`.proto().parseURL()
                }).done(function (data) {
                    $("#group_select").select2({
                        placeholder: "Seleccione un grupo",
                        data: data,
                        disabled: false
                    });
                });
                select.group.events();
            },
            events: function () {
                $("#group_select").on("change", function () {
                    //datatable.curriculum.reload();
                });
            }
        },

        init: function () {
            select.term.init();
            select.group.init();
            select.cycle.init();
            select.curriculum.init();
            select.academicProgram.init();
            select.career.init();
        }
    };

    var action = {
        save: function (btn) {
            $(btn).addLoader();
            var formData = new FormData();

            formData.append("careerId", $("#career_select").val());
            formData.append("curriculumId", $("#curriculum_select").val());
            formData.append("cycle", $("#cycle_select").val());
            formData.append("group", $("#group_select").val());
            formData.append("term", $("#term_Select").val());
            var qty = 0;

            $("#data-table .vacants-input").each(function (index, element) {
                var vacants = $(element).val();
                qty += vacants;
                formData.append(`GroupsDetails[${index}].courseId`, $(element).data('id'));
                formData.append(`GroupsDetails[${index}].vacants`, vacants);
            });

            //if (qty > 0) {
            $.ajax({
                type: 'POST',
                url: `/admin/apertura-grupos/guardar`.proto().parseURL(),
                processData: false,
                contentType: false,
                data: formData,
                success: function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    //window.location.reload();
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
                complete: function () {
                    $(btn).removeLoader();
                }
            });
            //} else {
            //    toastr.error("Todos los grupos estan en cero", _app.constants.toastr.title.error);
            //    $(btn).removeLoader();
            //}
        }
    };

    var events = {
        onPrintReport: function () {
            $("#btn_vacancie_report").on("click", function () {
                var careerId = $("#career_select").val();
                var termId = $("#term_Select").val();
                var curriculumId = $("#curriculum_select").val();
                var academicYear = $("#cycle_select").val();

                var url = `/admin/apertura-grupos/reporte-cursos-vacantes-pdf?careerId=${careerId}&termId=${termId}&curriculumId=${curriculumId}&academicYear=${academicYear}`;
                window.open(url, "_blank");
            });

            $("#btn_enrolled_report").on("click", function () {
                var careerId = $("#career_select").val();
                var termId = $("#term_Select").val();
                var curriculumId = $("#curriculum_select").val();
                var academicYear = $("#cycle_select").val();

                var url = `/admin/apertura-grupos/reporte-cursos-matriculados-vacantes-pdf?careerId=${careerId}&termId=${termId}&curriculumId=${curriculumId}&academicYear=${academicYear}`;
                window.open(url, "_blank");
            });
        },
        init: function () {
            this.onPrintReport();
        }
    }


    return {
        init: function () {
            select.init();
            modal.init();
            $(".btn-search").on("click", function () {
                var group = $("#group_select").val();
                if (group == null) {
                    toastr.error("Debe seleccionar un grupo", _app.constants.toastr.title.error);
                    return false;
                }

                if (datatable.curriculum.object == null || datatable.curriculum.object == undefined) {
                    datatable.curriculum.init();
                    //$("#btn-save-div").show();
                } else {
                    datatable.curriculum.reload();
                }
            });
            $("#btn-save").on("click", function () {
                action.save($(this));
            });
            events.init();

        }
    };
}();

$(function () {
    InitApp.init();
});