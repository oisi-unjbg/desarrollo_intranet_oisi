var report = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/informes/reporte-get",
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#select_terms").val();
                        data.type = $("#select_types").val();
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [

                    {
                        data: "teacher",
                        title: "Docente"
                    },
                    {
                        data: "code",
                        title: "Código Curso"
                    },
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Sección"
                    },
                    {
                        data: null,
                        title: "Estado",
                        render: function (row) {
                            var tpm = "";
                            if (row.inform == null) {
                                tpm += `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                            }
                            else {
                                tpm += `<span class="m-badge m-badge--primary m-badge--wide">Entregado</span>`;
                            }

                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Fec. Presentación",
                        render: function (row) {
                            var tpm = "-";
                            if (row.inform != null) {
                                tpm = row.inform.createdAt
                            }

                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            if (row.inform != null) {
                                tpm += `<a target="_blank" href="/documentos/${row.inform.url}" class="btn-sm btn btn-primary m-btn m-btn--icon m-btn--icon-only btn-download"><i class="la la-download"></i></a> `;
                                tpm += `<button type='button' data-id='${row.inform.id}' class="btn-delete btn btn-danger m-btn btn-sm m-btn m-btn--icon"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                            } else {
                                tpm += `<button data-teacherid='${row.teacherId}' data-sectionid='${row.sectionId}' data-terminformid='${row.termInformId}' type='button' class="btn-sm btn-show-upload-file btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-upload"></i><span>Adjuntar</span></span></button>`;
                            }
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (this.object === null) {
                    this.object = $("#ajax_data").DataTable(this.options);
                } else {
                    this.object.ajax.reload();

                }
            }
        }
    };

    var modal = {
        uploadFile: {
            object: $("#modal_upload_file"),
            form: {
                object: $("#upload_file_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.uploadFile.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        $.ajax({
                            url: "/admin/informes/subir-archivo",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.report.reload();
                                modal.uploadFile.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Archivo guardado satisfactoriamente.",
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
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            show: function (sectionId, termInformId, teacherId) {
                modal.uploadFile.object.find("[name='TermInformId']").val(termInformId);
                modal.uploadFile.object.find("[name='SectionId']").val(sectionId);
                modal.uploadFile.object.find("[name='TeacherId']").val(teacherId);
                modal.uploadFile.object.modal("show");
            }
        }
    }

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get/v2",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select_terms").select2({
                            placeholder: "Seleccionar periodo",
                            data: e
                        });
                    });
            },
            init: function () {
                this.load();
            }
        },
        type: {
            load: function () {
                $("#select_types").select2({
                    minimumResultsForSearch: -1
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.term.init();
            this.type.init();
        }
    };

    var events = {
        getInfo: function () {
            var termId = $("#select_terms").val();
            var type = $("#select_types").val();

            $.ajax({
                url: `/admin/informes/get-detalles?termId=${termId}&type=${type}`,
                type: "GET"
            })
                .done(function (e) {
                    $("#alert").removeClass("d-none");

                    var text = "No se han encontrado solicitudes para los filtros seleccionados.";
                    if (e !== null && e !== undefined) {
                        text = `Solicitud ${e.requestType}.`;
                    }
                    $("#alert_text").html(text);
                });
        },
        onShowUploadFile: function () {
            $("#ajax_data").on("click", ".btn-show-upload-file", function () {
                var sectionId = $(this).data("sectionid");
                var teacherid = $(this).data("teacherid");
                var termInformId = $(this).data("terminformid");

                modal.uploadFile.show(sectionId, termInformId, teacherid);
            })
        },
        onDelete: function () {
            $("#ajax_data").on("click", ".btn-delete", function () {

                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El documento será eliminado.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/informes/eliminar-archivo?id=${id}`,
                                type: "POST"
                            })
                                .done(function (e) {
                                    datatable.report.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El informe ha sido eliminado con éxito.",
                                        confirmButtonText: "Excelente"
                                    });
                                })
                                .fail(function (e) {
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
        onChange: function () {
            $("#btn_search").on("click", function () {
                datatable.report.reload();
                events.getInfo();
            });
        },
        init: function () {
            this.onChange();
            this.onDelete();
            this.onShowUploadFile();
        }
    };

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(() => {
    report.init();
});