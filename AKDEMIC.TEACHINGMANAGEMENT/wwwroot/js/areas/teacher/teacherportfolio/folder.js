var index = function () {

    var FolderValue = $("#Folder_Value").val();

    var dropzone = {
        init: function () {
            var myDropzone = new Dropzone("#dropzone", {
                dictDefaultMessage: "Arrastre y suelte sus archivos aquí."
            });

            myDropzone.on("complete", file => {
                datatable.files.reload();
            });
        }
    }

    var datatable = {
        files: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/portafolio/get-portafolio-archivos-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.folder = FolderValue;
                    }
                },
                columns: [
                    {
                        data: "createdAt",
                        title: "Fec. Subida"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var fileExt = data.file.split('.').pop();
                            var tpm = "";
                            tpm += `<a href="/documentos/${data.file}" target="_blank" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download" title="Descargar"></i></a> `;
                            if (fileExt == "pdf") {
                                tpm += `<button data-text="${data.name}" data-path="${data.file}" class="btn btn-info btn-preview m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-eye" title="Previsualizar"></i></button> `;
                            }
                            tpm += `<button data-id="${data.id}" class="btn btn-danger btn-delete m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash" title="Eliminar"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onPreview: function () {
                    $("#folder_files_datatable").on("click", ".btn-preview", function () {
                        var title = $(this).data("text");
                        var path = $(this).data("path");

                        modal.preview.show(title, `/documentos/${path}`);
                    })
                },
                onDelete: function () {
                    $("#folder_files_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: '¿Está seguro?',
                            text: "El documento será eliminado permanentemente",
                            type: 'warning',
                            showCancelButton: true,
                            confirmButtonText: 'Sí, eliminarlo',
                            confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                            cancelButtonText: 'Cancelar',
                            showLoaderOnConfirm: true,
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: "/docente/portafolio/eliminar",
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.files.reload();
                                            swal({
                                                type: 'success',
                                                title: 'Completado',
                                                text: 'El documento ha sido eliminada con éxito',
                                                confirmButtonText: 'Excelente'
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: 'error',
                                                title: 'Error',
                                                confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                                confirmButtonText: 'Entendido',
                                                text: e.responseText
                                            });
                                        }
                                    });
                                })
                            },
                            allowOutsideClick: () => !swal.isLoading()
                        });

                    })
                },
                init: function () {
                    this.onDelete();
                    this.onPreview();
                }
            },
            reload: function () {
                datatable.files.object.ajax.reload();
            },
            init: function () {
                datatable.files.object = $("#folder_files_datatable").DataTable(datatable.files.options);
                datatable.files.events.init();
            }
        },
        init: function () {
            datatable.files.init();
        }
    }

    var modal = {
        preview: {
            object: $("#modal_preview"),
            show: function (title, path) {
                modal.preview.object.find(".modal-title").text(title);
                $("#embed_pdf").attr("src", path);
                modal.preview.object.modal("show");
            }
        }
    }

    return {
        init: function () {
            datatable.init();
            dropzone.init();
        }
    }
}();

$(() => {
    index.init();
});