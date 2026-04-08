var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/reporte/alumnos-aptos/alumnos-activos".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.programId = $("#program_select").val();
                        data.cycle = $("#cycle_select").val();
                    },
                    dataSrc: ''
                },
                columns: [
                    {
                        data: "name",
                        title: "Condición del Estudiante"
                    },
                    {
                        data: "count",
                        title: "Estudiantes Aptos"
                    },
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        sanctioned: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/reporte/alumnos-aptos/alumnos-sancionados".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.programId = $("#program_select").val();
                        data.cycle = $("#cycle_select").val();
                    },
                    dataSrc: ''
                },
                columns: [
                    {
                        data: "name",
                        title: "Condición del Estudiante"
                    },
                    {
                        data: "count",
                        title: "Estudiantes Aptos"
                    },
                ]
            },
            init: function () {
                this.object = $("#sanctioned-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
    };

    var select = {
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });

                        datatable.students.reload();
                        datatable.sanctioned.reload();
                    } else {
                        datatable.students.reload();
                        datatable.sanctioned.reload();

                        select.career.load($("#faculty_select").val());
                    }
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una Escuela Profesional",
                    disabled: true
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
                        placeholder: "Seleccione una Escuela Profesional",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {

                    var careerId = $("#career_select").val();

                    if (careerId === _app.constants.guid.empty) {
                        $("#program_select").empty();
                        $("#program_select").select2({
                            placeholder: "Seleccione una Escuela Profesional",
                            disabled: true
                        });

                        datatable.students.reload();
                        datatable.sanctioned.reload();
                    } else {
                        datatable.students.reload();
                        datatable.sanctioned.reload();

                        select.program.load(careerId);
                    }
                });
            }
        },
        program: {
            init: function () {
                $("#program_select").select2({
                    placeholder: "Seleccione un Programa Académico",
                    disabled: true
                });

                select.program.events();
            },
            load: function (career) {
                $.ajax({
                    url: `/carrera/${career}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#program_select").empty();

                    $("#program_select").select2({
                        placeholder: "Seleccione un Programa Académico",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#program_select").on("change", function () {
                    datatable.students.reload();
                    datatable.sanctioned.reload();
                });
            }
        },
        cycle: {
            init: function () {
                $("#cycle_select").select2({
                    minimumResultsForSearch: 10
                })
                    .on("change", function () {
                        datatable.students.reload();
                        datatable.sanctioned.reload();
                    });
            }
        },
        init: function () {
            select.program.init();
            select.career.init();
            select.faculty.init();
            select.cycle.init();
        }
    };

    return {
        init: function () {
            select.init();
            datatable.sanctioned.init();
            datatable.students.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});