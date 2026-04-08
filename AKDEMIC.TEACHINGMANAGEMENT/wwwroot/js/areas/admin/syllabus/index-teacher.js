var solicitudeIndex = function () {
  
    var datatable = {
        object: null,
        options: {
            ajax: {
                type: "GET",
                url: "/admin/silabo/getsolicitudes",
                dataType: 'json',
                data: function (data) {
                    data.searchValue = $("#search").val();
                }
            },
            columns: [
                {
                    data: 'courseCode',
                    title: 'Código'
                },
                {
                    data: 'courseName',
                    title: 'Curso'
                },
                {
                    data: 'curriculum',
                    title: 'Plan de Estudio'
                },
                {
                    data: 'requestName',
                    title: 'Solicitud'
                },
                {
                    data: 'term',
                    title: 'Periodo Académico'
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
                    data: 'presentationDate',
                    title: 'Fec. Presentación'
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
                                tpm += `<a target='_blank' href='/admin/silabo/descargar/silabo/${row.syllabus.id}' class="btn btn-primary btn-sm m-btn m-btn--icon" title="Descargar Silabo"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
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
        init: function () {
            datatable.object = $("#ajax_data").DataTable(datatable.options);
        }
    }

    var events = {
        onRemake: function () {
            $("#ajax_data").on("click",".btn-remake",function () {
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
                                url: `/admin/silabo/rehacer?courseId=${courseId}&termId=${termId}`,
                                type: "GET"
                            })
                                .done(function (e) {
                                    datatable.object.ajax.reload();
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
        onChangeDigital: function () {
            $("#add-form").find("[name='isDigital']").on("change", function () {
                if ($(this).is(":checked")) {
                    $("#collpase-file").collapse("hide");
                    $("#btnSaveSyllabus").text("Ir al Silabo Digital");

                    $("#File").rules("remove");

                } else {
                    $("#collpase-file").collapse("show");

                    $("#File").rules("add", {
                        required : true
                    });

                    $("#btnSaveSyllabus").text("Subir");
                }
            })
        },
        init: function () {
            this.onChangeDigital();
            this.onRemake();
            datatable.object.on('click', '.btn-attach', function () {
                $("#CourseId").val($(this).data("courseid"));
                $("#TermId").val($(this).data("termid"));
                $("#CurriculumId").val($(this).data("curriculumid"));
                $("#SyllabusRequestId").val($(this).data("requestid"));

                $("#detail_modal").modal("show");
            });

            datatable.object.on("click", ".btn-attach-only-digital", function () {
                var $btn = $(this);
                $btn.addLoader();
                var courseId = $(this).data("courseid");
                var termId = $(this).data("termid");
                var curriculumId = $(this).data("curriculumid");
                var syllabusRequestId = $(this).data("requestid");

                var formData = new FormData();
                formData.append("TermId", termId);
                formData.append("CourseId", courseId);
                formData.append("CurriculumId", curriculumId);
                formData.append("SyllabusRequestId", syllabusRequestId);

                $.ajax({
                    type: "POST",
                    url: "/admin/silabo/silabo",
                    contentType: false,
                    processData: false,
                    data: formData
                })
                    .done(function (e) {
                        window.location.href = `/admin/curso-silabo/curso/${courseId}/periodo/${termId}/plan/${curriculumId}/silabo`;
                    })
                    .fail(function (e) {
                        $btn.removeLoader();
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: e.responseText
                        });
                    });
            });

            $('#File').on('change', function () {
                let fileName = $(this).val();
                $(this).next().next().html(fileName);
            });           

            $("#search").doneTyping(function () {
                datatable.object.ajax.reload();
            })
        }
    };
    
    var validate = {
        init: function () {
            $("#add-form").validate({
                submitHandler: function (formElement,e) {
                    $("#btnSaveSyllabus").addLoader();
                    var formData = new FormData(formElement);

                    $.ajax({
                        url: "/admin/silabo/silabo",
                        type: "POST",
                        contentType: false,
                        processData: false,
                        data: formData
                    })
                        .done(function () {
                            var isChecked = $("#add-form").find("[name='isDigital']").is(":checked");
                            if (isChecked) {
                                var courseId = $("#CourseId").val();
                                var termId = $("#TermId").val();
                                var curriculumId = $("#CurriculumId").val();
                                window.location.href = `/admin/curso-silabo/curso/${courseId}/periodo/${termId}/plan/${curriculumId}/silabo`;
                            } else {
                                datatable.object.ajax.reload();
                                $("#detail_modal").modal("hide");
                                $("#btnSaveSyllabus").removeLoader();
                                $("#add-form").find(".custom-file-label").html("Seleccionar archivo");
                                $("#File").val(null);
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
            }); 
        }
    }

    return {
        init: function () {
            datatable.init();
            validate.init();
            events.init();
            
        }
    }
}();

$(function () {
    solicitudeIndex.init();
});