var index = function () {

    var datatable = {
        scale: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/evaluacion-docente-escala-valorativa/get-datatable`,
                    data: function (data) {
                        data.maxScore = $("#max_score_select").val();
                    }
                },
                columns: [
                    {
                        data: "maxScore",
                        title: "Máximo Puntaje"
                    },
                    {
                        data: "value",
                        title: "Valor"
                    },
                    {
                        data: "description",
                        title: "Descripción"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button data-object="${data.proto().encode()}" title="Editar" type="button" class="btn btn-sm btn-primary btn-edit"><span class="la la-edit"></span></button> `;
                            tpm += `<button data-id="${data.id}" title="Eliminar" type="button" class="btn btn-sm btn-danger btn-delete"><span class="la la-trash"></span></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    datatable.scale.object.on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.scale.edit.show(data);
                    })
                },
                onDelete: function () {
                    datatable.scale.object.on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "Eliminar registro",
                            text: "¿Seguro que desea eliminar el registro?",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarla",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        url: `/admin/evaluacion-docente-escala-valorativa/eliminar?id=${id}`,
                                        type: "POST"
                                    })
                                        .done(function () {
                                            datatable.scale.reload();
                                            swal({
                                                type: 'success',
                                                title: 'Hecho!',
                                                text: "Registro eliminado satisfactoriamente.",
                                            })
                                        })
                                        .fail(function (e) {
                                            swal({
                                                type: 'error',
                                                title: 'Error!',
                                                text: e.responseText,
                                            })
                                        })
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
                datatable.scale.object.ajax.reload();
            },
            init: function () {
                datatable.scale.object = $("#raiting-scale-datatable").DataTable(datatable.scale.options);
                datatable.scale.events.init();
            }

        },
        init: function () {
            datatable.scale.init();
        }
    }

    var modal = {
        scale: {
            object: $("#raiting_scale_modal"),
            form: {
                object: $("#raiting_scale_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.scale.object.find(":input").attr("disabled", true);

                        var response = modal.scale.object.data("rpta");

                        $.ajax({
                            url: $(modal.scale.form.object.currentForm).attr("action"),
                            method: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.scale.object.modal("hide");
                                datatable.scale.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: response,
                                    confirmButtonText: "Excelente"
                                });

                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.scale.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    modal.scale.object.modal("show");
                    modal.scale.object.find(".modal-title").text("Agregar Escala");
                    modal.scale.object.data("rpta", "Registro agregado satisfactoriamente");
                    $(modal.scale.form.object.currentForm).attr("action", `/admin/evaluacion-docente-escala-valorativa/agregar`);

                    modal.scale.object.find("[name='MaxScore']").attr("disabled", false);
                    modal.scale.object.find("[name='Value']").attr("disabled", false);
                }
            },
            edit: {
                show: function (data) {
                    modal.scale.object.modal("show");
                    modal.scale.object.find(".modal-title").text("Editar Escala");
                    modal.scale.object.data("rpta", "Registro editado satisfactoriamente.")
                    $(modal.scale.form.object.currentForm).attr("action", `/admin/evaluacion-docente-escala-valorativa/editar`);
                    modal.scale.object.find("[name='MaxScore']").val(data.maxScore).trigger("change");
                    modal.scale.object.find("[name='Value']").val(data.value).trigger("change");
                    modal.scale.object.find("[name='Description']").val(data.description);
                    modal.scale.object.find("[name='Id']").val(data.id);

                    modal.scale.object.find("[name='MaxScore']").attr("disabled", true);
                    modal.scale.object.find("[name='Value']").attr("disabled", true);
                }
            },
            events: {
                onHidden: function () {
                    modal.scale.object.on('hidden.bs.modal', function (e) {
                        $(modal.scale.form.object.currentForm)[0].reset();
                        modal.scale.form.object.resetForm();
                        modal.scale.object.find("[name='MaxScore']").val(null).trigger("change");
                        modal.scale.object.find("[name='Value']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.scale.events.init();
            }
        },
        init: function () {
            modal.scale.init();
        }
    }

    var select = {
        maxScore: {
            load: function () {
                modal.scale.object.find("[name='MaxScore']").select2({
                    minimumResultsForSearch: -1,
                    placeholder : "Seleccionar máximo puntaje"
                });

                $("#max_score_select").select2();

                $("#max_score_select").on("change", function () {
                    datatable.scale.reload();
                })
            },
            init: function () {
                this.load();
            }
        },
        value: {
            load: function () {
                modal.scale.object.find("[name='Value']").select2({
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccionar valor"
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.maxScore.init();
            select.value.init();
        }
    }

    var events = {
        onAddScale: function () {
            $("#btn_add_scale").on("click", function () {
                modal.scale.add.show();
            })
        },
        init: function () {
            this.onAddScale();
        }
    }

    return {
        init: function () {
            events.init();
            modal.init();
            datatable.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});


