var index = function () {
    var FileDatatable = {
        datatable: null,
        dataTableId: "#files-datatable",
        options: getSimpleDataTableConfiguration({
            url: `/admin/archivos/get-datatable`.proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "number",
                    title: "N°"
                },
                {
                    data: "publicationDate",
                    title: "Fec. Publicación"
                },
                {
                    data: "name",
                    title: "Título"
                },
                {
                    data: "statusText",
                    title: "Estado"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tpm = "";
                        tpm += `<a target="_blank" href="/imagenes/${row.path}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a> `;
                        tpm += `<button data-id="${row.id}" class="btn-edit-standard btn btn-info m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button>`;
                        tpm += `<button data-id="${row.id}" class="btn-delete-standard btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                        
                        return tpm;
                    }
                }
            ]
        }),
        reload: function () {
            FileDatatable.datatable.ajax.reload();
        },
        loadTable: function () {
            FileDatatable.datatable = $(FileDatatable.dataTableId).DataTable(FileDatatable.options);
        },
        events: {
            onDelete: function () {
                $(FileDatatable.dataTableId).on("click", '.btn-delete-standard', function () {
                    var id = $(this).data("id");

                    swal({
                        type: "warning",
                        title: "Eliminará el archivo seleccionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/archivos/eliminar?id=${id}`.proto().parseURL()
                                })
                                    .done(function (data) {
                                        FileDatatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Archivo eliminado satisfactoriamente.",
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
                                    });
                            });
                        }
                    });
                });
            },
            onEdit: function () {
                $(FileDatatable.dataTableId).on("click", '.btn-edit-standard', function () {
                    var id = $(this).data("id");

                    $.ajax({
                        url: `/admin/archivos/get/${id}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit_generalfile input[name='Id']").val(data.id);
                            $("#edit_generalfile input[name='Name']").val(data.name);
                            $("#edit_generalfile input[name='PublicationDate']").val(data.publicationDate);
                            $("#edit_generalfile select[name='Status']").val(data.status).trigger("change");
                            $("#FilePath").attr("href", data.filePath);
                        }
                    });
                    $("#edit_generalfile").modal('show');
                });
            },
            init: function () {
                this.onDelete();
                this.onEdit();
            }
        },
        init: function () {
            this.loadTable();
            this.events.init();
            $("#search").doneTyping(function () {
                FileDatatable.reload();
            });
        }
    };

    var modal = {
        add: {
            object: $("#new_generalfile"),
            form: $("#form_new_generalfile"),
            events: {
                onHidden: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        modal.add.form.find("[name='Name']").val("");
                        modal.add.form.find("[name='File']").val("");
                        modal.add.form.find(".document-file-label").text("Seleccione un archivo");
                    });
                },
                validate: function () {
                    modal.add.form.validate({
                        rules: {
                            Description: {
                                required: true,
                            },
                            DocumentFile: {
                                required: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    modal.add.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/admin/archivos/agregar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modal.add.object.modal("hide");
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Archivo agregado satisfactoriamente.",
                                confirmButtonText: "Aceptar"
                            }).then(function (isConfirm) {
                                if (isConfirm.value) {
                                    FileDatatable.reload();
                                }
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
                            modal.add.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                init: function () {
                    this.validate();
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
        }
    };

    var datepickers = {
        init: function () {
            $(".date-picker").datepicker();
        },

    };

    var select = {
        init: function () {
            this.status.init();

        },
        status: {
            init: function () {
                $('.status').select2();
            }
        },


    };

    return {
        init: function () {
            modal.init();
            datepickers.init();
            FileDatatable.init();
            select.init();
        }
    };
}();

$(function () {
    index.init();
});