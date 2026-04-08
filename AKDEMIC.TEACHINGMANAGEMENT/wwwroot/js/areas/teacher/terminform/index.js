var index = function () {

    var datatable = {
        byHalfTerm: {
            object: null,
            termInformId: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: true,
                bInfo: false,
                ajax: {
                    url: "/docente/informes/get-medio-ciclo",
                    method: 'GET',
                    dataSrc: "details",
                    complete: function (data) {
                        if (data.responseJSON.completed) {
                            $("#finished_halftterm").removeClass("d-none");
                            $("#terminform_halftterm").addClass("d-none");

                        } else {
                            if (!data.responseJSON.anyByTerm) {
                                $("#any_terminform").removeClass("d-none");
                            }

                            if (!data.responseJSON.isBySection) {
                                $("#form_terminform_teacher").removeClass("d-none");
                                $("#tbl-halfterm").addClass("d-none");
                                $("#form_terminform_teacher").find("[name='TermInformId']").val(data.responseJSON.id);
                            }

                            if (!data.responseJSON.hasError) {
                                datatable.byHalfTerm.termInformId = data.responseJSON.id;
                                $("#terminform_halftterm").removeClass("d-none");
                                $("#terminform_halftterm").find(".type").text(data.responseJSON.type.toUpperCase());
                                $("#terminform_halftterm").find(".request_type").text(data.responseJSON.requestType);
                                $("#terminform_halftterm").find(".date").text(`${data.responseJSON.dateStart} - ${data.responseJSON.dateEnd}`);
                            }
                        }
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
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = `<button data-sectionid='${row.sectionId}' class="upload-file btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="fa flaticon-upload"></i><span>Subir Archivo</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: {
                onUploadFile: function () {
                    $("#tbl-halfterm").on("click", ".upload-file", function () {
                        var sectionId = $(this).data("sectionid");
                        modal.uploadFile.object.find("[name='SectionId']").val(sectionId);
                        modal.uploadFile.object.find("[name='TermInformId']").val(datatable.byHalfTerm.termInformId);
                        modal.uploadFile.object.modal("show");
                    });
                },
                init: function () {
                    this.onUploadFile();
                }
            },
            init: function () {
                this.object = $("#tbl-halfterm").DataTable(this.options);
                this.events.init();
            }
        },
        byEndTerm: {
            object: null,
            termInformId: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: true,
                bInfo: false,
                ajax: {
                    url: "/docente/informes/get-fin-ciclo",
                    method: 'GET',
                    dataSrc: "details",
                    complete: function (data) {
                        if (data.responseJSON.completed) {
                            $("#finished_endterm").removeClass("d-none");
                            $("#terminform_endterm").addClass("d-none");
                        } else {
                            if (!data.responseJSON.anyByTerm) {
                                $("#any_terminform").removeClass("d-none");
                                $("#terminform_endterm").addClass("d-none");
                            }

                            if (!data.responseJSON.isBySection) {
                                $("#form_terminform_teacher_2").removeClass("d-none");
                                $("#tbl-endterm").addClass("d-none");
                                $("#form_terminform_teacher_2").find("[name='TermInformId']").val(data.responseJSON.id);
                            }

                            if (!data.responseJSON.hasError) {
                                datatable.byEndTerm.termInformId = data.responseJSON.id;
                                $("#terminform_endterm").removeClass("d-none");
                                $("#terminform_endterm").find(".type").text(data.responseJSON.type.toUpperCase());
                                $("#terminform_endterm").find(".request_type").text(data.responseJSON.requestType);
                                $("#terminform_endterm").find(".date").text(`${data.responseJSON.dateStart} - ${data.responseJSON.dateEnd}`);
                            }
                        }
                       
                    },
                    error: function (xhr, error, code) {
                        console.log(xhr);
                        console.log(code);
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
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = `<button data-sectionid='${row.sectionId}' class="upload-file  btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="fa flaticon-upload"></i><span>Subir Archivo</span></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: {
                onUploadFile: function () {
                    $("#tbl-endterm").on("click", ".upload-file", function () {
                        var sectionId = $(this).data("sectionid");
                        modal.uploadFile.object.find("[name='SectionId']").val(sectionId);
                        modal.uploadFile.object.find("[name='TermInformId']").val(datatable.byEndTerm.termInformId);
                        modal.uploadFile.object.modal("show");
                    });
                },
                init: function () {
                    this.onUploadFile();
                }
            },
            init: function () {
                this.object = $("#tbl-endterm").DataTable(this.options);
                this.events.init();
            }
        },
        init: function () {
            this.byHalfTerm.init();
            this.byEndTerm.init();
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
                            url: "/docente/informes/subir-archivo",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.byEndTerm.reload();
                                datatable.byHalfTerm.reload();
                                modal.uploadFile.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Archivo entregado satisfactoriamente.",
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
            events: {
                onHidden: function () {
                    modal.uploadFile.object.on('hidden.bs.modal', function (e) {
                        modal.uploadFile.form.object.resetForm();
                        modal.uploadFile.object.find("[name='File']").val(null);
                        modal.uploadFile.object.find(".custom-file-label").text("Seleccionar un archivo");

                    });
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            modal.uploadFile.init();
        }
    };

    var events = {
        uploadTeacherFile: {
            form: {
                object: $("#form_terminform_teacher").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = $("#form_terminform_teacher").find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        $.ajax({
                            url: "/docente/informes/subir-archivo",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.byEndTerm.reload();
                                datatable.byHalfTerm.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Archivo entregado satisfactoriamente.",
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
            form2: {
                object: $("#form_terminform_teacher_2").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = $("#form_terminform_teacher_2").find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        $.ajax({
                            url: "/docente/informes/subir-archivo",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.byEndTerm.reload();
                                datatable.byHalfTerm.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Archivo entregado satisfactoriamente.",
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
            }
        }
    };

    return {
        init: function () {
            datatable.init();
            modal.init();
        }
    };
}();

$(() => {
    index.init();
});