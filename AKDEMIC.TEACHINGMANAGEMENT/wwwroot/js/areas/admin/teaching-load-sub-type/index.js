var index = function () {

    var datatable = {
        teachingLoadSubType: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/subtipos-carga/get`,
                    type: "GET",
                    data: function (data) {
                        data.teachingTypeId = $("#select_teaching_load_type").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title : "Nombre"
                    },
                    {
                        data: "teachingLoadType",
                        title: "Tipo de Carga"
                    },
                    {
                        title: "Estado",
                        data: "enabled",
                        orderable: false,
                        render: function (row) {
                            if (row) {
                                return `<span class="m-badge m-badge--primary m-badge--wide">Habilitado</span>`;
                            } else {
                                return `<span class="m-badge m-badge--metal m-badge--wide">Bloqueado</span>`;
                            }
                        }

                    },
                    {
                        data: null,
                        title: "Opciones",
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
                    $("#ajax_datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.teachingLoadSubType.events.onEdit(data);
                    })
                },
                onDelete: function () {
                    $("#ajax_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "El tipo de subtipo de carga será eliminado permanentemente",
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
                                        url: `/admin/subtipos-carga/eliminar`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.teachingLoadSubType.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "El subtipo de carga ha sido eliminado con éxito",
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
                    this.onEdit();
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.teachingLoadSubType.object.ajax.reload();
            },
            init: function () {
                datatable.teachingLoadSubType.object = $("#ajax_datatable").DataTable(datatable.teachingLoadSubType.options);
                datatable.teachingLoadSubType.events.init();
            }
        },
        init: function () {
            datatable.teachingLoadSubType.init();
        }
    }

    var modal = {
        teachingLoadSubType: {
            object: $("#modal_subtype"),
            form: {
                object: $("#form_subtype").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.teachingLoadSubType.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        var formData = new FormData(formElement);
                        $.ajax({
                            url: $("#form_subtype").attr("action"),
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

                                modal.teachingLoadSubType.object.modal("hide");
                                datatable.teachingLoadSubType.reload();
                                modal.teachingLoadSubType.form.object.resetForm();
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
                    $("#btn_add_subtype").on("click", function () {
                        modal.teachingLoadSubType.object.modal("show");
                        $("#form_subtype").attr("action", "/admin/subtipos-carga/agregar");
                        modal.teachingLoadSubType.object.find(".modal-title").text("Agregar Subtipo de carga");
                    })
                },
                onEdit: function (data) {
                    modal.teachingLoadSubType.object.modal("show");
                    $("#form_subtype").attr("action", "/admin/subtipos-carga/editar");
                    modal.teachingLoadSubType.object.find(".modal-title").text("Editar Subtipo de carga");

                    modal.teachingLoadSubType.object.find(".div_enabled_subtype").removeClass("d-none");
                    modal.teachingLoadSubType.object.find("[name='Enabled']").prop("disabled", false);

                    modal.teachingLoadSubType.object.find("[name='Name']").val(data.name);
                    modal.teachingLoadSubType.object.find("[name='Id']").val(data.id);
                    modal.teachingLoadSubType.object.find("[name='TeachingLoadTypeId']").val(data.teachingLoadTypeId).trigger("change");
                    modal.teachingLoadSubType.object.find("[name='FixedTime']").prop("checked", data.fixedTime).trigger("change");
                    modal.teachingLoadSubType.object.find("[name='Enabled']").prop("checked", data.enabled).trigger("change");

                    modal.teachingLoadSubType.object.find("[name='MaxHours']").val(data.maxHours);
                    modal.teachingLoadSubType.object.find("[name='MinHours']").val(data.minHours);
                },
                onHidden: function () {
                    modal.teachingLoadSubType.object.on('hidden.bs.modal', function (e) {
                        modal.teachingLoadSubType.form.object.resetForm();
                        modal.teachingLoadSubType.object.find("[name='TeachingLoadTypeId']").val(null).trigger("change");
                        modal.teachingLoadSubType.object.find("[name='FixedTime']").prop("checked", false).trigger("change");
                        modal.teachingLoadSubType.object.find(".div_enabled_subtype").addClass("d-none");
                        modal.teachingLoadSubType.object.find("[name='Enabled']").prop("disabled", true);
                    })
                },
                init: function () {
                    this.onAdd();
                    this.onHidden();
                }
            },
            init: function () {
                modal.teachingLoadSubType.events.init();
            }
        },
        init: function () {
            modal.teachingLoadSubType.init();
        }
    }

    var select = {
        teachingLoadType: {
            init: function () {
                $.ajax({
                    url: `/tipos-de-carga`,
                    type : "GET"
                })
                    .done(function (e) {

                        $("#select_teaching_load_type").select2({
                            data: e.items,
                            placeholder: "Seleccionar tipo...",
                            allowClear: true
                        });

                        $("#select_teaching_load_type").val(null).trigger("change");

                        events.onTypeChange();

                        modal.teachingLoadSubType.object.find("[name='TeachingLoadTypeId']").select2({
                            data: e.items,
                            placeholder: "Seleccionar tipo...",
                            dropdownParent: modal.teachingLoadSubType.object
                        });

                        modal.teachingLoadSubType.object.find("[name='TeachingLoadTypeId']").val(null).trigger("change");
                    })
            }
        },
        init: function () {
            select.teachingLoadType.init();
        }
    }

    var events = {
        onTypeChange: function () {
            $("#select_teaching_load_type").on("change", function () {
                datatable.teachingLoadSubType.reload();
            })
        },
        onChangeEnableRange: function () {
            modal.teachingLoadSubType.object.find("[name='FixedTime']").on("change", function () {
                var value = $(this).is(":checked");
                if (value) {
                    modal.teachingLoadSubType.object.find("[name='MinHours']").attr("disabled", true);
                    modal.teachingLoadSubType.object.find("[name='MinHours']").val(null);
                } else {
                    modal.teachingLoadSubType.object.find("[name='MinHours']").attr("disabled", false);
                }
            })
        },
        init: function () {
            this.onChangeEnableRange();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});