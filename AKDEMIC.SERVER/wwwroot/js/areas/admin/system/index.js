var index = function () {

    var datatable = {
        system: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/sistemas/get`,
                    type: "GET"
                },
                columns: [
                    {
                        data: "description",
                        title: "Descripción",
                        orderable: false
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
                    $("#ajax_data").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.system.edit.show(data);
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
                                            datatable.system.reload();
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
                datatable.system.object.ajax.reload();
            },
            init: function () {
                datatable.system.object = $("#ajax_data").DataTable(datatable.system.options);
                datatable.system.events.init();
            }
        },
        init: function () {
            datatable.system.init();
        }
    }

    var events = {
        onAdd: function () {
            $("#btn_add").on("click", function () {
                modal.system.add.show();
            })
        },
        onChangeFilterByRoles: function () {
            modal.system.object.find("[name='AllRolesSwitch']").on("change", function () {
                modal.system.object.find("[name='RolesId']").val(null).trigger("change");

                if ($(this).is(":checked")) {
                    modal.system.object.find("[name='RolesId']").attr("disabled", true);
                } else {
                    modal.system.object.find("[name='RolesId']").attr("disabled", false);
                }
            })
        },
        onChangeEnableCustomSystem: function () {
            $("#EnableCustomSystem").on("change", function () {
                var value = $(this).is(":checked");

                $("#EnableCustomSystem").attr("disabled", true);

                $.ajax({
                    url: `/admin/sistemas/actualizar-sistemas-personalizados`,
                    type: "POST",
                    data: {
                        value: value
                    }
                })
                    .done(function (e) {
                        toastr.success("Datos actualizados satisfactoriamente.", "Hecho!");
                        $("#EnableCustomSystem").attr("disabled", false);
                    })
            })
        },
        init: function () {
            this.onChangeEnableCustomSystem();
            this.onAdd();
            this.onChangeFilterByRoles();
        }
    }

    var modal = {
        system: {
            object: $("#modal_system"),
            form: {
                object: $("#form_system").validate({
                    rules: {
                        Link: {
                            url: true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);

                        modal.system.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.system.reload();
                                modal.system.object.modal("hide");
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
                                modal.system.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    modal.system.object.find(".modal-title").text("Agregar");
                    $("#form_system").attr("action", "/admin/sistemas/agregar");
                    modal.system.object.find("[name='File']").attr("required", true);
                    $("#image_url_edit").addClass("d-none");
                    modal.system.object.modal("show");
                }
            },
            edit: {
                show: function (data) {
                    if (data.roles.length) {
                        modal.system.object.find("[name='AllRolesSwitch']").prop("checked", false).trigger("change");

                        var options = [];

                        $.each(data.roles, function (i, v) {
                            if (!modal.system.object.find("[name='RolesId']").find("option[value='" + v.id + "']").length) {
                                var option = new Option(v.text, v.id);
                                modal.system.object.find("[name='RolesId']").append(option);
                            }
                            options[i] = v.id;
                        });

                        modal.system.object.find("[name='RolesId']").val(options).trigger("change");
                    }
                    else {
                        modal.system.object.find("[name='AllRolesSwitch']").prop("checked", true).trigger("change");
                    }

                    modal.system.object.find(".modal-title").text("Editar");
                    modal.system.object.find("[name='File']").attr("required", false);
                    $("#image_url_edit").removeClass("d-none");
                    modal.system.object.find("[name='Id']").val(data.id);
                    modal.system.object.find("[name='Description']").val(data.description);
                    modal.system.object.find("[name='Link']").val(data.link);
                    $("#image_url_edit").attr("href",`/documentos/${data.imageUrl}`);
                    $("#form_system").attr("action", "/admin/sistemas/editar");
                    modal.system.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.system.object.on('hidden.bs.modal', function (e) {
                        modal.system.form.object.resetForm();
                        modal.system.object.find(".custom-file-label").text("Seleccione un archivo");
                        modal.system.object.find("[name='RolesId']").attr("disabled", false);
                        modal.system.object.find("[name='RolesId']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.system.events.init();
            }
        },
        init: function () {
            modal.system.init();
        }
    }

    var select = {
        roles: {
            load: function () {
                modal.system.object.find("[name='RolesId']").select2({
                    ajax: {
                        delay: 1000,
                        url: `/get-roles`
                    },
                    allowClear: true,
                    dropdownParent: modal.system.object,
                    placeholder: "Seleccionar roles..."
                })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.roles.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            modal.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});