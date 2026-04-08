var index = function () {

    var datatable = {
        topbar: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/barra-superior/get`,
                    type : "GET"
                },
                columns: [
                    {
                        data: "description",
                        title: "Descripción",
                        orderable : false
                    },
                    {
                        data: "link",
                        title: "Enlace",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button type="button" data-object="${row.proto().encode()}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only btn-edit"><i class="la la-edit"></i></button> `;
                            tpm += `<button type="button" data-id="${row.id}" class="btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only btn-delete"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#ajax_data").on("click", ".btn-edit",function () {
                        var data = $(this).data("object").proto().decode();
                        modal.topbar.edit.show(data);
                    })
                },
                onDelete: function () {
                    $("#ajax_data").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminar.",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: "/admin/barra-superior/eliminar",
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.topbar.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "El registro ha sido eliminado con éxito.",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.topbar.object.ajax.reload();
            },
            init: function () {
                datatable.topbar.object = $("#ajax_data").DataTable(datatable.topbar.options);
                datatable.topbar.events.init();
            }
        },
        init: function () {
            datatable.topbar.init();
        }
    }

    var events = {
        onAdd: function () {
            $("#btn_add").on("click", function () {
                modal.topbar.add.show();
            })
        },
        init: function () {
            this.onAdd();
        }
    }

    var modal = {
        topbar: {
            object: $("#modal_topbar"),
            form: {
                object: $("#form_topbar").validate({
                    rules: {
                        Link: {
                            url : true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);

                        modal.topbar.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.topbar.reload();
                                modal.topbar.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Tarea completada exitosamente.",
                                    confirmButtonText: "Aceptar"
                                })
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
                                modal.topbar.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    modal.topbar.object.find(".modal-title").text("Agregar");
                    $("#form_topbar").attr("action", "/admin/barra-superior/agregar");
                    modal.topbar.object.modal("show");
                }
            },
            edit: {
                show: function (data) {
                    modal.topbar.object.find(".modal-title").text("Editar");

                    modal.topbar.object.find("[name='Id']").val(data.id);
                    modal.topbar.object.find("[name='Description']").val(data.description);
                    modal.topbar.object.find("[name='Link']").val(data.link);

                    $("#form_topbar").attr("action", "/admin/barra-superior/editar");
                    modal.topbar.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.topbar.object.on('hidden.bs.modal', function (e) {
                        modal.topbar.form.object.resetForm();
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.topbar.events.init();
            }
        },
        init: function () {
            modal.topbar.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            modal.init();
        }
    }
}();

$(() => {
    index.init();
});