var InitApp = function () {
    var didacticalMaterialId = $("#DidacticalMaterialId").val();
    var datatable = {
        files: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/material-didactico/${didacticalMaterialId}/archivos/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Archivo",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var tpm = "";
                            tpm += `<a href="/documentos/${data.filePath}" target='_blank' class="btn btn-info m-btn btn-sm m-btn--icon"><i class="la la-download"></i> Descargar</a>`;
                            tpm += ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on("click", ".delete", function () {
                    var id = $(this).data("id");
                    form.files.delete.confirmation(id);
                });
            }
        },
        init: function () {
            this.didacticalmaterial.init();
        }
    };

    var form = {
        files: {
            create: function () {
                $("#createForm").validate({
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        $(".m-alert").addClass("m--hide");
                        mApp.block("#createForm");
                        var formData = new FormData(form);
                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            datatable.files.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                            else $("#createAlertText").html(_app.constants.ajax.message.error);

                            $("#createAlert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#createForm");
                        });
                    }
                });
            },
            delete: {
                confirmation: function (id) {
                    swal({
                        title: "¿Está seguro?",
                        text: "Se eliminará el archivo adjunto seleccionado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: ("/admin/material-didactico/archivos/eliminar").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El archivo ha sido eliminado con exito",
                                            confirmButtonText: "Excelente"
                                        }).then(datatable.files.reload());
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "El archivopresenta información relacionada"
                                        });
                                    }
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });                    
                }
            }
        },
        didacticalmaterial: {
            edit: function () {
                $("#editForm").validate({
                    submitHandler: function (e) {
                        mApp.block("#editForm");
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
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
            this.didacticalmaterial.edit();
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
            $("#createModal").on("hidden.bs.modal",
                function (e) {
                    $("#createForm").find(".custom-file-label").text("Seleccionar archivo");
                    $("#createForm").validate().resetForm();;
                });

            $("#btnCreate").on("click", function () {
                form.files.create();
            });
        }
    };

    return {
        init: function () {
            events.init();
            datatable.files.init();
            form.init();
            summernote.init();
        }
    };
}();

$(function () {
    InitApp.init();
});