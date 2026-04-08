var InitApp = function () {

    var summernote = {
        init: function () {
            $(".mv_summernote").summernote({
                lang: "es-ES",
                airMode: false,
                height: 350,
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
            })
        }
    };

    var datatable = {
        files: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/administrador/posgrado/archivos/get`.proto().parseURL(),
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name",
                        orderable: false
                    },
                    {
                        title: "Documento",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.isLink) {
                                template = `<a href="${data.path}" class='btn btn-info m-btn btn-sm m-btn--icon' target='_blank'><i class='la la-external-link'></i> Enlace </a>`;
                            }
                            else {
                                template = `<a href="/administrador/posgrado/archivos/descargar/${data.id}" class='btn btn-primary m-btn btn-sm m-btn--icon' target='_blank'><i class='la la-file-pdf-o'></i> Documento </a>`;
                            }

                            return template;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";

                            template = `<button class='btn btn-info m-btn btn-sm m-btn--icon btn-edit' data-object="${data.proto().encode()}" data-id='${data.id}'><span><i class='la la-edit'></i><span>Editar</span></span></button>`
                                + ` <button class='btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only'  data-id='${data.id}'><i class='la la-trash'></i></button>`;

                            return template;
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
                $('#data-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.files.edit.show(object);
                });
                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.files.delete(id);
                });
            }
        },
        init: function () {
            this.files.init();
        }

    };

    var form = {
        update: {
            object: $("#general-form").validate({
                submitHandler: function (e) {
                    mApp.block("#general-form");
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock("#general-form");
                    });

                    return false;
                }
            })
        },
        files: {
            create: {
                object: $("#add-file-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#add-file-modal .modal-content");

                        var formData = new FormData(document.getElementById('add-file-form'));
                        $.ajax({
                            url: $(e).attr("action"),
                            type: 'POST',
                            cache: false,
                            contentType: false,
                            processData: false,
                            data: formData
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);

                            $(".m-alert").addClass("m--hide");
                            $("#add-file-modal").modal("hide");

                            datatable.files.reload();
                            form.files.create.clear();
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#create-file-alert-txt").html(error.responseText);
                            else $("#create-file-alert-txt").html(_app.constants.ajax.message.error);

                            $("#create-file-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#add-file-modal .modal-content");
                        });

                    }
                }),
                show: function () {
                    $("#add-file-modal").modal("toggle");
                    $("#add-file-modal").one("hidden.bs.modal",
                        function (e) {
                            form.create.clear();
                        });
                },
                clear: function () {
                    $("#c-file-text").html("Seleccione un archivo");
                    this.object.resetForm();
                }
            },
            edit: {
                object: $("#edit-file-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#edit-file-modal .modal-content");

                        var formData = new FormData(document.getElementById('edit-file-form'));
                        $.ajax({
                            url: $(e).attr("action"),
                            type: 'POST',
                            cache: false,
                            contentType: false,
                            processData: false,
                            data: formData
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);

                            $(".m-alert").addClass("m--hide");
                            $("#edit-file-modal").modal("hide");

                            datatable.files.reload();
                            form.files.edit.clear();
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#edit-file-alert-txt").html(error.responseText);
                            else $("#edit-file-alert-txt").html(_app.constants.ajax.message.error);

                            $("#edit-file-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#edit-file-modal .modal-content");
                        });
                    }
                }),
                show: function (object) {
                    console.log(object.id);
                    $("#e-id").val(object.id);
                    $("#e-name").val(object.name);

                    if (object.isLink) {
                        $("#e-link-container").removeClass("m--hide");
                        $("#e-file-container").addClass("m--hide");
                        $("#e-current-file-container").addClass("m--hide");

                        $("#e-is-link").prop("checked", true)
                        $("#e-link").val(object.path);
                    }
                    else {
                        $("#e-link-container").addClass("m--hide");
                        $("#e-file-container").removeClass("m--hide");
                        $("#e-current-file-container").removeClass("m--hide");

                        $("#e-is-file").prop("checked", true)
                        $("#e-current-file").attr("href", `/administrador/reglamento-academico/directivas/descargar/${object.id}`);
                    }

                    $("#edit-file-modal").modal("show");
                },
                clear: function () {
                    $("#e-file-text").html("Seleccione un archivo");
                    this.object.resetForm();
                }
            },
            delete: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El archivo seleccionado será eliminada.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/administrador/posgrado/archivos/eliminar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El archivo ha sido eliminado con éxito",
                                        confirmButtonText: "Entendido"
                                    })
                                        .then(datatable.files.reload());
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un problema al eliminar el archivo"
                                    });
                                }
                            });
                        });
                    },
                    allowOutsideClick: () => !swal.isLoading()
                });
            }
        }
    };

    var events = {
        init: function () {
            $('#c-is-file').click(function () {
                if (this.checked) {
                    $("#c-link-container").addClass("m--hide");
                    $("#c-file-container").removeClass("m--hide");
                }
            });

            $('#c-is-link').click(function () {
                if (this.checked) {
                    $("#c-link-container").removeClass("m--hide");
                    $("#c-file-container").addClass("m--hide");
                }
            });


            $('#e-is-file').click(function () {
                if (this.checked) {
                    $("#e-link-container").addClass("m--hide");
                    $("#e-file-container").removeClass("m--hide");
                }
            });

            $('#e-is-link').click(function () {
                if (this.checked) {
                    $("#e-link-container").removeClass("m--hide");
                    $("#e-file-container").addClass("m--hide");
                }
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            summernote.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
});