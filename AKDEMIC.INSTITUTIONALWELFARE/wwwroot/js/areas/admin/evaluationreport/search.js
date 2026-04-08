var InitApp = function () {
    var datatable = {
        evaluationreports: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/generacion-actas/buscador/datatable`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.careerId = $("#career_select").val();
                    data.code = $("#resolution_code").val();
                    data.termId = $("#term_select").val();
                    data.curriculumId = $("#curriculum_select").val();
                    data.courseId = $("#course_select").val();
                    data.resolutionNumber = $("#resolution_number").val();
                    data.typeSelect = $("#type_select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Sección",
                        data: "section"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Codigo",
                        data: "code"
                    },
                    {
                        title: "Número",
                        data: "resolutionNumber"
                    },
                    {
                        title: "Profesor(es)",
                        data: "teachers"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            downloadUrl = `/admin/generacion-actas/acta/${data.id}/pdf`.proto().parseURL();
                            var detailUrl = `/admin/generacion-actas/acta/${data.id}/detalle`.proto().parseURL();
                            var template = "";
                            //Ver
                            template += "<button ";
                            template += "class='btn btn-brand ";
                            template += "m-btn btn-sm m-btn--icon btn-detail' ";
                            template += ` data-url=${detailUrl}>`;
                            template += "<span><i class='la la-eye'></i><span>Ver Detalle</span></span></button> ";
                            //Descargar
                            template += "<button ";
                            template += "class='btn btn-primary ";
                            template += "m-btn btn-sm m-btn--icon btn-download' ";
                            template += ` data-url=${downloadUrl}>`;
                            template += "<span><i class='la la-file-text-o'></i><span>Descargar</span></span></button> ";
                            return template;
                        }
                    },
                ]
            }),
            reload: function () {
                datatable.evaluationreports.object.ajax.reload();
            },
            init: function () {
                datatable.evaluationreports.object = $("#data-table").DataTable(datatable.evaluationreports.options);
                datatable.evaluationreports.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-download', function () {
                    var $btn = $(this);
                    var url = $btn.data("url");
                    $btn.addLoader();
                    $.fileDownload(url, {
                        httpMethod: 'GET', successCallback: function () {
                            $btn.removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }
                    });
                });
                $("#data-table").on('click', '.btn-detail', function () {
                    var $btn = $(this);
                    var url = $btn.data("url");
                    window.location.href = url;
                });
            }
        },
        init: function () {
            datatable.evaluationreports.init();
        }
    };
    var select2 = {
        init: function () {
            this.type.init();
            this.terms.init();
            this.careers.init();
            this.courses.init();
            this.curriculums.init();
        },
        type:{
            init: function () {
                $("#type_select").select2({
                    minimumResultsForSearch: -1
                });
                select2.type.events();
            },
            events: function () {
                $("#type_select").on('change', function () {
                    //Por Numero - 1
                    //Por Curso - 2
                    $("#btn-search").prop('disabled', false);
                    if ($(this).val() == 1) {
                        $('#career_select').val(0).trigger('change', [true]);
                        $('#course_select').html("<option value='0' disabled selected>Seleccione un Curso</option>");
                        $('#curriculum_select').html("<option value='0' disabled selected>Seleccione un Plan</option>");
                        $("#course_option").css("display", "none");
                        $("#code_option").css("display", "none");
                        $("#number_option").css("display", "flex");
                    }
                    if ($(this).val() == 2) {
                        //Limpiamos campos
                        $("#resolution_number").val("");
                        $("#resolution_code").val("");
                        $("#course_option").css("display", "flex");
                        $("#number_option").css("display", "none");
                        $("#code_option").css("display", "none");
                        return;
                    }
                    if ($(this).val() == 3) {
                        //Limpiamos campos
                        $("#resolution_number").val("");
                        $("#resolution_code").val("");
                        $("#course_option").css("display", "none");
                        $("#number_option").css("display", "none");
                        $("#code_option").css("display", "flex");
                    }

                });
            }
        },
        terms: {
            init: function () {
                select2.terms.load();
            },
            load: function () {
                $.ajax({
                    url: ("/periodos/get").proto().parseURL()
                }).done(function (result) {
                    $("#term_select").select2({
                        data: result.items
                    });
                });
            }
        },
        careers: {
            init: function () {
                select2.careers.load();
                select2.careers.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/v2/get").proto().parseURL()
                }).done(function (result) {
                    $("#career_select").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#career_select").on('change', function (e, state) {
                    //we check state if exists and is true then event was triggered
                    if (typeof state != 'undefined' && state) {
                        $("#curriculum_select").prop('disabled', true);
                        $("#course_select").prop('disabled', true);
                        return false;
                    }
                    select2.curriculums.load();
                    $('#course_select').html("<option value='0' disabled selected>Seleccione un Curso</option>");
                    $("#course_select").prop('disabled', true);

                })
            }
        },
        curriculums: {
            init: function () {
                $("#curriculum_select").select2();
                select2.curriculums.events();
            },
            load: function () {
                $("#curriculum_select").prop('disabled', false);
                $('#curriculum_select').html("<option value='0' disabled selected>Seleccione un Plan</option>");
                $.ajax({
                    url: (`/carreras/${$("#career_select").val()}/planestudio/get`).proto().parseURL()
                }).done(function (result) {
                    $("#curriculum_select").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#curriculum_select").on('change', function (e, state) {
                    //we check state if exists and is true then event was triggered
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    select2.courses.load();
                })
            }
        },
        courses: {
            init: function () {
                $("#course_select").select2();
            },
            load: function () {
                $("#course_select").prop('disabled', false);
                $('#course_select').html("<option value='0' disabled selected>Seleccione un Curso</option>");
                $.ajax({
                    url: (`/curriculum/${$("#curriculum_select").val()}/cursos/get`).proto().parseURL()
                }).done(function (result) {
                    $("#course_select").select2({
                        data: result.items
                    });
                });
            }
        }

    }

    var events = {
        init: function () {
            $("#btn-search").on('click', function () {
                var Temptype = $("#type_select").val();
                //Por Numero - 1
                //Por Curso - 2
                if (Temptype == 1) {
                    var tempResolutionNumber = parseInt($("#resolution_number").val());
                    if (isNaN(tempResolutionNumber)) {
                        toastr.error("Debe ingresar un número de resolución para realizar la busqueda.", _app.constants.toastr.title.error);
                        return;
                    } 
                }
                if (Temptype == 2) {
                    var TempcareerId = $("#career_select").val();
                    var TemptermId = $("#term_select").val();
                    var TempcurriculumId = $("#curriculum_select").val();
                    var TempcourseId = $("#course_select").val();
                    if (TempcareerId == null || TemptermId == null || TempcurriculumId == null || TempcourseId == null) {
                        toastr.error("Todos los campos son obligatorios. ", _app.constants.toastr.title.error);
                        return;
                    }
                }
                if (Temptype == 3) {
                    var Tempcode = $("#resolution_code").val();
                    if (Tempcode == null || Tempcode === undefined || Tempcode === "") {
                        toastr.error("Todos los campos son obligatorios. ", _app.constants.toastr.title.error);
                        return;
                    }
                }
                datatable.evaluationreports.reload();
            })
        }
    }
    return {
        init: function () {
            select2.init();
            events.init();
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
});