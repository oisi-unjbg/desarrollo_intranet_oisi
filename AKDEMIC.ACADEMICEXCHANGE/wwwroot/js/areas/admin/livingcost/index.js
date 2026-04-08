var index = function () {
    var LivigCostTable = {
        datatable: null,
        dataTableId: "#livingcost-datatable",
        options: getSimpleDataTableConfiguration({
            url: `/admin/costo-de-vida/get`.proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "description",
                    title: "Nombre"
                },
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        return AddEditButton(row.id) 
                            + "<button data-id='" + row.id+ "' title='Descargar' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-download'><i class='la la-download'></i></button>"
                            + AddDeleteButton(row.id);
                    }
                },
            ]
        }),
        reload: function () {
            LivigCostTable.datatable.ajax.reload();
        },
        loadTable: function () {
            LivigCostTable.datatable = $(LivigCostTable.dataTableId).DataTable(LivigCostTable.options);
        },
        events: {
            onDetails: function () {
                $(LivigCostTable.dataTableId).on("click", '.btn-edit-standard', function () {
                    var id = $(this).data("id");
                    modal.edit.getData(id);
                });
            },
            onDownload: function () {
                $(LivigCostTable.dataTableId).on("click", '.btn-download', function () {
                    var id = $(this).data("id");
                    var url = `/descargar/costo-vida/archivo/${id}`;
                    window.open(url,"_blank");

                    /*var $button = $(this);
                    $button.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.fileDownload(url, {
                        successCallback: function () {
                            toastr.success("El archivo ha sido descargado.", "Hecho");
                            $button.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        },
                        failCallback: function () {
                            toastr.error("Error al descargar el archivo..", "Error");
                            $button.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        }
                    });*/
                });
            },
            onDelete: function () {
                $(LivigCostTable.dataTableId).on("click", '.btn-delete-standard', function () {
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
                                    url: `/admin/costo-de-vida/eliminar/${id}`.proto().parseURL()
                                })
                                    .done(function (data) {
                                        LivigCostTable.reload();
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
            init: function () {
                this.onDelete();
                this.onDownload();
                this.onDetails();
            }
        },
        init: function () {
            this.loadTable();
            this.events.init();
            $("#search").doneTyping(function () {
                LivigCostTable.reload();
            });
        }
    };

    var modal = {
        add: {
            object: $("#new_livingcost"),
            form: $("#form_new_livingcost"),
            events: {
                onHidden: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        modal.add.form.find("[name='Description']").val("");
                        modal.add.form.find("[name='DocumentFile']").val("");
                        modal.add.form.find(".document-file-label").text("Seleccione un archivo");
                    });
                },
                validate: function () {
                    modal.add.form.validate({
                        rules: {
                            Description: {
                                required: true,
                                maxlength: 100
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
                        url: "/admin/costo-de-vida/nuevo",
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
                                text: "Documento agregado satisfactoriamente.",
                                confirmButtonText: "Aceptar"
                            }).then(function (isConfirm) {
                                if (isConfirm.value) {
                                    LivigCostTable.reload();
                                    //window.location.reload();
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
        edit: {
            object: $("#modal_edit_file"),
            form: $("#form_edit_file"),
            events: {
                validate: function () {
                    modal.edit.form.validate({
                        rules: {
                            Description: {
                                required: true,
                                maxlength: 100
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.edit.events.submit(formElement);
                        }
                    });
                },
                onHidden: function () {
                    modal.edit.object.on('hidden.bs.modal', function (e) {
                        modal.edit.form.find("[name='Description']").attr("disabled", true);
                        modal.edit.form.find("[name='Description']").val("");
                        modal.edit.form.find("button[type='submit']").attr("disabled", true);
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    modal.edit.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true); 
                    $.ajax({
                        url: "/admin/costo-de-vida/editar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function () {
                            modal.edit.object.modal("hide");
                            LivigCostTable.reload();
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Documento editado satisfactoriamente.",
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
                            modal.edit.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                init: function () {
                    this.validate();
                    this.onHidden();
                }
            },
            getData: function (id) {
                modal.edit.object.modal("show");
                $.ajax({
                    url: "/admin/costo-de-vida/detalles/get/" + id,
                    type: "GET"
                })
                    .done(function (e) {
                        modal.edit.form.find("[name='Id']").val(e.id);
                        modal.edit.form.find("[name='Description']").val(e.description);
                        modal.edit.form.find("[name='Description']").attr("disabled", false);
                        modal.edit.form.find("button[type='submit']").attr("disabled", false);
                    })
                    .fail(function (e) {
                        toastr.error("No se encontro el archivo", "Error!");
                    });
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
            this.edit.init();
        }
    };

    return {
        init: function () {
            modal.init();
            LivigCostTable.init();
            //form.init();
        }
    };
}();

$(function () {
    index.init();
});