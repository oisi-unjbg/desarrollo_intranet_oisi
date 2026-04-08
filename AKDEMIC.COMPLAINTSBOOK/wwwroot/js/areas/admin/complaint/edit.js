var edit = function () {

    var Id = $("#Id").val();

    var form = {
        object: $("#form_edit_complaint").validate({
            submitHandler: function (formElement, e) {
                e.preventDefault();
                mApp.block("#new__portlet", {
                    message: "Guardando datos..."
                });

                var formData = new FormData($(formElement)[0]);

                $.ajax({
                    url: "/admin/reclamos/actualizar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Reclamo actualizado satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.reload();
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
                        mApp.unblock("#new__portlet");
                    });
            }
        })
    }

    var datatable = {
        files: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/reclamos/get-archivos/datatable`,
                    type: "GET",
                    data: function (data) {
                        data.id = Id;
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tpm = "";
                            tpm += `<a target="_blank" href="/descargar/${data.fileUrl}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a> `;
                            console.log(data.complaintStatus);
                            if (data.complaintStatus == 1) {
                                tpm += `<button type="button" data-id="${data.id}" class="btn btn-delete btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            }
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onDelete: function () {
                    $("#table_files").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            type: "warning",
                            title: "Eliminará el registro seleccionado.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                $.ajax({
                                    type: "POST",
                                    url: "/admin/reclamos/archivos/eliminar?id=" + id
                                })
                                    .done(function (data) {
                                        datatable.files.reload();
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
                                    })
                            }
                        });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.files.object.ajax.reload();
            },
            init: function () {
                datatable.files.object = $("#table_files").DataTable(datatable.files.options);
                datatable.files.events.init();
            }
        },
        init: function () {
            datatable.files.init();
        }
    }

    var modal = {
        file: {
            object: $("#modal_file"),
            form: {
                object: $("#form_add_file").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();

                        var formData = new FormData(formElement);
                        $("#modal_file").find(":input").attr("disabled", true);

                        $.ajax({
                            url: "/admin/reclamos/archivos/agregar",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                modal.file.object.modal("hide");
                                datatable.files.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Archivo agregado satisfactoriamente.",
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
                                $("#modal_file").find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            show: function () {
                $("#btn_add_file").on("click", function () {
                    modal.file.object.modal("show");
                    modal.file.object.find("[name='ComplaintId']").val(Id);
                })
            },
            onHidden: function () {
                modal.file.object.on('hidden.bs.modal', function (e) {
                    modal.file.form.object.resetForm();
                    $(".custom-file-label").text("Seleccionar Archivo");
                })
            },
            init: function () {
                modal.file.show();
                modal.file.onHidden();
            }
        },
        init: function () {
            modal.file.init();
        }
    }

    var select = {
        dependency: {
            init: function () {
                $.ajax({
                    url: "/get-dependencias/select",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#DependencyId").select2({
                            data: e,
                            placeholder: "Seleccionar dependencia"
                        });

                        $("#DependencyId").val($("#input_dependencyId").val()).trigger("change");
                    })
            }
        },
        status: {
            init: function () {
                $("#Status").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        init: function () {
            select.dependency.init();
            select.status.init();
        }
    }

    return {
        init: function () {
            select.init();
            modal.init();
            datatable.init();
        }
    }
}();

$(() => {
    edit.init();
});
