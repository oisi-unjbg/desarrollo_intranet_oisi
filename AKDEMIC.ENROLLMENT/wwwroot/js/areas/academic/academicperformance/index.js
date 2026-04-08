var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/academico/rendimiento-academico/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.term = $("#term_select").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                    }
                },
                columns: [
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Invictos",
                        data: "unbeaten"
                    },
                    {
                        title: "%",
                        data: "unbeatenPercentage"
                    },
                    {
                        title: "1 Curso Jalado",
                        data: "oneDisapprovedCourse"
                    },
                    {
                        title: "%",
                        data: "oneDisapprovedCoursePercentage"
                    },
                    {
                        title: "2 Cursos Jalados",
                        data: "twoDisapprovedCourse"
                    },
                    {
                        title: "%",
                        data: "twoDisapprovedCoursePercentage"
                    },
                    {
                        title: "3 o más",
                        data: "threeDisapprovedCourse"
                    },
                    {
                        title: "%",
                        data: "threeDisapprovedCoursePercentage"
                    },
                    {
                        title: "Reservados",
                        data: "reserve"
                    },
                    {
                        title: "%",
                        data: "reservePercentage"
                    },
                    {
                        title: "Total",
                        data: "total"
                    },
                ],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Excel',
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                        $.fileDownload(`/academico/rendimiento-academico/reporte-excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    term: $("#term_select").val(),
                                    faculty: $("#faculty_select").val(),
                                    career: $("#career_select").val()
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
                //{
                //    text: 'PDF',
                //    action: function () {
                //        var button = $(this)[0].node;
                //        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                //        $.fileDownload(`/academico/alumnos-3ra-matricula/reporte-pdf`.proto().parseURL(),
                //            {
                //                httpMethod: 'GET',
                //                data: {
                //                    term: $("#term_select").val(),
                //                    faculty: $("#faculty_select").val(),
                //                    career: $("#career_select").val()
                //                },
                //                successCallback: function () {
                //                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                //                }
                //            }
                //        ).done(function () {
                //        })
                //            .fail(function () {
                //                toastr.error("Error al descargar el archivo", "Error");
                //            })
                //            .always(function () {
                //                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                //            });
                //    }
                //    }
                ]
            },
            init: function () {
                this.object = $("#students_table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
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
                        datatable.students.reload();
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
                    } else {
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.students.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una escuela"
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
                    datatable.students.reload();
                });
            }
        },
        init: function () {
            select.term.init();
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