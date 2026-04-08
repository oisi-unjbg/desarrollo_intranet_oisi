var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                bInfo: true,
                ajax: {
                    url: "/reporte/alumnos-no-matriculados/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.year = $("#cycle_select").val();
                        data.excludeLastYear = $("#lastyear-switch").is(":checked");
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Plan",
                        data: "curriculum"
                    },
                    {
                        title: "Ciclo",
                        data: "year"
                    },
                    {
                        title: "Modalidad",
                        data: "condition"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/alumnos-no-matriculados/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        faculty: $("#faculty_select").val(),
                                        career: $("#career_select").val(),
                                        year: $("#cycle_select").val(),
                                        excludeLastYear: $("#lastyear-switch").is(":checked"),
                                        search: $("#search").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);

                                });
                        }
                    },
                    {
                        text: 'PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/alumnos-no-matriculados/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        faculty: $("#faculty_select").val(),
                                        career: $("#career_select").val(),
                                        year: $("#cycle_select").val(),
                                        excludeLastYear: $("#lastyear-switch").is(":checked"),
                                        search: $("#search").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);

                                });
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
        year: {
            init: function () {
                $("#cycle_select").select2({
                    placeholder: "Seleccione un ciclo"
                });

                $("#cycle_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();
            select.year.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.load();
            });

            $('#lastyear-switch').change(function () {
                datatable.students.load();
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