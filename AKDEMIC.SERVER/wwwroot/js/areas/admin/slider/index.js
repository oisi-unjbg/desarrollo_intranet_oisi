var index = function () {

    var datatable = {
        slider: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/slider/get`,
                    type: "GET"
                },
                columns: [
                    {
                        data: "description",
                        title: "Descripción",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/documentos/${row.imageUrl}" target="_blan" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a> `;
                            tpm += `<button type="button" data-id="${row.id}" class="btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only btn-delete"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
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
                                        url: "/admin/slider/eliminar",
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.slider.reload();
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
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.slider.object.ajax.reload();
            },
            init: function () {
                datatable.slider.object = $("#ajax_data").DataTable(datatable.slider.options);
                datatable.slider.events.init();
            }
        },
        init: function () {
            datatable.slider.init();
        }
    }

    var events = {
        onAdd: function () {
            $("#btn_add").on("click", function () {
                modal.slider.add.show();
            })
        },
        onChangeEnableSlider: function () {
            $("#EnableSlider").on("change", function () {
                var value = $(this).is(":checked");

                $("#EnableSlider").attr("disabled", true);

                $.ajax({
                    url: `/admin/slider/habilitar-slider`,
                    type: "POST",
                    data: {
                        value: value
                    }
                })
                    .done(function (e) {
                        toastr.success("Datos actualizados satisfactoriamente.", "Hecho!");
                        $("#EnableSlider").attr("disabled", false);
                    })
            })
        },
        init: function () {
            this.onAdd();
            this.onChangeEnableSlider();
        }
    }

    var modal = {
        slider: {
            object: $("#modal_slider"),
            form: {
                object: $("#form_slider").validate({
                    rules: {
                        Link: {
                            url: true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);

                        modal.slider.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.slider.reload();
                                modal.slider.object.modal("hide");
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
                                modal.slider.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    modal.slider.object.find(".modal-title").text("Agregar");
                    $("#form_slider").attr("action", "/admin/slider/agregar");
                    modal.slider.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.slider.object.on('hidden.bs.modal', function (e) {
                        modal.slider.form.object.resetForm();
                        modal.slider.object.find(".custom-file-label").text("Seleccione un archivo");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.slider.events.init();
            }
        },
        init: function () {
            modal.slider.init();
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