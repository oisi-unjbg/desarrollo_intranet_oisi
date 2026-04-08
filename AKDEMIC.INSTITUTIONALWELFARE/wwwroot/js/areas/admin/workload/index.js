
var Workload = function () {
    var coursesDatatable = null;
    var studentsDatatable = null;
    var evaluationsDatatable = null;

    var subTableFunction = function (e) {
        var subDatatable = $("<div/>").attr("id", "child_data_local_" + e.data.id).appendTo(e.detailCell).mDatatable({
            data: {
                type: "remote",
                source: {
                    read: {
                        url: `/admin/carga-lectiva/${$(".select2-teachers").val()}/cursos/${e.data.id}/secciones/get`.proto().parseURL()
                    }
                }
            },
            sortable: false,
            pagination: false,
            columns: [
                {
                    field: "code",
                    title: "Sección",
                    textAlign: "center"
                },
                {
                    field: "studentsCount",
                    title: "N° de Alumnos",
                    textAlign: "center"
                },
                {
                    field: "Id",
                    title: "Alumnos",
                    template: function (row) {
                        return `<button data-sectionid="${row.id}" data-courseid="${e.data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-students"><span><i class="la la-edit students"></i><span> Alumnos </span></span></button>`;
                    }
                },
                {
                    field: "Id2",
                    title: "Evaluaciones",
                    template: function (row) {
                        return `<button data-sectionid="${row.id}" data-courseid="${e.data.id}" class="btn btn-success btn-sm m-btn m-btn--icon btn-evaluations"><span><i class="la la-edit evaluations"></i><span> Evaluaciones </span></span></button>`;
                    }
                }
            ]
        });

        subDatatable.on("click", ".btn-students",
            function () {
                var courseId = $(this).data("courseid");
                var sectionId = $(this).data("sectionid");
                $("#students_modal").one("shown.bs.modal",
                    function () {
                        datatable.students.init(sectionId, courseId);
                    });
                $("#students_modal").one("hidden.bs.modal",
                    function () {
                        datatable.students.destroy();
                    });
                $("#students_modal").modal("show");
            });

        subDatatable.on("click", ".btn-evaluations",
            function () {
                var courseId = $(this).data("courseid");
                var sectionId = $(this).data("sectionid");
                $("#evaluations_modal").one("shown.bs.modal",
                    function () {
                        datatable.evaluations.init(sectionId, courseId);
                    });
                $("#evaluations_modal").one("hidden.bs.modal",
                    function () {
                        datatable.evaluations.destroy();
                    });
                $("#evaluations_modal").modal("show");
            });
    };

    var courseSettings = {
        data: {
            type: "remote",
            source: {
                read: {
                    url: ""
                }
            }
        },
        detail: {
            title: "Cargar subtablas",
            content: subTableFunction
        },
        sortable: false,
        pagination: false,
        columns: [
            {
                field: "id",
                title: "",
                sortable: false,
                width: 20,
                textAlign: "center"
            },
            {
                field: "code",
                title: "Código",
                textAlign: "center"
            },
            {
                field: "name",
                title: "Curso"
            },
            {
                field: "courseType.name",
                title: "Tipo",
                textAlign: "center"
            },
            {
                field: "areaCareer",
                title: "Área o Carrera"
        }
        ]
    };

    var studentsSettings = {
        data: {
            type: "remote",
            source: {
                read: {
                    url: ""
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
            {
                field: "user.userName",
                title: "Código",
                width: 80
            },
            {
                field: "user.fullName",
                title: "Alumno"
            },
            {
                field: "career.name",
                title: "Carrera"
            }
        ]
    };

    var evaluationsSettings = {
        data: {
            type: "remote",
            source: {
                read: {
                    url: ""
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
            {
                field: "name",
                title: "Evaluación"
            },
            {
                field: "taken",
                title: "Tomada",
                width: 80,
                textAlign: "center",
                template: function(row) {
                    if (row.taken) return "Si";
                    else return "No";
                }
            }
        ]
    };

    var datatable = {
        courses: {
            init: function (teacherId) {
                if (coursesDatatable !== null) {
                    coursesDatatable.destroy();
                    coursesDatatable = null;
                }
                courseSettings.data.source.read.url = `/admin/carga-lectiva/${teacherId}/cursos/get`.proto().parseURL();
                coursesDatatable = $("#workload_table").mDatatable(courseSettings);
            }
        },
        students: {
            init: function(sectionId, courseId) {
                this.destroy();
                studentsSettings.data.source.read.url = `/admin/carga-lectiva/${$(".select2-teachers").val()}/cursos/${courseId}/secciones/${sectionId}/alumnos/get`.proto().parseURL();
                studentsDatatable = $("#students_table").mDatatable(studentsSettings);
            },
            destroy: function() {
                if (studentsDatatable !== null) {
                    studentsDatatable.destroy();
                    studentsDatatable = null;
                }
            }
        },
        evaluations: {
            init: function(sectionId, courseId) {
                this.destroy();
                evaluationsSettings.data.source.read.url = `/admin/carga-lectiva/${$(".select2-teachers").val()}/cursos/${courseId}/secciones/${sectionId}/evaluaciones/get`.proto().parseURL();
                evaluationsDatatable = $("#evaluations_table").mDatatable(evaluationsSettings);
            },
            destroy: function() {
                if (evaluationsDatatable !== null) {
                    evaluationsDatatable.destroy();
                    evaluationsDatatable = null;
                }
            }
        }
    };

    var events = {
        init: function() {
            
        }
    }

    var select2 = {
        init: function () {
            //this.teachers.init();
            $("#faculty-filter-1").on("change", function () {
                select2.careers.filter1($(this).val());
            });

            $("#career-filter-1").on("change", function () {
                select2.teachers.filter1($("#faculty-filter-1").val(), $(this).val());
            });

            $.ajax({
                url: ("/facultades/get").proto().parseURL()
            }).done(function (result) {
                mApp.unblockPage();
                $(".select2-faculties").select2({
                    data: result.items,
                    placeholder: "Facultad"
                }).trigger("change");
            });
        },
        careers: {
            filter1: function (facultyId) {
                mApp.blockPage();
                $.ajax({
                    url: ("/carreras/get?fid=" + facultyId).proto().parseURL()
                }).done(function (result) {
                    mApp.unblockPage();
                    $("#career-filter-1").empty();
                    $("#career-filter-1").select2({
                        data: result.items,
                        placeholder: "Carrera"
                    }).trigger("change");
                });
            }
        },
        teachers: {
            filter1: function (facultyId, carrerId) {
                mApp.blockPage();
                $.ajax({
                    url: (`/profesores/get/${facultyId}/${carrerId}`.proto().parseURL())
                }).done(function (result) {
                    mApp.unblockPage();
                    $("#teacher-filter-1").empty();
                    $("#teacher-filter-1").select2({
                        data: result.items,
                        placeholder: "Docente"
                    }).on("change",
                        function () {
                            datatable.courses.init($(this).val());
                        }).trigger("change");
                });
            }
            //init: function () {
            //    $.ajax({
            //        url: "/profesores/get".proto().parseURL()
            //    }).done(function (result) {
            //        $(".select2-teachers").select2({
            //            data: result.items
            //        }).on("change",
            //            function () {
            //                datatable.courses.init($(this).val());
            //            }).trigger("change");
            //    });
            //}
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
        }
    }
}();

jQuery(document).ready(function () {
    Workload.init();
});