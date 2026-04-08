var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {                
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],          
                ajax: {
                    url: "/coordinador-academico/alumnos-segun-condicion/alumnos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.term = $("#term_select").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.year = $("#year_select").val();
                        data.type = $("#type_select").val();
                        data.academicProgramId = $("#academic_program_select").val();
                    }
                },
                columns: [
                    {
                        data: "faculty"
                    },
                    {
                        data: "career"
                    },
                    {
                        data: "code"
                    },
                    {
                        data: "name"
                    },
                    {
                        data: "academicYear"
                    },
                    {
                        data: "credits"
                    }
                ],
                //dom: 'Bfrtip',
                //buttons: [
                //    'csv', 'excel', 'pdf'
                //],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Excel',
                    action: function () {
                        $.fileDownload(`/coordinador-academico/alumnos-segun-condicion/reporte-excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    term: $("#term_select").val(),
                                    faculty: $("#faculty_select").val(),
                                    career: $("#career_select").val(),
                                    year: $("#year_select").val(),
                                    type: $("#type_select").val(),
                                    academicProgramId: $("#academic_program_select").val()    
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                            console.log("entro");
                        })
                            .fail(function () { alert('Falló la descarga del archivo!'); })

                            .always(function () {
                                console.log("always");
                            });
                    }
                }]
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);
            },
            load: function () {

                //console.log("entro");
                //datatable.students.object.draw();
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
                        minimumResultsForSearch: -1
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
                            placeholder: "Seleccione una facultad",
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
                    placeholder: "Seleccione una facultad"
                });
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
                        minimumResultsForSearch: -1,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    var careerId = $("#career_select").val();

                    if (careerId === _app.constants.guid.empty) {
                        datatable.students.load();

                        $("#academic_program_select").empty();
                        $("#academic_program_select").select2({
                            placeholder: "Seleccione un programa académico",
                            disabled: true
                        });
                    } else {                        
                        datatable.students.load();
                        select.academic_program.load($("#career_select").val());
                    }
                });
                $("#career_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        academic_program: {
            init: function () {
                $("#academic_program_select").select2({
                    placeholder: "Seleccione un programa académico"
                });
            },
            load: function (career) {
                $.ajax({
                    url: `/carrera/${career}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#academic_program_select").empty();
                    $("#academic_program_select").select2({
                        placeholder: "Seleccione una programa académico",
                        data: data.items,
                        minimumResultsForSearch: -1,
                        disabled: false
                    });

                    });
                $("#academic_program_select").on("change", function () {
                    datatable.students.load();
                });
            },
            events: function () {
                $("#academic_program_select").on("change", function () {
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
                        minimumResultsForSearch: -1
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
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
            select.academic_program.init();
            select.type.init();
        }
    };

    return {
        init: function () {
            //datatable.students.init();
            select.init();
        }
    };
}();

jQuery(document).ready(function () {
    //TermSelect.init();

    InitApp.init();
});