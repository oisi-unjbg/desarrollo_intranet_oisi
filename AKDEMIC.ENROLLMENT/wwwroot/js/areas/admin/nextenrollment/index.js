var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/proxima-matriculas/proximos-alumnos-matriculados/get`.proto().parseURL(),
                data: function (data) {
                    data.search = "";
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                    data.academicyear = $("#select_academicyear").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional",
                        orderable: false
                    },
                    {
                        data: "faculty",
                        title: "Facultad",
                        orderable: false
                    },
                    {
                        data: "academicYear",
                        title: "Ciclo"
                    }
                ]
            }),
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        }
    };

    var select = {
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

                    datatable.students.init();
                    select.academicyear.load();
                    select.faculty.events();

                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();
                    $("#career_select").val("");
                    $("#select_academicyear").val("");

                    if (facultyId === _app.constants.guid.empty) {
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una escuela",
                            disabled: true
                        });
                    } else {
                        select.career.load(facultyId);
                    }
                    select.academicyear.load();
                    datatable.students.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
                select.career.events();
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    $("#select_academicyear").val("");
                    select.academicyear.load();
                    datatable.students.reload();
                });
            }
        },
        academicyear: {
            init: function () {
                $("#select_academicyear").select2({
                    placeholder: "Seleccione un ciclo",
                    minimumResultsForSearch: 10
                });

                select.academicyear.events();
            },
            load: function () {
                $.ajax({
                    url: `/admin/proxima-matriculas/ciclos/get`.proto().parseURL(),
                    data: {
                        faculty: $("#faculty_select").val(),
                        career: $("#career_select").val()
                    }
                }).done(function (data) {
                    $("#select_academicyear").empty();
                    $("#select_academicyear").select2({
                        placeholder: "Seleccione un ciclo",
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            },
            events: function () {
                $("#select_academicyear").on("change", function () {
                    datatable.students.reload();  
                });
            }
        },
        init: function () {
            this.academicyear.init();
            this.faculty.init();
            this.career.init();
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});