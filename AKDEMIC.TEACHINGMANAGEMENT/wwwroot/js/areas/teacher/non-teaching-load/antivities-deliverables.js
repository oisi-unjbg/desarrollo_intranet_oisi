var index = function () {
    var NonTeachingLoadId = $("#Id").val();

    var datatable = {
        activity: {
            object: null,
            options: {
                ajax: {
                    url: `/profesor/carga-no-lectiva/${NonTeachingLoadId}/actividades-entregables/actividades/datatable`
                },
                columns: [
                    {
                        data: "name",
                        title: "Descripción",
                        orderable: false
                    },
                    {
                        data: null,
                        width: "120",
                        className: "text-center",
                        title: "¿Completado?",
                        orderable: false,
                        render: function (row) {
                            var tpm = `<label class="m-checkbox m-checkbox--bold m-checkbox--state-primary"><input class="input-completed" data-id='${row.id}' type="checkbox" ${row.completed?"checked":""} > &nbsp;<span></span></label>`;
                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button title="Editar" type="button" data-object='${row.proto().encode()}' class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<button title="Eliminar" data-id='${row.id}' type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#activities_datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.activity.events.onEdit(data);
                    })
                },
                onDelete: function () {
                    $("#activities_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La carga no lectiva será eliminado permanentemente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarla",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/profesor/carga-no-lectiva/actividades-entregables/actividades/eliminar`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.activity.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La actividad ha sido eliminada con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                onCompleted: function () {
                    $("#activities_datatable").on("change", ".input-completed", function () {
                        var id = $(this).data("id");

                        mApp.block("#activities_datatable", {
                            message: "Actualizando registros..."
                        });

                        $.ajax({
                            url: `/profesor/carga-no-lectiva/actividades-entregables/actividades/completar`,
                            type: "POST",
                            data: {
                                id: id
                            },
                        })
                            .done(function (e) {
                                mApp.unblock("#activities_datatable");
                                datatable.activity.reload();
                            })
                    })
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                    this.onCompleted();
                }
            },
            reload: function () {
                datatable.activity.object.ajax.reload();
            },
            init: function () {
                datatable.activity.object = $("#activities_datatable").DataTable(datatable.activity.options);
                datatable.activity.events.init();
            }
        },
        deliverable: {
            object: null,
            options: {
                ajax: {
                    url: `/profesor/carga-no-lectiva/${NonTeachingLoadId}/actividades-entregables/entregables/datatable`
                },
                columns: [
                    {
                        data: "name",
                        orderable : false,
                        title : "Nombre"
                    },
                    {
                        data: "status",
                        orderable: false,
                        title: "Estado",
                        render: function (row) {
                            var tpm = "";
                            if (row == "2") {
                                tpm = `<span class="m-badge m-badge--primary m-primary--wide">Aprobado</span>`;
                            } else if (row == "3") {
                                tpm = `<span class="m-badge m-badge--danger m-badge--wide">Rechazado</span>`;
                            } else {
                                tpm = `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                            }

                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a title="Descargar" target="_blank" href="/documentos/${row.fileUrl}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a> `;
                            tpm += `<button title="Eliminar" data-id='${row.id}' type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onDelete: function () {
                    $("#deliverable_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La carga no lectiva será eliminado permanentemente",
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
                                        url: `/profesor/carga-no-lectiva/actividades-entregables/entregables/eliminar`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.deliverable.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "El entregable ha sido eliminado con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.deliverable.object.ajax.reload();
            },
            init: function () {
                datatable.deliverable.object = $("#deliverable_datatable").DataTable(datatable.deliverable.options);
                datatable.deliverable.events.init();
            }
        },
        init: function () {
            datatable.activity.init();
            datatable.deliverable.init();
        }
    }

    var modal = {
        activity: {
            object: $("#modal_activity"),
            form: {
                object: $("#form_activity").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.activity.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        var formData = new FormData(formElement);
                        formData.append("NonTeachingLoadId", NonTeachingLoadId);

                        $.ajax({
                            url: $("#form_activity").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function () {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Tarea realizada satisfactoriamente.",
                                    confirmButtonText: "Aceptar"
                                });

                                modal.activity.object.modal("hide");
                                datatable.activity.reload();
                                modal.activity.form.object.resetForm();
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
                onAdd: function () {
                    $("#btn_add_activity").on("click", function () {
                        modal.activity.object.modal("show");
                        $("#form_activity").attr("action", "/profesor/carga-no-lectiva/actividades-entregables/actividades/agregar");
                        modal.activity.object.find(".modal-title").text("Agregar Actividad");
                    })
                },
                onEdit: function (data) {
                    modal.activity.object.modal("show");
                    $("#form_activity").attr("action", "/profesor/carga-no-lectiva/actividades-entregables/actividades/editar");
                    modal.activity.object.find(".modal-title").text("Editar Actividad");

                    modal.activity.object.find("[name='Name']").val(data.name);
                    modal.activity.object.find("[name='Id']").val(data.id);
                },
                onHidden: function () {
                    modal.activity.object.on('hidden.bs.modal', function (e) {
                        modal.activity.form.object.resetForm();
                    })
                },
                init: function () {
                    this.onAdd();
                    this.onHidden();
                }
            },
            init: function () {
                modal.activity.events.init();
            }
        },
        deliverable: {
            object: $("#modal_deliverable"),
            form: {
                object: $("#form_deliverable").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.deliverable.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        var formData = new FormData(formElement);
                        formData.append("NonTeachingLoadId", NonTeachingLoadId);

                        $.ajax({
                            url: $("#form_deliverable").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function () {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Tarea realizada satisfactoriamente.",
                                    confirmButtonText: "Aceptar"
                                });

                                modal.deliverable.object.modal("hide");
                                datatable.deliverable.reload();
                                modal.deliverable.form.object.resetForm();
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
                onAdd: function () {
                    $("#btn_add_deliverable").on("click", function () {
                        modal.deliverable.object.modal("show");
                        $("#form_deliverable").attr("action", "/profesor/carga-no-lectiva/actividades-entregables/entregables/agregar");
                        modal.deliverable.object.find(".modal-title").text("Agregar Entregable");
                    })
                },
                onHidden: function () {
                    modal.deliverable.object.on('hidden.bs.modal', function (e) {
                        modal.deliverable.form.object.resetForm();
                    })
                },
                init: function () {
                    this.onAdd();
                    this.onHidden();
                }
            },
            init: function () {
                modal.deliverable.events.init();
            }
        },
        init: function () {
            modal.activity.init();
            modal.deliverable.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
        }
    }
}();

$(() => {
    index.init();
})