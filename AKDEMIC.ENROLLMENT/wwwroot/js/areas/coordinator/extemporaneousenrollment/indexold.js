var StudentTable = function () {
    var datatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: null
                }
            }
        },
        columns: [
            {
                field: "code",
                title: "Código"
            },
            {
                field: "name",
                title: "Estudiante"
            },
            {
                field: "career",
                title: "Escuela Profesional"
            },
            {
                field: "faculty",
                title: "Facultad"
            },
            {
                field: "academicYear",
                title: "Ciclo"
            },
            {
                field: "credits",
                title: "Créditos"
            },
            {
                field: "options",
                title: "Detalle",
                sortable: false,
                filterable: false,
                template: function (row) {
                    //return '<a class="btn btn-secondary btn-sm m-btn m-btn--icon detail" data-id="' + row.id + '"><span><i class="la la-edit"></i><span> Ver Detalle </span></span></a>' +
                    //' <a href="/admin/matricula/alumno/editar/' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>';
                    //' <a href="/admin/matricula/reporte/' + row.id + '" class="btn btn-secondary btn-sm m-btn m-btn--icon report"><span><i class="la la-edit"></i><span> Reporte </span></span></a>';

                    return '<a href="/admin/matricula/alumno/editar/' + row.id + '" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>' +
                    ' <a href="/admin/matricula/reporte/' + row.id + "/" + $("#select_term").val() + '" class="btn btn-secondary btn-sm m-btn m-btn--icon report"><span><i class="la la-pdf"></i><span> Reporte </span></span></a>';
                }
            }
        ]
    }

    return {
        loadTable: function (term, faculty, career, type) {

            var url = `/admin/matricula/alumnos/get?term=${term}`;
            if (faculty !== null) url = url + `&faculty=${faculty}`;
            if (career !== null) url = url + `&career=${career}`;

            url = url + `&type=${$("#type_select").val()}`;

            if (datatable !== undefined) datatable.destroy();
            options.data.source.read.url = url.proto().parseURL();

            datatable = $(".m-datatable").mDatatable(options);

            datatable
                .on("click", ".detail", function () {
                    var code = $(this).closest(".m-datatable__row").find("span")[0].innerHTML;
                    var name = $(this).closest(".m-datatable__row").find("span")[1].innerHTML;
                    var career = $(this).closest(".m-datatable__row").find("span")[2].innerHTML;
                    var faculty = $(this).closest(".m-datatable__row").find("span")[3].innerHTML;

                    $("#studentCode").html(code.toUpperCase());
                    $("#studentName").html(name.toUpperCase());
                    $("#careerName").html(career.toUpperCase());
                    $("#facultyName").html(faculty.toUpperCase());

                    $("#detail_modal").modal();
                    SectionTable.loadTable($(this).data("id"));
                });
        }
    };
}();

var SectionTable = function () {
    var sectionDataTable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: null
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
            {
                field: "Id",
                title: "#",
                sortable: false,
                width: 20,
                template: function (row, index) {
                    var id = index + 1;
                    return "<span>" + id + "</span>";
                }
            },
            {
                field: "code",
                title: "Curso"
            },
            {
                field: "course",
                title: "Nombre de la Asignatura"
            },
            {
                field: "section",
                title: "Sección"
            },
            {
                field: "credits",
                title: "Créditos"
            }
        ],
        translate: {
            records: {
                noRecords: "No tiene cursos matriculados"
            }
        }
    };

    return {
        loadTable: function (id) {
            options.data.source.read.url = ("/admin/matricula/alumnos/detalle/" + id + "/" + $("#select_term").val()).proto().parseURL();

            sectionDataTable = $("#data_sections").mDatatable(options);
        },
        destroyTable: function () {
            sectionDataTable.destroy();
        }
    };
}();

var TermSelect = function () {
    var select2Initializer = function () {
        $.ajax({
            url: ("/periodos/get").proto().parseURL()
        }).done(function (data) {
            $("#select_term").select2({
                data: data.items
            });

            if (data.selected !== null) {
                $("#select_term").val(data.selected);
                $("#select_term").trigger("change.select2");
            }

            StudentTable.loadTable($("#select_term").val());

            $("#select_term").on("change", function (e) {
                StudentTable.loadTable($("#select_term").val());
            });
        });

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

                    select.career.init();

                    select.career.events();
                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        StudentTable.loadTable($("#select_term").val(), null, null);

                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });
                    } else {
                        StudentTable.loadTable($("#select_term").val(), facultyId, null);
                        select.career.load($("#faculty_select").val());
                    }
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: (`/facultades/${faculty}/carreras/get`).proto().parseURL()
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
                    var facultyId = $("#faculty_select").val();
                    var careerId = $("#career_select").val();

                    if (careerId === _app.constants.guid.empty) StudentTable.loadTable($("#select_term").val(), facultyId, null);
                    else StudentTable.loadTable($("#select_term").val(), facultyId, careerId);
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
                    var facultyId = $("#faculty_select").val();
                    var careerId = $("#career_select").val();
                    var typeId = $("#type_select").val();

                    StudentTable.loadTable($("#select_term").val(), facultyId, careerId, typeId);
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.type.init();
        }
    }

    return {
        init: function () {
            select2Initializer();

            select.init();

            $("#detail_modal").on("hidden.bs.modal", function () {
                SectionTable.destroyTable();
            });
        }
    };
}();

jQuery(document).ready(function () {
    TermSelect.init();
});