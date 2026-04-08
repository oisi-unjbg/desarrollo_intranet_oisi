var InitApp = function () {

    var datatable = {
        academicPrograms: {
            object: null,
            options: {
                //bInfo: true,
                //columnDefs: [
                //    { "orderable": false, "targets": [] }
                //],
                serverSide: false,
                ajax: {
                    url: "/reporte/programa-academico/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.termId = $("#term_select").val();
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.academicProgramId = $("#academicProgram_select").val();
                        data.curriculumId = $("#curriculum_select").val();

                        //data.search = $("#search").val();
                    }
                },
                columns: [
                    //{
                    //    title: "Facultad",
                    //    data: "faculty",
                    //    width: "250px"
                    //},
                    {
                        title: "Escuela profesional",
                        data: "group",
                        //width: "250px"
                    },
                    {
                        title: "Programa académico",
                        data: "name"
                    },
                    {
                        title: "N° estudiantes",
                        data: "students"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            return `<button data-id="${row.id}" data-curriculum="${row.curriculumId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail"><span><i class="la la-eye"></i><span> Matriculados </span></span></button>`;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: 'group'
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: 0
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Reporte PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reporte/programa-academico/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        facultyId: $("#faculty_select").val(),
                                        careerId: $("#career_select").val(),
                                        academicProgramId: $("#academicProgram_select").val(),
                                        curriculumId: $("#curriculum_select").val(),
                                        //searchValue: $("#search").val(),
                                        //academicYear: $("#academicyear_select").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                                console.log("entro");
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
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table").on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    var curriculumId = $(this).data("curriculum");

                    $("#programId").val(id);
                    $("#curriculumId").val(curriculumId);

                    datatable.students.load();

                    $("#students-modal").modal("toggle");
                });
            },
            load: function () {
                if (this.object == null) {
                    this.init();
                }
                else
                    this.object.ajax.reload();
            }
        },
        students: {
            object: null,
            options: {
                info: true,
                pageLength: 20,
                ajax: {
                    url: "/reporte/programa-academico/estudiantes/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.academicProgramId = $("#programId").val();
                        data.curriculumId = $("#curriculumId").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    }                  
                ]
            },
            init: function () {
                this.object = $("#student-table").DataTable(this.options);
            },
            load: function () {
                //if (this.object == null) this.init();
                //else {
                //    this.object.clear();
                //    //this.object.ajax.reload();
                //}

                if (this.object != null) {
                    this.object.destroy();
                    $('#student-table').empty();
                }
                //else
                console.log(this.object);

                this.init();
            }
        },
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

                //$.fileDownload(`/reporte/programa-academico/reporte-pdf`.proto().parseURL(),
                //    {
                //        httpMethod: 'GET',
                //        data: {
                //            termId: $("#term_select").val(),
                //            facultyId: $("#faculty_select").val(),
                //            careerId: $("#career_select").val(),
                //            academicProgramId: $("#academicProgram_select").val(),
                //            curriculumId: $("#curriculum_select").val(),
                //            //searchValue: $("#search").val(),
                //            //academicYear: $("#academicyear_select").val()
                //        },
                //        successCallback: function () {
                //            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                //        }
                //    }
                //).done(function () {
                //    console.log("entro");
                //})
                //    .fail(function () { alert('File download failed!'); })
                //    .always(function () {
                //        console.log("always");
                //    });

                datatable.academicPrograms.load();

            });
        }
    };

    return {
        init: function () {
            findButton.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});



