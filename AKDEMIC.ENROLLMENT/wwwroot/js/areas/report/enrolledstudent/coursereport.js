var InitApp = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/matricula-alumnos/curso/datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.academicProgramId = $("#academicProgram_select").val();
                        data.curriculumId = $("#curriculum_select").val();
                        data.searchValue = $("#search").val();
                        data.academicYear = $("#academicyear_select").val();
                    }
                },
                pageLength: 50,
                order: [[0, "asc"]],
                orderable: [],
                columns: [
                    {
                        title: "Ciclo",
                        data: "academicYear"
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Programa Academico",
                        data: "academicProgram"
                    },
                    {
                        orderable: false,
                        title: "N° Estudiantes",
                        data: "students"
                    },
                    {
                        title: "Opciones",
                        orderable: false,
                        data: null,
                        render: function (data) {
                            var detailUrl = `/reporte/matricula-alumnos/curso/${data.id}/matriculados`;

                            var template = "";
                            //Detail
                            template += `<a href="${detailUrl}" target="_blank"`;
                            template += "class='btn btn-primary m-btn btn-sm m-btn--icon'>";
                            template += "<span><i class='la la-eye'></i><span>Detalle</span></span></a> ";
                            //PDF
                            template += "<button ";
                            template += "class='btn btn-success ";
                            template += "m-btn btn-sm m-btn--icon btn-report' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-file-pdf-o'></i><span>PDF</span></span></button> ";

                            //Excel
                            template += "<button ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-report-excel' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-file-excel-o'></i><span>Excel</span></span></button> ";
                            return template;
                        }
                    }
                ],

                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/matricula-alumnos/curso/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        facultyId: $("#faculty_select").val(),
                                        careerId: $("#career_select").val(),
                                        academicProgramId: $("#academicProgram_select").val(),
                                        curriculumId: $("#curriculum_select").val(),
                                        searchValue: $("#search").val(),
                                        academicYear: $("#academicyear_select").val()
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
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-detail', function () {
                    var id = $(this).data("id");
                    window.location.href = `/reporte/matricula-alumnos/curso/${id}/matriculados`;
                });
                $("#data-table").on('click', '.btn-report', function () {
                    var id = $(this).data("id");
                    $(this).addLoader();
                    var url = `/reporte/matricula-alumnos/curso/${id}/matriculados/pdf`;

                    window.open((url).proto().parseURL(), "_blank");
                    $(this).removeLoader();
                });
                $("#data-table").on('click', '.btn-report-excel', function () {
                    var id = $(this).data("id");
                    $(this).addLoader();
                    var url = `/reporte/matricula-alumnos/curso/${id}/matriculados/excel`;

                    window.open((url).proto().parseURL(), "_blank");
                    $(this).removeLoader();
                });
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.faculties.init();
            this.careers.init();
            this.academicPrograms.init();
            this.curriculums.init();
            this.academicyears.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#term_select").on("change", function () {
                    select2.academicPrograms.load();
                });
            }
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (data) {
                    $("#faculty_select").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    select2.careers.load();
                    select2.academicPrograms.reset();
                    select2.curriculums.reset();
                    select2.academicyears.reset();
                });
            }
        },
        careers: {
            init: function () {
                $("#career_select").select2();
                this.events();
            },
            load: function () {
                $("#career_select").empty();
                $("#career_select").html('<option value="0" selected>TODAS</option>');
                $.ajax({
                    url: `/facultades/${$("#faculty_select").val()}/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    $("#career_select").select2({
                        data: data.items
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    select2.academicPrograms.load();
                    select2.academicyears.load();

                    if ($("#career_select").val() == 0) {
                        select2.curriculums.reset();
                    }
                    //else {
                    //    select2.curriculums.load();
                    //}
                });
            }
        },
        academicPrograms: {
            init: function () {
                $("#academicProgram_select").select2();
                this.events();
            },
            reset: function () {
                $("#academicProgram_select").empty();
                $("#academicProgram_select").html('<option value="0" selected>TODOS</option>');
            },
            load: function () {
                this.reset();
                $.ajax({
                    url: ("/reporte/matricula-alumnos/programas-academicos/get").proto().parseURL(),
                    data: {
                        careerId: $("#career_select").val(),
                        termId: $("#term_select").val()
                    }
                }).done(function (data) {
                    $("#academicProgram_select").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#academicProgram_select").on("change", function () {
                    if ($("#academicProgram_select").val() == 0) {
                        select2.curriculums.reset();
                    }
                    else {
                        select2.curriculums.load();
                    }
                });
            }
        },
        curriculums: {
            init: function () {
                $("#curriculum_select").select2();
            },
            reset: function () {
                $("#curriculum_select").empty();
                $("#curriculum_select").html('<option value="0" selected>TODOS</option>');
            },
            load: function () {
                this.reset();
                $.ajax({
                    url: ("/carreras/planes-estudio/v2/get").proto().parseURL(),
                    data: {
                        careerId: $("#career_select").val(),
                        academicProgramId: $("#academicProgram_select").val()
                    }
                }).done(function (data) {
                    $("#curriculum_select").select2({
                        data: data.items
                    });
                });
            }
        },
        academicyears: {
            init: function () {
                $("#academicyear_select").select2();
            },
            reset: function () {
                $("#academicyear_select").empty();
                $("#academicyear_select").html('<option value="NULL" selected>TODOS</option>');
            },
            load: function () {
                this.reset();
                $.ajax({
                    url: `/carreras/${$("#career_select").val()}/curriculum/niveles/get`.proto().parseURL()
                }).done(function (data) {
                    $("#academicyear_select").select2({
                        data: data.items
                    });
                });
            }
        }
    };

    var findButton = {
        init: function () {
            $(".btn-find").on("click", function () {
                if (datatable.report.object == null) {
                    datatable.report.init();
                    $("#searchContainer").css("display", "block");
                } else {
                    datatable.report.reload();
                }
            });
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        }
    };

    return {
        init: function () {
            search.init();
            findButton.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});



