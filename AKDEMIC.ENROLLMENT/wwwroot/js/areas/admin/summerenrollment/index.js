var InitApp = function () {

    var datatable = {
        sections: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/matricula-verano/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $(".select2-careers").val();
                        data.curriculumId = $(".select2-curriculums").val();
                        data.cycle = $(".select2-years").val();
                        data.search = $("#search").val();
                        data.programId = $(".select2-programs").val();
                        //data.courseId = $("#course_select").val();
                    }
                },
                columns: [
                    {
                        width: "50px",
                        title: "Ciclo",
                        data: "cycle"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: 'name'
                    },
                    {
                        orderable: false,
                        title: "Grupo",
                        data: 'group'
                    },
                    {
                        orderable: false,
                        title: "Escuela profesional",
                        data: 'career'
                    },
                    {
                        orderable: false,
                        title: "Programa",
                        data: 'program'
                    },
                    {
                        orderable: false,
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var url = `/admin/matricula-verano/${data.id}/editar`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon" title=""><i class="la la-edit"></i> Matricular</button> `;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                $("#btn-save").attr("disabled", true);
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        elements: {
            careers: ".select2-careers",
            curriculums: ".select2-curriculums",
            years: ".select2-years",
            academicProgram: ".select2-programs"
            //courses: ".select2-curriculums",
        },
        career: {
            init: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(select.elements.careers).select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        disabled: false
                    });

                    select.career.events();
                });
            },
            events: function () {
                $(select.elements.careers).on("change", function () {
                    var careerId = $(this).val();

                    if (careerId === null || careerId === _app.constants.guid.empty) {
                        $(select.elements.academicProgram).empty();
                        $(select.elements.curriculums).empty();
                        $(select.elements.years).empty();
                    }
                    else {
                        select.academicProgram.load(careerId);
                        select.curriculum.load(careerId);
                        //select.cycle.load();
                    }

                    datatable.sections.reload();
                });
            }
        },
        academicProgram: {
            init: function () {
                $(select.elements.academicProgram).select2({
                    placeholder: "Seleccione un programa",
                    disabled: true
                });

                select.academicProgram.events();
            },
            load: function (careerId) {
                $.ajax({
                    url: `/carrera/${careerId}/programas-academicos/v2/get`.proto().parseURL()
                }).done(function (data) {

                    $(select.elements.academicProgram).empty();

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $(select.elements.academicProgram).select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        disabled: false
                    }).trigger("change");

                });
            },
            events: function () {
                $(select.elements.academicProgram).on("change", function () {
                    //var academicProgramId = $(this).val();

                    //if (academicProgramId === null || academicProgramId === "" || academicProgramId === undefined)
                    //    $("#curriculum_select").empty();
                    //else {
                    //    //select.curriculum.load(academicProgramId);
                    //}

                    datatable.sections.reload();

                });
            }
        },
        curriculum: {
            init: function () {

                $(select.elements.curriculums).select2({
                    placeholder: "Seleccione un plan",
                    disabled: true
                });

                select.curriculum.events();

            },
            load: function (careerId) {
                $.ajax({
                    url: `/carreras/${careerId}/planes-estudio/get?onlyActive=true`.proto().parseURL()
                }).done(function (data) {

                    $(select.elements.curriculums).empty();


                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(select.elements.curriculums).select2({
                        placeholder: "Seleccione un plan",
                        data: data.items,
                        disabled: false
                    }).trigger("change");

                });
            },
            events: function () {
                $(select.elements.curriculums).on("change", function () {
                    select.cycle.load();

                    datatable.sections.reload();
                });
            }
        },
        cycle: {
            init: function () {
                $(select.elements.years).select2({
                    placeholder: "Seleccione un ciclo",
                    disabled: true
                });

                $(select.elements.years).on("change", function () {
                    datatable.sections.reload();
                });
            },
            load: function () {
                var careerId = $(select.elements.curriculums).val();

                $.ajax({
                    url: `/planes-estudio/${careerId}/niveles/get`.proto().parseURL()
                }).done(function (data) {
                    $(select.elements.years).empty();

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(select.elements.years).select2({
                        placeholder: "Seleccione un ciclo",
                        data: data.items,
                        disabled: false
                    });
                });
            }
        },
        init: function () {

            select.career.init();
            select.academicProgram.init();
            select.curriculum.init();
            select.cycle.init();

        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.sections.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.sections.init();
            select.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});