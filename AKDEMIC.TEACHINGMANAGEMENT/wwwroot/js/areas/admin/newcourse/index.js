var index = function () {

    var datatable = {
        object : null,
        options : {
            ajax: {
                url: `/admin/nuevotpm_cursos/get`,
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.termId = select.term.object.val();
                    data.areaCareerId = select.career.object.val();
                    data.curriculumId = select.curriculum.object.val();
                    data.academicProgramId = select.academicProgram.object.val();
                    data.cycle = select.cycles.object.val();
                    data.search = $("#search").val();
                }
            },
            columns: [
                {
                    data: "code",
                    title: "Código",
                    width: 80
                },
                {
                    data: "name",
                    title: "Curso"
                },
                {
                    data: "area",
                    title: "Área Curricular"
                },
                {
                    data: "program",
                    title: "Programa de Estudios"
                },
                {
                    data: "cycle",
                    title: "Ciclo",
                    width: 50
                },
                {
                    data: "type",
                    title: "Condición"
                },
                {
                    data: null,
                    title: "Opciones",
                    width: 200,
                    orderable: false,
                    render: function (row) {
                        var tmp = "";
                        if (row.canEdit) {
                            tmp += `<a href='/admin/nuevotpm_cursos/${row.id}/periodo/${select.term.object.val()}' class='btn btn-brand btn-sm m-btn m-btn--icon' title="Sílabo"><span><i class="la la-cog"></i><span>Gestionar</span></span></a>`;
                        } else {
                            tmp += '<button data-id="' + row.id + '" class="btn btn-brand btn-sm m-btn m-btn--icon btn-watch-detail" title="Sílabo"><span><i class="la la-cog"></i><span>Ver</span></span></button>';
                        }
                        return tmp;
                    }
                }
            ],
            initComplete: function () {
                $(":input").attr("disabled", false);
            }
        },
        reload: function () {
            $(":input").attr("disabled", true);
            if (datatable.object == null) {
                datatable.object = $("#ajax_data").DataTable(datatable.options);
            } else {
                datatable.object.ajax.reload(() => {
                    $(":input").attr("disabled", false);
                });
            }
        }
    }

    var select = {
        term: {
            object: $(".select2-terms"),
            load: function () {
                return new Promise((resolve, reject) => {
                    $.ajax({
                        url: "/periodos/get".proto().parseURL()
                    }).done(function (result) {
                        select.term.object.select2({
                            data: result.items
                        });
                        if (result.selected) {
                            select.term.object.val(result.selected).trigger("change");
                        }
                        resolve();
                    });
                })
            },
            init: function () {
                this.load();
            }
        },
        career: {
            object: $(".select2-careers"),
            load: function () {
                return new Promise((resolve, reject) => {
                    select.career.object.select2({
                        ajax: {
                            delay: 1000,
                            url: (`/carreras/get/v2`).proto().parseURL()
                        },
                        allowClear: true,
                        minimumInputLength: 0,
                        placeholder: "Seleccione escuela profesional"
                    });
                    resolve();
                })
            },
            onChange: function () {
                select.career.object.on("change", function () {
                    var careerId = $(this).val();
                    select.academicProgram.load(careerId);
                })
            },
            init: function () {
                this.onChange();
            }
        },
        academicProgram: {
            object: $(".select2-academicprograms"),
            load: function (careerId) {
                return new Promise((resolve, reject) => {
                    select.academicProgram.object.empty();
                    if (careerId !== null && careerId !== _app.constants.guid.empty && careerId !== undefined) {
                        $.ajax({
                            url: `/carrera/${careerId}/programas-academicos/get`.proto().parseURL()
                            //url: `/programas-por-plan?planId=${planId}`.proto().parseURL()
                        }).done(function (data) {
                            data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                            select.academicProgram.object.select2({
                                minimumResultsForSearch: -1,
                                data: data.items,
                                disabled: false
                            }).trigger("change");
                            resolve();
                        });
                    } else {
                        select.academicProgram.object.select2({
                            placeholder: "Seleccione un programa",
                            disabled: true
                        });
                        resolve();
                    }
                })
            },
            onChange: function () {
                select.academicProgram.object.on("change", function () {
                    var academicProgramId = $(this).val();
                    select.curriculum.load(academicProgramId);
                })
            },
            init: function () {
                this.onChange();
            }
        },
        curriculum: {
            object: $(".select2-curriculums"),
            load: function (academicProgramId) {
                return new Promise((resolve, reject) => {
                    select.curriculum.object.empty();
                    if (academicProgramId !== null && academicProgramId !== _app.constants.guid.empty && academicProgramId !== undefined) {
                        $.ajax({
                            url: `/planes-estudio/${academicProgramId}/programas-academicos/get`.proto().parseURL()
                        }).done(function (data) {
                            //data.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                            select.curriculum.object.select2({
                                minimumResultsForSearch: -1,
                                data: data,
                                disabled: false
                            }).trigger("change");
                            resolve();
                        });
                    } else {
                        select.curriculum.object.select2({
                            placeholder: "Seleccione un plan",
                            disabled: true
                        }).trigger("change");
                        resolve();
                    }
                })
            },
            onChange: function () {
                select.curriculum.object.on("change", function () {
                    var planId = $(this).val();
                    select.cycles.load(planId);
                })
            },
            init: function () {
                this.onChange();
            }
        },
        cycles: {
            object: $(".select2-cycles"),
            load: function (planId) {
                return new Promise((resolve, reject) => {
                    select.cycles.object.empty();
                    if (planId !== null && planId !== _app.constants.guid.empty && planId !== undefined) {
                        $.ajax({
                            url: `/planes-estudio/${planId}/niveles/get`.proto().parseURL()
                        }).done(function (data) {
                            data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                            select.cycles.object.select2({
                                minimumResultsForSearch: -1,
                                data: data.items,
                                disabled: false
                            });
                            resolve();
                        });
                    } else {
                        select.cycles.object.select2({
                            placeholder: "Seleccione un ciclo",
                            disabled: true
                        });
                        resolve();
                    }
                })
            }
        },
        init: function () {
            $(".btn-search").attr("disabled", true);
            mApp.block(".main_porlet_body", {
                message: "Cargando datos..."
            });

            Promise.all([
                this.term.load(),
                this.career.load(),
                this.academicProgram.load(),
                this.curriculum.load(),
                this.cycles.load()])
                .then(v => {
                    mApp.unblock(".main_porlet_body");
                    $(".btn-search").attr("disabled", false);

                    this.career.init();
                    this.academicProgram.init();
                    this.curriculum.init();
                });
        }
    }

    var events = {
        onSearchCourses: function () {
            $(".btn-search").on("click", function () {
                datatable.reload();
            })
        },
        init: function () {
            this.onSearchCourses();
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})