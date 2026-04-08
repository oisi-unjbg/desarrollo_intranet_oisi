var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/reporte/matricula-alumnos/segunda-escuela/alumnos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.term = $("#term_select").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.year = $("#year_select").val();
                        //data.type = $("#type_select").val();
                        data.cycle = $("#cycle_select").val();
                    }
                },
                order: [[3, "asc"]],
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        width: "50px"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty",
                        width: "250px"
                    },
                    {
                        title: "Escuela",
                        data: "career",
                        width: "250px"
                    },                
                    {
                        title: "Ciclo",
                        data: "academicYear"
                    },
                    {
                        title: "1ra Escuela",
                        data: "firstCareer"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var report = `/reporte/matricula-alumnos/reporte/${row.id}/${$("#term_select").val()}`.proto().parseURL();
                            return `<a href="${report}" class="btn btn-brand btn-sm m-btn m-btn--icon report" target="_blank"><span><i class="la la-file-text-o"></i><span> Ficha </span></span></a>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);
            },
            load: function () {
                datatable.students.object.ajax.reload();
            }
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

                    //table.load(null, null);
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        datatable.students.load();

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
        type: {
            init: function () {
                $.ajax({
                    url: ("/alumno/tipos/v2/get").proto().parseURL()
                }).done(function (data) {
                    $("#type_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    select.type.events();
                });
            },
            events: function () {
                $("#type_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        cycle: {
            init: function () {
                $("#cycle_select").select2({
                    minimumResultsForSearch: 10
                }).on("change", function () {
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
            select.type.init();
            select.cycle.init();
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