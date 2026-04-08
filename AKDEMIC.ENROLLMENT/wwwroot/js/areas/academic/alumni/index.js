var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/academico/egresados/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },
                    {
                        title: "Primera Matrícula",
                        data: "firstEnrollmentDate"
                    },
                    {
                        title: "Periodo de Egreso",
                        data: "graduationTerm"
                    },
                    {
                        title: "Nota",
                        data: "grade"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Excel',
                    action: function () {
                        $.fileDownload(`/academico/egresados/reporte-excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    faculty: $("#faculty_select").val(),
                                    career: $("#career_select").val()
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                            console.log("entro");
                        })
                            .fail(function () { alert('File download failed!'); })
                            .always(function () {
                                console.log("always");
                            });
                    }
                }]
            }            ,
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);
            },
            load: function () {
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

                    select.career.events();
                    select.faculty.events();

                    datatable.students.init();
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
            select.faculty.init();
            select.career.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.object.ajax.reload();
            });
        }
    };

    return {
        init: function () {
            select.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});