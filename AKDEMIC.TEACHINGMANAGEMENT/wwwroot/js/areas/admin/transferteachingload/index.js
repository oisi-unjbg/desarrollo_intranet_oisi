var index = function () {

    var datatable = {
        teachers: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/transferir-carga/get-docentes-carga/datatable",
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#TermId").val();
                        data.teacherId = $("#teacher_select").val();
                    }
                },
                columns: [
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Sección"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "isPrincipal",
                        title: "¿Es principal?",
                        render: function (row) {
                            return row ? "Sí" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-course="${row.course}" data-section="${row.section}" data-id="${row.id}" class="btn-transfer btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-send"></i><span>Transferir</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.teachers.object == null) {
                    datatable.teachers.object = $("#data-table").DataTable(datatable.teachers.options);
                } else {
                    datatable.teachers.object.ajax.reload();
                }
            },
            events: {
                onTransfer: function () {
                    $("#data-table").on("click", ".btn-transfer", function () {
                        var id = $(this).data("id");
                        var course = $(this).data("course");
                        var section = $(this).data("section");
                        modal.transfer.show(id, course, section);
                    })
                },
                init: function () {
                    this.onTransfer();
                }
            },
            init: function () {
                datatable.teachers.events.init();
            }
        },
        init: function () {
            datatable.teachers.init();
        }
    }

    var modal = {
        transfer: {
            object: $("#transfer_modal"),
            form: {
                object: $("#transfer_form").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);
                        modal.transfer.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            type: "POST",
                            url: `/admin/transferir-carga/validar`.proto().parseURL(),
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/transferir-carga/transferir`.proto().parseURL(),
                                    data: formData,
                                    contentType: false,
                                    processData: false
                                })
                                    .done(function () {
                                        datatable.teachers.reload();
                                        modal.transfer.object.modal("hide");
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Transferencia realizada con éxito.",
                                            confirmButtonText: "Aceptar"
                                        });
                                    })
                                    .fail(function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    })
                                    .always(function () {
                                        modal.transfer.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                    })
                            })
                            .fail(function (e) {
                                swal({
                                    title: 'Observaciones',
                                    text: e.responseText,
                                    type: "warning",
                                    showCancelButton: true,
                                    confirmButtonText: "Sí, transferir",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    cancelButtonText: "No",
                                    showLoaderOnConfirm: true,
                                    allowOutsideClick: () => !swal.isLoading(),
                                    preConfirm: () => {
                                        return new Promise((resolve) => {
                                            $.ajax({
                                                type: "POST",
                                                url: `/admin/transferir-carga/transferir`.proto().parseURL(),
                                                data: formData,
                                                contentType: false,
                                                processData: false
                                            })
                                                .done(function () {
                                                    datatable.teachers.reload();
                                                    modal.transfer.object.modal("hide");
                                                    swal({
                                                        type: "success",
                                                        title: "Completado",
                                                        text: "Transferencia realizada con éxito.",
                                                        confirmButtonText: "Aceptar"
                                                    });
                                                })
                                                .fail(function (e) {
                                                    swal({
                                                        type: "error",
                                                        title: "Error",
                                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                        confirmButtonText: "Aceptar",
                                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                                    });
                                                })
                                                .always(function () {
                                                    modal.transfer.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                                })
                                        });
                                    }
                                })
                                    .then((result) => {
                                        if (!result.isConfirmed) {
                                            modal.transfer.object.modal("hide");
                                            modal.transfer.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                        }
                                    })
                            })
                    }
                })
            },
            show: function (id, course, section) {
                modal.transfer.object.find("[name='Id']").val(id);
                $("#modal_section_name").val(section);
                $("#modal_course_current").val(course);
                modal.transfer.object.modal("show");
            },
            onHidden: function () {
                modal.transfer.object.on('hidden.bs.modal', function (e) {
                    modal.transfer.object.find("[name='TeacherId']").val(null).trigger("change");
                })
            },
            init: function () {
                this.onHidden();
            }
        },
        init: function () {
            modal.transfer.init();
        }
    }

    var select = {
        teacher: {
            init: function () {
                $("#teacher_select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/profesores/get/v2`).proto().parseURL(),
                        data: function (params) {
                            var query = {
                                searchValue: params.term,
                                page: params.page || 1,
                                isActive: true
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione docente"
                });


                modal.transfer.object.find("[name='TeacherId']").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/profesores/get/v2`).proto().parseURL(),
                        data: function (params) {
                            var query = {
                                searchValue: params.term,
                                page: params.page || 1,
                                isActive: true
                            };
                            return query;
                        }
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione docente"
                });
            }
        },
        init: function () {
            select.teacher.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#btn_search").on("click", function () {
                datatable.teachers.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
            modal.init();
        }
    }
}();

$(() => {
    index.init();
});