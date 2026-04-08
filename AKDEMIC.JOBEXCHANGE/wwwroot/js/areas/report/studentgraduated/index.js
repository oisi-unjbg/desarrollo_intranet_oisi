var InitApp = function () {
    var datatable = {
        studentGraduated: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/egresados/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.userName = $("#userName").val();
                        data.dni = $("#dni").val();
                        data.fullName = $("#fullName").val();
                        data.studentState = $("#studentState").val();
                        data.facultyId = $("#faculties").val();
                        data.careerId = $("#careers").val();
                        data.academicProgramId = $("#academicPrograms").val();
                        data.admissionTermId = $("#admissionTerms").val();
                        data.graduationTermId = $("#graduationTerms").val();
                        data.graduationYear = $("#graduationYear").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "userName"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Facultad",
                        data: "facultyName"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "careerName"
                    },
                    {
                        title: "Programa Académico/Especialidad",
                        data: "academicProgramName"
                    },
                    {
                        title: "Plan Curricular",
                        data: "curriculumCode"
                    },
                    {
                        title: "Nivel de Estudio",
                        data: "studentState"
                    },
                    {
                        title: "Código Sede",
                        data: "campusCode"
                    },
                    {
                        title: "Sede",
                        data: "campusName"
                    },
                    {
                        title: "Periodo de Ingreso",
                        data: "admissionTermName"
                    },
                    {
                        title: "Modalidad de ingreso",
                        data: "admissionTypeName"
                    },
                    {
                        title: "Periodo lectivo 1ra matrícula",
                        data: "firstEnrollmentTermName"
                    },
                    {
                        title: "Fecha de 1ra matrícula",
                        data: "firstEnrollmentDate"
                    },
                    {
                        title: "Periodo de Egreso",
                        data: "graduationTermName"
                    },
                    {
                        title: "Fecha de Egreso",
                        data: "graduationTermEndDate"
                    },
                    {
                        title: "Nota promedio de egreso",
                        data: "weightedAverageCumulative"
                    },
                    {
                        title: "Total de Créditos aprobados",
                        data: "totalApprovedCredits"
                    },
                    {
                        title: "Sexo",
                        data: "sex"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Correo Electrónico",
                        data: "email"
                    },
                    {
                        title: "Dirección",
                        data: "address"
                    },
                    {
                        title: "Departamento",
                        data: "department"
                    },
                    {
                        title: "Provincia",
                        data: "province"
                    },
                    {
                        title: "Distrito",
                        data: "district"
                    },
                    {
                        title: "CV",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.fileUrl != null) {
                                template += `<a `;
                                template += `href='/documentos/${data.fileUrl}' `;
                                template += `class='btn btn-info btn-download `;
                                template += `m-btn btn-sm  m-btn--icon-only' download>`;
                                template += `<i class='la la-download'></i></a>`;
                            }
                            else {
                                template += `-`;
                            }
                            return template;
                        }
                    },  
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var studiesUrl = `/reporte/egresados/estudios/${data.id}`.proto().parseURL();
                            var profileUrl = `/reporte/egresados/perfil/${data.id}`.proto().parseURL();

                            var template = ``;

                            //Estudios
                            template += `<a href="${studiesUrl}"  `;
                            template += "class='btn btn-primary ";
                            template += "m-btn btn-sm m-btn--icon' ";
                            template += " data-id='" + data.id + "'> Estudios ";
                            template += "<i class='la la-file'></i></a> ";

                            //Perfil
                            template += `<a href="${profileUrl}"  `;
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon' ";
                            template += " data-id='" + data.id + "'> Perfil ";
                            template += "<i class='la la-eye'></i></a> ";

                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

            },
        },
        init: function () {
            this.studentGraduated.init();
        }
    };



    var select = {
        init: function () {
            this.studentState.init();
            this.faculties.init();
            this.careers.init();
            this.academicPrograms.init();
            this.terms.init();
        },
        studentState: {
            init: function () {
                $("#studentState").select2();
            },
        },
        faculties: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                }).done(function (result) {
                    $("#faculties").select2({
                        data: result.items,
                    });

                    if (result.selected !== null) {
                        $("#faculties").val(result.selected).trigger("change");
                        $("#faculties").prop("disabled", true);
                    }
                });
            },
            events: function () {
                $("#faculties").on('change', function () {
                    select.careers.load();
                    select.academicPrograms.clean();
                });
            }
        },
        careers: {
            init: function () {
                $("#careers").prop("disabled", true);
                $("#careers").select2();
                this.events();
            },
            load: function () {
                this.clean();
                $("#careers").prop("disabled", false);
                $.ajax({
                    url: `/carreras/v2/get`.proto().parseURL(),
                    type: "GET",
                    data: {
                        facultyId: $("#faculties").val()
                    }
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items
                    });

                    if (result.selected !== null) {
                        $("#careers").val(result.selected).trigger("change");
                        $("#careers").prop("disabled", true);
                    }
                });
            },
            events: function () {
                $("#careers").on('change', function () {
                    select.academicPrograms.load();
                });
            },
            clean: function () {
                $("#careers").empty();
                $("#careers").html('<option value="0" selected disabled>Seleccione una Escuela Profesional</option>');
                $("#careers").prop("disabled", true);
            }
        },
        academicPrograms: {
            init: function () {
                $("#academicPrograms").prop("disabled", true);
                $("#academicPrograms").select2();
            },
            load: function () {
                this.clean();
                $("#academicPrograms").prop("disabled", false);
                $.ajax({
                    url: `/programa-academico/v2/get`.proto().parseURL(),
                    type: "GET",
                    data: {
                        careerId: $("#careers").val()
                    }
                }).done(function (result) {
                    $("#academicPrograms").select2({
                        data: result.items,
                        selected: result.selected
                    });
                });
            },
            clean: function () {
                $("#academicPrograms").empty();
                $("#academicPrograms").html('<option value="0" selected disabled>Seleccione un Programa Académico</option>');
                $("#academicPrograms").prop("disabled", true);
            }
        },
        terms: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/actual/get`.proto().parseURL()
                }).done(function (result) {
                    $("#admissionTerms").select2({
                        data: result.items,
                    });
                    $("#graduationTerms").select2({
                        data: result.items,
                    });
                });
            }
        },
    };

    var datePickers = {
        init: function () {
            this.graduatedYear.init();
        },
        graduatedYear: {
            init: function () {
                this.load();
            },
            load: function () {
                $("#graduationYear").datepicker({
                    format: "yyyy",
                    viewMode: "years",
                    minViewMode: "years"
                });
            }
        }
    };

    var downloadReport = {
        init: function () {
            $(".btn-excel").on('click', function (e) {
                e.preventDefault();
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/reporte/egresados/excel`.proto().parseURL(), {
                    httpMethod: 'GET',
                    data: {
                        userName: $("#userName").val(),
                        dni: $("#dni").val(),
                        fullName: $("#fullName").val(),
                        studentState: $("#studentState").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val(),
                        academicProgramId: $("#academicPrograms").val(),
                        admissionTermId: $("#admissionTerms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        graduationYear: $("#graduationYear").val()
                    }

                }).always(function () {
                    $btn.removeLoader();
                }).done(function () {
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }).fail(function () {
                    toastr.error("No se pudo descargar el archivo", "Error");
                });

            });

            $(".btn-pdf").on('click', function (e) {
                e.preventDefault();
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/reporte/egresados/pdf`.proto().parseURL(), {
                    httpMethod: 'GET',
                    data: {
                        userName: $("#userName").val(),
                        dni: $("#dni").val(),
                        fullName: $("#fullName").val(),
                        studentState: $("#studentState").val(),
                        facultyId: $("#faculties").val(),
                        careerId: $("#careers").val(),
                        academicProgramId: $("#academicPrograms").val(),
                        admissionTermId: $("#admissionTerms").val(),
                        graduationTermId: $("#graduationTerms").val(),
                        graduationYear: $("#graduationYear").val()
                    }

                }).always(function () {
                    $btn.removeLoader();
                }).done(function () {
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }).fail(function () {
                    toastr.error("No se pudo descargar el archivo", "Error");
                });

            });
        }
    }



    var events = {
        init: function () {
            $("#searchButton").on('click', function () {
                datatable.studentGraduated.reload();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
            datePickers.init();
            downloadReport.init();
        }
    }
}();

$(function () {
    InitApp.init();
})