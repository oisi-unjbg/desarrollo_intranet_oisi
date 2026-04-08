var InitApp = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/cambio-seccion/secciones/datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.academicProgramId = $("#academicProgram_select").val();
                        data.curriculumId = $("#curriculum_select").val();
                        data.searchValue = $("#search").val();
                        data.studentSectionStatus = 0;
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Seccion",
                        data: "section"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Programa Academico",
                        data: "academicProgram"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                            //Detail
                            template += "<a ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-detail' ";
                            template += `href='/admin/cambio-seccion/cambio-periodos-antiguos/seccion/${data.id}/matriculados'>`;
                            template += "<span><i class='la la-edit'></i><span>Detalle</span></span></a> ";

                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.faculties.init();
            this.careers.init();
            this.academicPrograms.init();
            this.curriculums.init();

        },
        terms: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected).trigger("change");
                    }
                });
            }
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (data) {
                    $("#faculty_select").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    select2.careers.load();
                    select2.academicPrograms.reset();
                    select2.curriculums.reset();
                });
            }
        },
        careers: {
            init: function () {
                $("#career_select").select2();
                this.events();
            },
            load: function () {
                $("#career_select").empty();
                $("#career_select").html('<option value="0" selected>TODAS</option>');
                $.ajax({
                    url: `/facultades/${$("#faculty_select").val()}/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    $("#career_select").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    select2.academicPrograms.load();
                    select2.curriculums.load();
                });
            }
        },
        academicPrograms: {
            init: function () {
                $("#academicProgram_select").select2();
            },
            reset: function () {
                $("#academicProgram_select").empty();
                $("#academicProgram_select").html('<option value="0" selected>TODAS</option>');
            },
            load: function () {
                this.reset();
                $.ajax({
                    url: ("/reporte/matricula-alumnos/programas-academicos/get").proto().parseURL(),
                    data: {
                        careerId: $("#career_select").val()
                    }
                }).done(function (data) {
                    $("#academicProgram_select").select2({
                        data: data
                    });
                });
            }
        },
        curriculums: {
            init: function () {
                $("#curriculum_select").select2();
            },
            reset: function () {
                $("#curriculum_select").empty();
                $("#curriculum_select").html('<option value="0" selected>TODAS</option>');
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/planes-estudio/v2/get").proto().parseURL(),
                    data: {
                        careerId: $("#career_select").val()
                    }
                }).done(function (data) {
                    $("#curriculum_select").select2({
                        data: data.items
                    });
                });
            }
        }
    };

    var findButton = {
        init: function () {
            $(".btn-find").on("click", function () {
                if (datatable.report.object == null) {
                    datatable.report.init();
                    $("#searchContainer").css("display", "block");
                } else {
                    datatable.report.reload();
                }
            });
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        }
    };

    return {
        init: function () {
            search.init();
            findButton.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});



