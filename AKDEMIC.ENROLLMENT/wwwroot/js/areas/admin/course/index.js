var CourseTable = function () {
    var id = "#courses-datatable";
    var datatable;
    var datatableDetailEvaluation;
    var datatableDetailSection;
    var datatableCurriculums = null;

    var options2 = {
        ajax: {
            url: `/admin/cursos/get`.proto().parseURL(),
            data: function (data) {
                delete data.columns;

                data.search = $("#search").val();
                data.pid = $(".select2-term").val();
                data.aid = $("#career-filter").val();
                data.cid = $("#curriculum-filter").val();
                data.ayid = $("#academicyear-filter").val();
                data.apid = $("#academicProgram-filter").val();
            },
        },
        pageLength: 20,
        columns: [
            {
                data: "code",
                title: "Código"
            },
            {
                data: "name",
                title: "Nombre"
            },
            {
                data: null,
                title: "Escuela Profesional",
                render: function (row) {
                    return row.area ? row.area : row.career;
                }
            },
            {
                data: "type",
                title: "Tipo"
            },
            {
                data: "credits",
                title: "Créditos",
                className: "text-center"
            },
            {
                data: null,
                title: "Opciones",
                orderable: false,
                render: function (row) {
                    var template = "";
                    template += "<button  data-name='" + row.name +"' data-id='" + row.id + "' class='btn btn-info btn-sm m-btn--icon btn-curriculums'><i class='la la-eye'></i></button> ";
                    if (row.canEdit) {
                        template += "<button data-id='" +
                            row.id +
                            "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                    }
                    template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                    return template;
                }
            },
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'Excel',
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                    $.fileDownload(`/admin/cursos/reporte-excel`.proto().parseURL(),
                        {
                            httpMethod: 'GET',
                            data: {
                                search: $("#search").val(),
                                pid: $(".select2-term").val(),
                                aid: $("#career-filter").val(),
                                cid: $("#curriculum-filter").val(),
                                ayid: $("#academicyear-filter").val(),
                                apid: $("#academicProgram-filter").val()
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
        ]
    };

    var events = {
        init: function () {

            $(id).on("click", ".btn-delete",
                function () {
                    var dataId = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El curso será eliminado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    url: ("/admin/cursos/eliminar/post").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: dataId
                                    },
                                    success: function () {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El curso ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });

                                        datatable.ajax.reload();

                                    },
                                    error: function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: e.responseText
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

            $(id).on("click", ".btn-curriculums", function () {
                var id = $(this).data("id");
                var name = $(this).data("name");
                modal.details.show(id, name);
            })

            $(id).on("click", ".btn-edit",
                function () {
                    var dataId = $(this).data("id");
                    Form.Edit.show(dataId);
                });

            $(id).on("click", ".btn-import",
                function () {
                    var dataId = $(this).data("id");
                    var code = $(this).data("code");
                    var name = $(this).data("name");
                    Form.ImportToTerm.show(dataId, code + "-" + name);
                });

            $(id).on("click", ".btn-detail",
                function () {
                    var cid = $(this).data("id");
                    var pid = $(".select2-term").val();
                    location.href = `/admin/cursos/${cid}/periodo/${pid}`.proto().parseURL();
                });

            $(id).on("click", ".btn-watch-detail",
                function () {
                    var cid = $(this).data("id");
                    var code = $(this).data("code");
                    var name = $(this).data("name");
                    var pid = $(".select2-term").val();
                    var courseinfo = `${code}-${name}`;
                    $("#modal-course-term-detail-label").html(`Detalle del Curso ${courseinfo}`);
                    $("#tabContent a").first().addClass("active").addClass("show");
                    $("#general").addClass("active").addClass("show");
                    $("#course_term_detail_modal").modal("toggle");
                    $("#course_term_detail_modal").one("shown.bs.modal", function (e) {
                        mApp.block("#course_term_detail_modal .modal-content", { type: "loader", message: "Cargando..." });
                        $.ajax({
                            url: `/admin/cursos/${cid}/periodo/${pid}/get`.proto().parseURL()
                        }).done(function (data) {
                            var formElements = $("#course-term-detail-form").get(0).elements;
                            formElements["DetailCourseId"].value = cid;
                            formElements["DetailTermId"].value = pid;
                            formElements["DetailCourse"].value = data.course;
                            formElements["DetailTerm"].value = data.term;
                            formElements["DetailWeekHours"].value = data.weekhours;
                            formElements["DetailCredits"].value = data.credits;
                            $("#modal-course-term-detail-label").html(`Detalle del Curso ${courseinfo} &emsp;|&emsp;Periodo ${data.term}`);
                            evaluationOptions.data.source.read.url = `/admin/cursos/${cid}/periodo/${pid}/evaluaciones/get`;
                            sectionOptions.data.source.read.url = `/admin/cursos/${cid}/periodo/${pid}/secciones/get`;
                            datatableDetailEvaluation = $(".m-datatable-evaluations").mDatatable(evaluationOptions);
                            datatableDetailSection = $(".m-datatable-sections").mDatatable(sectionOptions);
                            //datatableDetailEvaluation.one("m-datatable--on-ajax-done", function () {
                            //    datatableDetailEvaluation.adjustCellsWidth();
                            //});
                            //datatableDetailSection.one("m-datatable--on-ajax-done", function () {
                            //    datatableDetailSection.adjustCellsWidth();
                            //});
                            //datatableDetailEvaluation.load();
                            //datatableDetailSection.load();
                            mApp.unblock("#course_term_detail_modal .modal-content");
                        });
                    });
                    $("#course_term_detail_modal").one("hidden.bs.modal", function (e) {
                        datatableDetailEvaluation.destroy();
                        datatableDetailSection.destroy();
                        var formElements = $("#course-term-detail-form").get(0).elements;
                        formElements["DetailCourse"].value = null;
                        formElements["DetailCourseId"].value = null;
                        formElements["DetailTerm"].value = null;
                        formElements["DetailTermId"].value = null;
                        formElements["DetailWeekHours"].value = null;
                        formElements["DetailCredits"].value = null;
                        $("#tabContent a").removeClass("active").removeClass("show");
                        $(".tab-pane").removeClass("active").removeClass("show");
                    });
                });
            $(".nav-link").on("shown.bs.tab", function (event) {
                datatableDetailEvaluation.adjustCellsWidth();
                datatableDetailSection.adjustCellsWidth();
            });
        }
    };

    var subTableSchedulesInit = function (e) {
        var cid = $("#DetailCourseId").val();
        var pid = $("#DetailTermId").val();

        $("<div/>").attr("id", `child_data_schedule_${e.data.id}`).appendTo(e.detailCell).mDatatable({
            data: {
                type: "remote",
                source: {
                    read: {
                        url: `/admin/cursos/${cid}/periodo/${pid}/secciones/${e.data.id}/horariosclase/get`.proto().parseURL()
                    },
                },
                pageSize: 10,
                saveState: {
                    cookie: true,
                    webstorage: true
                }
            },

            // layout definition
            layout: {
                theme: "default",
                class: "",
                scroll: true,
                height: 300,
                footer: false,

            },

            sortable: true,
            pagination: true,
            toolbar: {
                // toolbar items
                items: {
                    // pagination
                    pagination: {
                        // page size select
                        pageSizeSelect: [10, 20, 30, 50, 100],
                    },
                    info: false
                },
            },
            // columns definition
            columns: [
                {
                    field: "weekday",
                    title: "Día",
                    width: 70,
                },
                {
                    field: "time",
                    title: "Horario",
                    template: function (row) {
                        var hour = Math.floor(row.duration);
                        var minutes = row.duration % 1;
                        return `De ${row.startTime}</br>a ${row.endTime} ${minutes === 0 ? ` (${hour}h)` : `</br>(${hour}h ${minutes * 60}m)`}`;
                    },
                    width: 120,
                },
                {
                    field: "teacher",
                    title: "Profesor(es)",
                    width: 250,
                    responsive: {
                        visible: "md",
                        hidden: "sm"
                    },
                    template: function (row) {
                        var tmp = "";
                        if (row.teacher) {
                            row.teacher.split("\r\n").forEach(function (item) {
                                tmp += item + "<br/>";
                            });
                        }
                        return tmp;
                    }
                },
                {
                    field: "classroom",
                    title: "Aula",
                    width: 40,
                    textAlign: "center"
                }
            ]
        });
    };

    var evaluationOptions = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: ""
                }
            }
        },
        columns: [
            {
                field: "name",
                title: "Nombre",
                width: 160
            },
            {
                field: "percentage",
                title: "Porcentaje (%)",
                template: "{{percentage}} %",
                width: 150,
                textAlign: "center"
            },
            {
                field: "retrievable",
                title: "Recuperable",
                width: 150,
                textAlign: "center",
                template: function (row) {
                    var status = {
                        1: { "title": "Recuperable", "class": " m-badge--success" },
                        2: { "title": "No Recuperable", "class": " m-badge--danger" }
                    };
                    var index = row.retrievable ? 1 : 2;
                    return `<span class='m-badge ${status[index].class} m-badge--wide'>${status[index].title}</span>`;
                }
            }
        ]
    }

    var sectionOptions = {
        data: {
            type: "remote",
            source: {
                read: {
                    method: "GET",
                    url: ""
                }
            },
            pageSize: 10,
            saveState: {
                cookie: true,
                webstorage: true
            }
        },
        detail: {
            title: "Cargar Horarios",
            content: subTableSchedulesInit
        },
        columns: [
            {
                field: "id",
                title: "",
                sortable: false,
                width: 20
            },
            {
                field: "code",
                title: "Código",
                width: 80
            },
            {
                field: "teacher",
                title: "Profesor(a)",
                width: 300
            },
            {
                field: "vacancies",
                title: "Max. Vacantes",
                width: 150,
                textAlign: "center"
            }
        ]
    }

    var filters = {
        init: function () {
            mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
            $(".select2-term").select2({ placeholder: "Periodo" });
            $(".select2-areacareer").select2();

            $(".select2-program").select2();
            $(".select2-academicProgram").select2();

            $.when(
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }),
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }),
                $.ajax({
                    url: "/cursos/tipos/get".proto().parseURL()
                }))
                .then(function (data1, data2, data3) {
                    $(".select2-term").select2({
                        placeholder: "Selecciona un periodo",
                        data: data1[0].items,
                        minimumResultsForSearch: 10
                    });
                    $(".select2-term").val(data1[0].selected).trigger("change");

                    $("#career-filter").select2({
                        placeholder: "Selecciona una escuela",
                        data: data2[0].items
                    });

                    //$("#Add_AreaCareerId").select2({
                    //    placeholder: "Selecciona un área/carrera",
                    //    data: data2[0].items,
                    //    dropdownParent: $("#add_course_modal")
                    //});

                    //$("#Edit_AreaCareerId").select2({
                    //    placeholder: "Selecciona un área/carrera",
                    //    data: data2[0].items,
                    //    dropdownParent: $("#edit_course_modal")
                    //});

                    $(".select2-coursetypes").select2({
                        placeholder: "Seleccione un tipo",
                        data: data3[0].items,
                        minimumResultsForSearch: 10
                    });

                    //$("#Add_AreaCareerId").val(null).trigger("change");
                    //$("#Edit_AreaCareerId").val(null).trigger("change");

                    $("#curriculum-filter").select2({
                        minimumResultsForSearch: 10
                    });
                    $("#academicyear-filter").select2({
                        minimumResultsForSearch: 10
                    });

                    $(".select2-term").on("change",
                        function (e) {
                            loadDatatable();
                        });

                    $("#academicyear-filter").on("change",
                        function (e) {
                            loadDatatable();
                        });

                    $("#academicProgram-filter").on("change",
                        function (e) {
                            loadDatatable();
                        });

                    $("#career-filter").on("change", function (e) {

                        if ($("#career-filter").val() == _app.constants.guid.empty) {
                            $("#curriculum-filter").empty();
                            $("#curriculum-filter").append(new Option("Todos", _app.constants.guid.empty, false, false));

                            $("#academicProgram-filter").empty();
                            $("#academicProgram-filter").append(new Option("Todos", _app.constants.guid.empty, false, false));

                            $("#academicyear-filter").empty();
                            $("#academicyear-filter").append(new Option("Todos", _app.constants.guid.empty, false, false));
                        }
                        else {
                            $.ajax({
                                //url: `/carreras/${$(this).val()}/curriculumactivo/niveles/get`.proto().parseURL()
                                url: `/carreras/${$(this).val()}/planes-estudio/get`.proto().parseURL()
                            }).done(function (result) {
                                $("#curriculum-filter").empty();
                                //$("#curriculum-filter").append(new Option("Todos", null, false, false)).trigger("change");
                                $("#curriculum-filter").append(new Option("Todos", _app.constants.guid.empty, false, false));
                                $("#curriculum-filter").select2({
                                    minimumResultsForSearch: 10,
                                    data: result.items
                                });
                            });
                        }
                      
                        loadDatatable();
                    });

                    $("#curriculum-filter").on("change", function (e) {
                        if ($("#curriculum-filter").val() == _app.constants.guid.empty) {

                            $("#academicProgram-filter").empty();
                            $("#academicProgram-filter").append(new Option("Todos", _app.constants.guid.empty, false, false));

                            $("#academicyear-filter").empty();
                            $("#academicyear-filter").append(new Option("Todos", null, false, false));
                        }
                        else {
                            $.ajax({
                                //url: `/carreras/${$(this).val()}/curriculumactivo/niveles/get`.proto().parseURL()
                                url: `/planes-estudio/${$(this).val()}/programas-academicos/get`.proto().parseURL()
                            }).done(function (result) {
                                $("#academicProgram-filter").empty();
                                $("#academicProgram-filter").append(new Option("Todos", _app.constants.guid.empty, false, false));
                                $("#academicProgram-filter").select2({
                                    minimumResultsForSearch: 10,
                                    data: result.items
                                });
                            });

                            $.ajax({
                                //url: `/carreras/${$(this).val()}/curriculumactivo/niveles/get`.proto().parseURL()
                                url: `/planes-estudio/${$(this).val()}/niveles/get`.proto().parseURL()
                            }).done(function (result) {
                                $("#academicyear-filter").empty();
                                $("#academicyear-filter").append(new Option("Todos", null, false, false));//.trigger("change");
                                $("#academicyear-filter").select2({
                                    minimumResultsForSearch: 10,
                                    data: result.items
                                });
                            });
                        }

                        loadDatatable();

                    });

                    loadDatatable();

                    $("#search").doneTyping(function () {
                        loadDatatable();
                    });

                    mApp.unblock(".m-portlet");
                });

            //$.ajax({
            //    url: `/carrera/${$("#careerId").val()}/programas-academicos/get`.proto().parseURL()
            //}).done(function (data) {
            //    $("#academic_program").select2({
            //        data: data.items,
            //        placeholder: "Seleccione un programa académico",
            //        minimumResultsForSearch: 10
            //    });
            //});


        }
    };

    var select = {
        component: {
            init: function () {
                $.ajax({
                    url: "/componentes-curso/get".proto().parseURL()
                }).done(function (data) {
                    $(".select2-component").select2({
                        placeholder: "Selecciona un componente",
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        career: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (data) {
                    $("#Add_CareerId").select2({
                        placeholder: "Selecciona una escuela",
                        data: data.items,
                        dropdownParent: $("#add_course_modal"),
                        allowClear: true
                    });

                    $("#Edit_CareerId").select2({
                        placeholder: "Selecciona una escuela",
                        data: data.items,
                        dropdownParent: $("#edit_course_modal"),
                        allowClear: true
                    });

                    select.career.events();
                });
            },
            events: function () {
                $("#Add_CareerId").on("change", function () {

                    if ($("#Add_AreaId").val() !== null) {
                        var data = $("#Add_AreaId").select2("data")[0];
                        var isSpecialty = data.specialty;

                        if (isSpecialty) {
                            var career = $("#Add_CareerId").val();

                            if (career !== null && career !== "") {
                                select.program.load.create(career);
                            } else {
                                $("#Add_AreaId").val(null).trigger("change");
                                select.program.clear.create();
                            }
                        }
                    }

                });

                $("#Edit_CareerId").on("change", function () {

                    if ($("#Edit_AreaId").val() !== null) {
                        var data = $("#Edit_AreaId").select2("data")[0];
                        var isSpecialty = data.specialty;

                        if (isSpecialty) {
                            var career = $("#Edit_CareerId").val();

                            if (career !== null && career !== "") {
                                select.program.load.edit(career);
                            } else {
                                $("#Edit_AreaId").val(null).trigger("change");
                                select.program.clear.edit();
                            }
                        }
                    }
                });
            }
        },
        area: {
            init: function () {
                $.ajax({
                    url: "/areas/get".proto().parseURL()
                }).done(function (data) {
                    $("#Add_AreaId").select2({
                        placeholder: "Selecciona un área",
                        data: data.items,
                        dropdownParent: $("#add_course_modal"),
                        //minimumResultsForSearch: 10,
                        allowClear: true
                    });

                    $("#Edit_AreaId").select2({
                        placeholder: "Selecciona un área",
                        data: data.items,
                        dropdownParent: $("#edit_course_modal"),
                        //minimumResultsForSearch: 10,
                        allowClear: true
                    });

                    select.area.events();
                });
            },
            events: function () {
                $("#Add_AreaId").on("change", function () {
                    var data = $("#Add_AreaId").select2("data")[0];
                    var isSpecialty = data.specialty;

                    if (isSpecialty) {
                        var career = $("#Add_CareerId").val();
                        console.log(career);
                        if (career !== null && career !== "") {
                            select.program.load.create(career);
                        } else {
                            swal({
                                type: "warning",
                                title: "Debe seleccionar una escuela primero",
                                text: "El área seleccionada requiere indicar un programa académico. Seleccione una escuela primero.",
                                confirmButtonText: "Entendido"
                            });
                            $("#Add_AreaId").val(null).trigger("change");
                            select.program.clear.create();
                        }
                    } else {
                        select.program.clear.create();
                    }
                });


                $("#Edit_AreaId").on("change", function (e, state) {

                    if (typeof state != 'undefined' && state) {
                        console.log('change #2 is triggered from code');
                        return false;
                    }

                    var data = $("#Edit_AreaId").select2("data")[0];
                    var isSpecialty = data.specialty;

                    console.log("cambio");
                    console.log(isSpecialty);

                    if (isSpecialty) {
                        var career = $("#Edit_CareerId").val();

                        if (career !== null && career !== "") {
                            select.program.load.edit(career);
                        } else {
                            swal({
                                type: "warning",
                                title: "Debe seleccionar una escuela primero",
                                text: "El área seleccionada requiere indicar un programa académico. Seleccione una escuela primero.",
                                confirmButtonText: "Entendido"
                            });
                            $("#Edit_AreaId").val(null).trigger("change");
                            select.program.clear.edit();
                        }
                    } else {
                        select.program.clear.edit();
                    }
                });
            }
        },
        program: {
            load: {
                create: function (career) {
                    $.ajax({
                        url: `/carrera/${career}/programas-academicos/get`.proto().parseURL()
                    }).done(function (data) {
                        $("#Add_AcademicProgramId").parent().removeClass("m--hide");
                        $("#Add_AcademicProgramId").prop('disabled', false);
                        $('#Add_AcademicProgramId').rules('add', { required: true });

                        $("#Add_AcademicProgramId").select2({
                            data: data.items,
                            placeholder: "Selecciona un programa académico",
                            minimumResultsForSearch: 10
                        });
                    });
                },
                edit: function (career) {
                    $.ajax({
                        url: `/carrera/${career}/programas-academicos/get`.proto().parseURL()
                    }).done(function (data) {
                        $("#Edit_AcademicProgramId").parent().removeClass("m--hide");
                        $("#Edit_AcademicProgramId").prop('disabled', false);
                        $('#Edit_AcademicProgramId').rules('add', { required: true });

                        $("#Edit_AcademicProgramId").select2({
                            data: data.items,
                            placeholder: "Selecciona un programa académico",
                            minimumResultsForSearch: 10
                        });
                    });
                }
            },
            clear: {
                create: function () {
                    $("#Add_AcademicProgramId").parent().addClass("m--hide");
                    $("#Add_AcademicProgramId").rules("remove", "required");
                    $("#Add_AcademicProgramId").val(null).trigger("change");
                    $("#Add_AcademicProgramId").prop('disabled', true);
                },
                edit: function () {
                    $("#Edit_AcademicProgramId").parent().addClass("m--hide");
                    $("#Edit_AcademicProgramId").rules("remove", "required");
                    $("#Edit_AcademicProgramId").val(null).trigger("change");
                    $("#Edit_AcademicProgramId").prop('disabled', true);
                }
            }
        },
        create: {
            career: {
                init: function () {
                    $.ajax({
                        url: "/areas/get".proto().parseURL()
                    }).done(function (data) {
                        $("#Add_AreaId").select2({
                            placeholder: "Selecciona un área",
                            data: data.items,
                            dropdownParent: $("#add_course_modal"),
                            //minimumResultsForSearch: 10,
                            allowClear: true
                        });

                        $("#Add_AreaId").on("change", function () {
                            var data = $("#Add_AreaId").select2("data")[0];

                            var isSpecialty = data.specialty;

                            if (isSpecialty) {
                                var career = $("#Add_CareerId").val();
                                console.log(career);

                                if (career !== null) {
                                    $("#Add_AcademicProgramContainer").removeClass("m--hide");
                                    $("#Add_AcademicProgramId").prop('disabled', false);
                                    $('#Add_AcademicProgramId').rules('add', { required: true });

                                    $.ajax({
                                        url: `/carrera/${career}/programas-academicos/get`.proto().parseURL()
                                    }).done(function (data) {
                                        $("#Add_AcademicProgramId").select2({
                                            data: data.items,
                                            placeholder: "Selecciona un programa académico",
                                            minimumResultsForSearch: 10
                                        });
                                    });
                                } else {
                                    swal({
                                        type: "warning",
                                        title: "Debe seleccionar una escuela primero",
                                        text: "El área seleccionada requiere indicar un programa académico. Seleccione una escuela primero.",
                                        confirmButtonText: "Entendido"
                                    });

                                    $("#Add_AreaId").val(null).trigger("change");

                                    $("#Add_AcademicProgramContainer").addClass("m--hide");
                                    $("#Add_AcademicProgramId").rules("remove", "required");
                                    $("#Add_AcademicProgramId").val(null).trigger("change");
                                    $("#Add_AcademicProgramId").prop('disabled', true);
                                }
                            } else {
                                $("#Add_AcademicProgramContainer").addClass("m--hide");
                                $("#Add_AcademicProgramId").rules("remove", "required");
                                $("#Add_AcademicProgramId").val(null).trigger("change");
                                $("#Add_AcademicProgramId").prop('disabled', true);
                            }
                        });
                    });
                }
            },
            area: {
                init: function () {
                    $.ajax({
                        url: "/areas/get".proto().parseURL()
                    }).done(function (data) {
                        $("#Add_AreaId").select2({
                            placeholder: "Selecciona un área",
                            data: data.items,
                            dropdownParent: $("#add_course_modal"),
                            //minimumResultsForSearch: 10,
                            allowClear: true
                        });

                        $("#Add_AreaId").on("change", function () {
                            var data = $("#Add_AreaId").select2("data")[0];

                            var isSpecialty = data.specialty;

                            if (isSpecialty) {
                                var career = $("#Add_CareerId").val();
                                console.log(career);

                                if (career !== null) {
                                    $("#Add_AcademicProgramContainer").removeClass("m--hide");
                                    $("#Add_AcademicProgramId").prop('disabled', false);
                                    $('#Add_AcademicProgramId').rules('add', { required: true });

                                    $.ajax({
                                        url: `/carrera/${career}/programas-academicos/get`.proto().parseURL()
                                    }).done(function (data) {
                                        $("#Add_AcademicProgramId").select2({
                                            data: data.items,
                                            placeholder: "Selecciona un programa académico",
                                            minimumResultsForSearch: 10
                                        });
                                    });
                                } else {
                                    swal({
                                        type: "warning",
                                        title: "Debe seleccionar una escuela primero",
                                        text: "El área seleccionada requiere indicar un programa académico. Seleccione una escuela primero.",
                                        confirmButtonText: "Entendido"
                                    });

                                    $("#Add_AreaId").val(null).trigger("change");

                                    $("#Add_AcademicProgramContainer").addClass("m--hide");
                                    $("#Add_AcademicProgramId").rules("remove", "required");
                                    $("#Add_AcademicProgramId").val(null).trigger("change");
                                    $("#Add_AcademicProgramId").prop('disabled', true);
                                }
                            } else {
                                $("#Add_AcademicProgramContainer").addClass("m--hide");
                                $("#Add_AcademicProgramId").rules("remove", "required");
                                $("#Add_AcademicProgramId").val(null).trigger("change");
                                $("#Add_AcademicProgramId").prop('disabled', true);
                            }
                        });
                    });
                }
            }
        },
        init: function () {
            this.component.init();
            this.career.init();
            this.area.init();

        }
    };

    var loadDatatable = function () {
        if (datatable !== undefined) {
            datatable.ajax.reload();
        }

        else {
            datatable = $(id).DataTable(options2);
            events.init();
        }
    };

    var currentCourseId = null;
    var optionsCurriculums= {
        ajax: {
            url: "/admin/cursos/planes-estudio/get-datatable".proto().parseURL(),
            type: "GET",
            dataType: "JSON",
            data: function (data) {
                delete data.columns;
                data.courseId = currentCourseId;
            }
        },
        columns: [
            {
                title: "Cod",
                data: "code"
            },
            {
                title: "Nombre",
                data: "name"
            },
            {
                title: "Escuela Profesional",
                data: "career"
            }
        ]
    }



    var modal = {
        details: {
            object: $("#modal_course_curriculum"),
            show: function (courseId, courseName) {
                modal.details.object.find(".modal-title").text(`${courseName} - PLANES DE ESTUDIO`);
                modal.details.object.modal("show");
                currentCourseId = courseId;
                if (datatableCurriculums === null) {
                    datatableCurriculums = $("#course_curriculum_datatable").DataTable(optionsCurriculums);
                } else {
                    datatableCurriculums.ajax.reload();
                }
            },
        }
    }

    return {
        init: function () {
            filters.init();
            select.init();
        },
        adjust: function () {
            datatableDetailEvaluation.adjustCellsWidth();
        },
        reload: function () {
            if (datatable !== undefined) {
                datatable.ajax.reload();
            }
        }
    };
}();

var Form = function () {
    var modalCreateId = "#add_course_modal";
    var formCreateId = "#add-course-form";
    var formCreateValidate;

    var modalEditId = "#edit_course_modal";
    var formEditId = "#edit-course-form";
    var formEditValidate;

    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {
                    $(modalCreateId).modal("toggle");
                    $(modalCreateId).one("hidden.bs.modal", function () {
                        form.reset.create();
                    });
                });
        }
    }

    var form = {
        submit: {
            create: function (formElements) {
                var data = $(formElements).serialize();
                $(`${modalCreateId} input, ${modalCreateId} select`).attr("disabled", true);
                $("#btnCreate").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: data
                }).always(function () {
                    $(`${modalCreateId} input, ${modalCreateId} select`).attr("disabled", false);
                    $("#btnCreate").removeLoader();
                }).done(function () {
                    $(modalCreateId).modal("toggle");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    CourseTable.reload();
                }).fail(function (e) {

                    if (e.responseText != null) toastr.error(e.responseText, _app.constants.toastr.title.error);
                    else
                        toastr.error(_app.constants.ajax.message.error, _app.constants.toastr.title.error);
                });
            },
            edit: function (formElements) {
                var data = $(formElements).serialize();
                $(`${modalEditId} input, ${modalEditId} select`).attr("disabled", true);
                $("#btnEdit").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: data
                }).always(function () {
                    $(`${modalEditId} input, ${modalEditId} select`).attr("disabled", false);
                    $("#btnEdit").removeLoader();
                }).done(function () {
                    $(modalEditId).modal("toggle");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    CourseTable.reload();
                }).fail(function (e) {
                    if (e.responseText != null) toastr.error(e.responseText, _app.constants.toastr.title.error);
                    else
                        toastr.error(_app.constants.ajax.message.error, _app.constants.toastr.title.error);
                });
            }
        },
        reset: {
            create: function () {
                $("#add_form_msg").addClass("m--hide").hide();
                formCreateValidate.resetForm();
                $("#Add_ComponentId").val(null).trigger("change");
                $("#Add_CourseTypeId").val(null).trigger("change");
                $("#Add_CareerId").val(null).trigger("change");
                $("#Add_AreaId").val(null).trigger("change");

                $("#Add_AcademicProgramId").parent().addClass("m--hide");
                $("#Add_AcademicProgramId").rules("remove", "required");
                $("#Add_AcademicProgramId").val(null).trigger("change");
                $("#Add_AcademicProgramId").prop('disabled', true);
            },
            edit: function () {
                $("#edit_form_msg").addClass("m--hide").hide();
                $("#Edit_ComponentId").val(null).trigger("change");
                $("#Edit_CourseTypeId").val(null).trigger("change");
                $("#Edit_CareerId").val(null).trigger("change");
                $("#Edit_AreaId").val(null).trigger("change");
                formEditValidate.reset();

                $("#Edit_AcademicProgramId").parent().addClass("m--hide");
                $("#Edit_AcademicProgramId").rules("remove", "required");
                $("#Edit_AcademicProgramId").val(null).trigger("change");
                $("#Edit_AcademicProgramId").prop('disabled', true);
            }
        },
        show: {
            edit: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/cursos/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#edit-course-form").get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Name"].value = result.name;
                    formElements["Edit_Code"].value = result.code;
                    formElements["Edit_Credits"].value = result.credits;
                    formElements["Edit_TheoreticalHours"].value = result.theoreticalHours;
                    formElements["Edit_PracticalHours"].value = result.practicalHours;
                    $("#Edit_CourseTypeId").val(result.courseTypeId).trigger("change");
                    $("#Edit_ComponentId").val(result.component).trigger("change");
                    $("#Edit_CareerId").val(result.career).trigger("change");

                    $("#Edit_AreaId").val(result.area).trigger("change", [false]);

                    console.log("program");
                    console.log(result.program);
                    if (result.program !== undefined && result.program !== null && result.program !== "") {
                        $.ajax({
                            url: `/carrera/${result.career}/programas-academicos/get`.proto().parseURL()
                        }).done(function (data) {
                            $("#Edit_AcademicProgramId").parent().removeClass("m--hide");
                            $("#Edit_AcademicProgramId").prop('disabled', false);
                            $('#Edit_AcademicProgramId').rules('add', { required: true });

                            $("#Edit_AcademicProgramId").select2({
                                data: data.items,
                                placeholder: "Selecciona un programa académico",
                                minimumResultsForSearch: 10
                            });

                            $("#Edit_AcademicProgramId").val(result.program).trigger("change");
                        });
                    }

                    mApp.unblockPage();
                    $(modalEditId).modal("toggle");
                    $(modalEditId).one("hidden.bs.modal", function () {
                        form.reset.edit();
                    });
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        }
    }

    var validate = {
        init: function () {
            formCreateValidate = $(formCreateId).validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.create(formElement);
                }
            });

            formEditValidate = $(formEditId).validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit(formElement);
                }
            });

            $("#add_course_modal .m-select2").on("change", function () {
                $(this).valid();
            });

            $("#edit_course_modal .m-select2").on("change", function () {
                $(this).valid();
            });
        }
    };

    return {
        init: function () {
            events.init();
            validate.init();
        },
        Edit: {
            show: function (id) {
                form.show.edit(id);
            }
        }
    }
}();

$(function () {
    CourseTable.init();
    Form.init();
});