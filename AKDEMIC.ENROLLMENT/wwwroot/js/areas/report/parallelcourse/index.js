var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                //columnDefs: [
                //    { "orderable": false, "targets": [] }
                //],
                serverSide: false,
                ajax: {
                    url: "/reporte/alumnos-cursos-paralelos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                    }
                },
                order: [[1, "asc"]],
                columns: [
                    {
                        title: "Código",
                        data: "code",
                        width: "50px"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },
                    //{
                    //    data: "faculty",
                    //    width: "250px"
                    //},
                    {
                        title: "Escuela Profesional",
                        data: "career",
                        width: "250px"
                    },
                    {
                        title: "Ciclo",
                        data: "year"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            return `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-courses" data-object="${data.proto().encode()}"><span><i class="la la-eye"></i><span>Ver Cursos</span></span></button>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);

                $("#data-table").on("click", ".btn-courses", function (e) {

                    var object = $(this).data("object");
                    object = object.proto().decode();

                    $("#studentId").val(object.id);
                    $("#careerName").text(object.career);
                    $("#studentCode").text(object.code);
                    $("#studentName").text(object.name);


                    datatable.courses.load();
                });
            },
            load: function () {
                datatable.students.object.ajax.reload();
            }
        },
        courses: {
            object: null,
            options: {
                paging: false,
                ordering: false,
                serverSide: false,
                ajax: {
                    url: "/reporte/alumnos-cursos-paralelos/cursos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.studentId = $("#studentId").val();
                    }
                },
                columns: [
                    {
                        title: "Ciclo",
                        data: "year",
                        width: "50px"
                    },
                    {
                        title: "Cod.",
                        data: "code",
                        width: "70px"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Grupo",
                        data: "section",
                        width: "70px"
                    }
                ]
            },
            load: function () {
                if (datatable.courses.object !== undefined && datatable.courses.object !== null) {
                    this.object.clear().draw();
                    datatable.courses.object.ajax.reload();
                }
                else datatable.courses.object = $("#courses-table").DataTable(datatable.courses.options);

                this.object.columns.adjust();
                $("#courses-modal").modal("show");
            },
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }

                    datatable.students.init();

                    $("#term_select").on("change", function (e) {
                        datatable.students.load();
                    });
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.career.events();
                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una Escuela",
                            disabled: true
                        });
                    } else {
                        console.log(facultyId);
                        datatable.students.load();
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.students.load();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una Escuela"
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});