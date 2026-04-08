var indexTeacher = function () {

    var datatable = {
        syllabusRequest: {
            object: null,
            options: {
                ajax: {
                    url: "/profesor/silabo/get-solicitudes",
                    type: "GET"
                },
                columns: [
                    {
                        data: "curriculum",
                        title: "Plan de Estudios"
                    },
                    {
                        data: null,
                        title: "Curso",
                        render: function (row) {
                            var tpm = "";
                            tpm += `${row.courseCode} ${row.courseName}`;
                            return tpm;
                        }
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            switch (row.syllabusStatus) {
                                case 0:
                                    return '<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>';
                                case 1:
                                    return '<span class="m-badge m-badge--info m-badge--wide">En proceso</span>';
                                case 2:
                                    return '<span class="m-badge m-badge--primary m-badge--wide">Presentado</span>';
                                case 3:
                                    return '<span class="m-badge m-badge--warning m-badge--wide">Con observaciones</span>';
                                case 4:
                                    return '<span class="m-badge m-badge--secondary m-badge--wide">En validación</span>';
                            }
                        }
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            var tpm = "";
                            if (row.syllabus === null) {
                                if (row.onlyDigital) {
                                    tpm += `<button data-requestid='${row.requestId}' data-courseid='${row.courseId}' data-termid='${row.termId}' data-curriculumid='${row.curriculumId}' class="btn btn-primary btn-sm m-btn m-btn--icon btn-attach-only-digital" title="Silabo"><span><i class="la la-edit"></i><span>Registrar Silabo</span></span></button>`;
                                } else {
                                    tpm += `<button data-requestid='${row.requestId}' data-courseid='${row.courseId}' data-termid='${row.termId}' data-curriculumid='${row.curriculumId}' class="btn btn-primary btn-sm m-btn m-btn--icon btn-attach" title="Silabo"><span><i class="la la-edit"></i><span>Registrar Silabo</span></span></button>`;
                                }

                            } else {
                                if (row.syllabus.isDigital) {
                                    tpm += `<a href='/admin/curso-silabo/curso/${row.courseId}/periodo/${row.termId}/plan/${row.curriculumId}/silabo' class="btn btn-primary btn-sm m-btn m-btn--icon" title="Ir Silabo"><span><i class="la la-eye"></i><span>Ir al Silabo</span></span></a>`;
                                } else {
                                    tpm += `<a target='_blank' href='/profesor/silabo/descargar/${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon" title="Descargar Silabo"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
                                }

                                if (!row.onlyDigital) {
                                    tpm += `<button data-courseid='${row.courseId}' data-termid='${row.termId}' class="ml-1 btn btn-primary btn-sm m-btn m-btn--icon btn-remake" title="Editar"><span><i class="la la-edit"></i><span>Rehacer</span></span></button>`;
                                }
                            }
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                datatable.syllabusRequest.object = $("#syllabus_request_table").DataTable(datatable.syllabusRequest.options);
            }
        },
        init: function () {
            datatable.syllabusRequest.init();
        }
    };

    var form = {
        syllabusRequest: {
            object: $("#add-syllabus-request-form").validate({
                submitHandler: function (formElement, e) {
                    $("#btnSaveSyllabus").addLoader();
                    var formData = new FormData(formElement);

                    $.ajax({
                        url: "/profesor/silabo/subir-silabo",
                        type: "POST",
                        contentType: false,
                        processData: false,
                        data: formData
                    })
                        .done(function () {
                            var isChecked = $("#add-syllabus-request-form").find("[name='isDigital']").is(":checked");
                            if (isChecked) {
                                var courseId = $("#syllabus_request_modal").find("[name='CourseId']").val();
                                var termId = $("#syllabus_request_modal").find("[name='TermId']").val();
                                var curriculumId = $("#syllabus_request_modal").find("[name='CurriculumId']").val();
                                window.location.href = `/admin/curso-silabo/curso/${courseId}/periodo/${termId}/plan/${curriculumId}/silabo`;
                            } else {
                                datatable.syllabusRequest.reload();
                                $("#syllabus_request_modal").modal("hide");
                                $("#btnSaveSyllabus").removeLoader();
                                $("#add-syllabus-request-form").find(".custom-file-label").html("Seleccionar archivo");
                                $("#add-syllabus-request-form").find("[name='File']").val(null);
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Silabo agregado satisfactoriamente",
                                    confirmButtonText: "Excelente"
                                });
                            }

                        })
                        .fail(function (e) {
                            $("#btnSaveSyllabus").removeLoader();
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Entendido",
                                text: e.responseText
                            });
                        })
                }
            })
        }
    }

    var events = {
        onRemake: function () {
            $("#syllabus_request_table").on("click", ".btn-remake", function () {
                var courseId = $(this).data("courseid");
                var termId = $(this).data("termid");

                swal({
                    title: "¿Está seguro?",
                    text: "La solicitud será eliminada y podrá volver a cargar el sílabo.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/profesor/silabo/rehacer?courseId=${courseId}&termId=${termId}`,
                                type: "GET"
                            })
                                .done(function (e) {
                                    datatable.syllabusRequest.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La solicitud ha sido eliminada con éxito.",
                                        confirmButtonText: "Excelente"
                                    });
                                })
                                .fail(function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                })
                        });
                    }
                });
            })
        },
        attachSyllabusDigital: function () {
            $("#syllabus_request_table").on('click', '.btn-attach', function () {
                $("#syllabus_request_modal").find("[name='CourseId']").val($(this).data("courseid"));
                $("#syllabus_request_modal").find("[name='TermId']").val($(this).data("termid"));
                $("#syllabus_request_modal").find("[name='CurriculumId']").val($(this).data("curriculumid"));
                $("#syllabus_request_modal").find("[name='SyllabusRequestId']").val($(this).data("requestid"));

                $("#syllabus_request_modal").modal("show");
            });

            $("#syllabus_request_modal").on('hidden.bs.modal', function (e) {
                $("#add-syllabus-request-form").find(".custom-file-label").html("Seleccionar archivo");
                $("#add-syllabus-request-form").find("[name='File']").val(null);
            })

        },
        init: function () {
            events.onRemake();
            events.attachSyllabusDigital();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    indexTeacher.init();
})