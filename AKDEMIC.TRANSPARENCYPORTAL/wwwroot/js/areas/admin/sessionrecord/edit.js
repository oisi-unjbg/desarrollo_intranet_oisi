var InitApp = function () {

    var activityid = $("#financialId").val();

    var datatable = {
        report: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/administrador/sesiones/editar/${activityid}/archivos/get`.proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                serverSide: true,
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Archivo",
                        data: "name"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Facultad",
                        data: "faculty",
                        visible: EnabledFaculty
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var tpm = "";
                            if (data.isLink) {
                                tpm += `<a href="${data.url}" target='_blank' class="btn btn-info m-btn btn-sm m-btn--icon"><i class="la la-file-o"></i> Enlace</a>`;
                            } else {
                                tpm += `<a href="/documentos/${data.url}" target='_blank' class="btn btn-info m-btn btn-sm m-btn--icon"><i class="la la-download"></i> Descargar</a>`;
                            }
                            tpm += ` <a data-id="${data.id}" class="btn btn-success m-btn btn-sm m-btn--icon btn-edit"><i class="la la-edit"></i> Editar</a>`;
                            tpm += ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();

            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: function () {
                $("#data-table").on("click", ".delete", function () {
                    var id = $(this).data("id");
                    form.files.delete.confirmation(id);
                });

                $("#data-table").on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    form.files.load(id);
                    $("#editModal").modal("show");
                });
            }
        }
    };

    var form = {
        files: {
            create: function () {
                $("#createForm").validate({
                    rules: {
                        Url: {
                            url: true
                        }
                    },
                    submitHandler: function (e, f) {
                        f.preventDefault();
                        $("#createModal .m-alert").addClass("m--hide");

                        $("#btnCreate").addLoader();
                        mApp.block("#createForm");

                        var formData = new FormData($(e)[0]);
                        var isLink = $('#createForm input[name="type_filter"]:checked').val() === "1" ? false : true;
                        formData.append("IsLink", isLink);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            $("#createModal").modal("hide");
                            $("#createModal .m-alert").addClass("m--hide");

                            datatable.report.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                            else $("#createAlertText").html(_app.constants.ajax.message.error);

                            $("#createAlert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#createForm");
                            $("#btnCreate").removeLoader();
                        });
                    }
                });
            },
            edit: function () {
                $("#editFileForm").validate({
                    rules: {
                        Url: {
                            url: true
                        }
                    },
                    submitHandler: function (e, f) {
                        f.preventDefault();
                        $("#btnEditFile").addLoader();
                        mApp.block("#editFileForm");

                        var formData = new FormData($(e)[0]);
                        var isLink = $('#editFileForm input[name="type_filter"]:checked').val() === "1" ? false : true;
                        formData.append("IsLink", isLink);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            $("#editModal").modal("hide");
                            $("#editModal .m-alert").addClass("m--hide");

                            datatable.report.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                            else $("#editAlertText").html(_app.constants.ajax.message.error);

                            $("#editAlert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#editFileForm");
                            $("#btnEditFile").removeLoader();
                        });
                    }
                });
            },
            load: function (id) {
                $.ajax({
                    url: `/administrador/sesiones/editar/${id}/archivos-data/get`,
                    type: "GET"
                }).done(function (result) {
                    $('#editFileForm input[name="Id"]').val(result.id);
                    $('#editFileForm input[name="SessionRecordId"]').val(result.sessionRecordId);
                    $('#editFileForm input[name="Name"]').val(result.name);
                    if (result.date !== "") {
                        $('#editFileForm input[name="Date"]').datepicker('update', result.date);
                    }
                    if(result.facultyEnabled){
                        $('#editFileForm select[name="FacultyId"]').val(result.facultyId).trigger("change");
                    }
                    if (result.isLink) {
                        $('#editFileForm input[name="Url"]').val(result.url);
                        $('#editFileForm input[name="type_filter"][value="2"]').attr('checked', true).trigger("change");
                    } else {
                        $('#editFileForm input[name="type_filter"][value="1"]').attr('checked', true).trigger("change");
                    }

                }).fail(function (error) {
                    console.log("sucedio un error al cargar la data del archivo");
                }).always(function () {

                });
            },
            delete: {
                confirmation: function (id) {
                    swal({
                        title: "¿Está seguro?",
                        text: "Se eliminará el archivo adjunto seleccionado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/administrador/sesiones/archivos/eliminar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.report.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                }
            }
        },
        execution: {
            edit: function () {
                $("#editForm").validate({
                    submitHandler: function (e) {
                        mApp.block("#editForm");
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            swal({
                                type: "success",
                                allowOutsideClick: false,
                                title: "Hecho!",
                                text: "Datos actualizados.",
                                confirmButtonText: "Aceptar"
                            }).then(function (isConfirm) {
                                if (isConfirm) {
                                    window.location.reload();
                                }
                            });
                        }).fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#editForm");
                        });

                        return false;
                    }
                });
            }
        },   
        init: function () {
            this.files.create();
            this.execution.edit();
            this.files.edit();
        }
    };

    var summernote = {
        init: function () {
            $(".mv_summernote").summernote({
                lang: "es-ES",
                //airMode: false,
                height: 250,
                toolbar: [
                    ['style', ['style']],
                    ['font', ['bold', 'italic', 'underline', 'strikethrough', 'superscript', 'subscript', 'clear']],
                    ['fontname', ['fontname']],
                    ['fontsize', ['fontsize']],
                    ['color', ['color']],
                    ['para', ['ol', 'ul', 'paragraph', 'height']],
                    ['table', ['table']],
                    ['insert', ['link', 'video', 'hr']],
                    ['view', ['undo', 'redo', 'fullscreen', 'codeview']]
                ]
            });
        }
    };

    var events = {
        init: function () {
            $(".input_datepicker").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });

            $("#createModal").on("hidden.bs.modal",
                function (e) {
                    $("#createForm .faculty-select").val(0).trigger("change");
                    $("#createForm .div_url").addClass("d-none");
                    $("#div_file").removeClass("d-none");
                    $("#last_file").attr("href", "");
                    $("#createForm").find(".custom-file-label").text("Seleccionar archivo");
                    $("#createForm").validate().resetForm();;
                });

            $("#editModal").on("hidden.bs.modal",
                function (e) {
                    $("#editFileForm .faculty-select").val(0).trigger("change");
                    $("#editFileForm").validate().resetForm();;
                });

            $("#createForm [name='type_filter']").on("change", function () {
                var selected = $('#createForm input[name="type_filter"]:checked').val();

                if (selected === "1") {
                    $("#createForm .div_url").addClass("d-none");
                    $("#createForm .div_file").removeClass("d-none");
                } else {
                    $("#createForm .div_url").removeClass("d-none");
                    $("#createForm .div_file").addClass("d-none");
                }
            });

            $("#editFileForm [name='type_filter']").on("change", function () {
                var selected = $('#editFileForm input[name="type_filter"]:checked').val();

                if (selected === "1") {
                    $("#editFileForm .div_url").addClass("d-none");
                    $("#editFileForm .div_file").removeClass("d-none");
                } else {
                    $("#editFileForm .div_url").removeClass("d-none");
                    $("#editFileForm .div_file").addClass("d-none");
                }
            })
        }
    };

    var select = {
        faculty: {
            load: function () {
                $.ajax({
                    url: "/facultades/get",
                    type : "GEt"
                })
                .done(function (result) {
                    $("#createForm .faculty-select").select2({
                        data: result,
                        dropdownParent: $('#createModal')
                    });

                    $("#editFileForm .faculty-select").select2({
                        data: result,
                        dropdownParent: $('#editModal')
                    });

                    $(".faculty-select").select2({
                        data: result
                    });

                    $(".faculty-select").val($("#faculty_value_select").val()).trigger("change");

                })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.faculty.init();
        }
    }

    return {
        init: function () {
            events.init();
            datatable.report.init();
            form.init();
            summernote.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});