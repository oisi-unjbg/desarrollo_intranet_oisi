var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/academico/alumnos-4ta-matricula/get".proto().parseURL(),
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
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },

                    //{
                    //    title: "Facultad",
                    //    data: "faculty"
                    //},
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },

                    {
                        title: "Ciclo",
                        data: "academicYear"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Intento",
                        data: "try"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Teléfono",
                        data: "phone"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "120px",
                        render: function (data) {
                            return `<button class="btn btn-brand btn-sm m-btn m-btn--icon btn-history" data-student="${data.studentId}" data-course="${data.courseId}"><span><i class="la la-eye"></i><span> Historial </span></span></button>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Excel',
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(`/academico/alumnos-4ta-matricula/reporte-excel`.proto().parseURL(),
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
                {
                    text: 'PDF',
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(`/academico/alumnos-4ta-matricula/reporte-pdf`.proto().parseURL(),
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
                }]
            },
            init: function () {
                this.object = $("#students_table").DataTable(this.options);

                this.object.on("click", ".btn-history", function () {
                    var student = $(this).data("student");
                    var course = $(this).data("course");

                    $("#studentId").val(student);
                    $("#courseId").val(course);

                    datatable.history.load();
                    $("#history-modal").modal("toggle");
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        history: {
            object: null,
            options: {
                serverSide: false,
                paging: false,
                ordering: false,
                ajax: {
                    url: `/academico/alumnos-4ta-matricula/historial/get`.proto().parseURL(),
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.studentId = $("#studentId").val();
                        data.courseId = $("#courseId").val();
                    }
                },
                orderable: [],
                columns: [
                    {
                        title: "#",
                        data: "try"
                    },
                    {
                        title: "Periodo",
                        data: "term"
                    },
                    {
                        title: "Nota",
                        data: "grade"
                    }
                ]
            },
            load: function () {
                if (this.object != null) {
                    this.object.ajax.reload();
                }
                else
                    this.object = $("#history-table").DataTable(this.options);
            }
        },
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
            this.term.init();
            this.faculty.init();
            this.career.init();
        }
    };

    return {
        init: function () {
            //datatable.students.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});