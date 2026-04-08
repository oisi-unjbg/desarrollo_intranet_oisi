var index = function () {

    var datatable = {
        processes: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/indicadores/mejoras-tecnologicas-implementadas/procesos-datatable",
                    type: "GET"
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "description",
                        title: "Descripción"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button title="Editar" data-object="${data.proto().encode()}" type="button" class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<button title="Eliminar" data-id="${data.id}" type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#datatable_processes").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.processes.edit.show(data);
                    })
                },
                onDelete: function () {
                    $("#datatable_processes").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        url: "/admin/indicadores/mejoras-tecnologicas-implementadas/procesos/eliminar".proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (e) {
                                            datatable.processes.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado con éxito.",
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
                datatable.processes.object.ajax.reload();
            },
            init: function () {
                datatable.processes.object = $("#datatable_processes").DataTable(datatable.processes.options);
                datatable.processes.events.init();
            }
        },
        improvement: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/indicadores/mejoras-tecnologicas-implementadas/mejoras-datatable",
                    type: "GET"
                },
                columns: [
                    {
                        data: "year",
                        title: "Año"
                    },
                    {
                        data: "number",
                        title: "Número"
                    },
                    {
                        data: "indicatorProcesses",
                        title: "Proceso"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button title="Editar" data-object="${data.proto().encode()}" type="button" class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<button title="Eliminar" data-id="${data.id}" type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#datatable_improvements").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.improvement.edit.show(data);
                    })
                },
                onDelete: function () {
                    $("#datatable_improvements").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        url: "/admin/indicadores/mejoras-tecnologicas-implementadas/mejoras/eliminar".proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (e) {
                                            datatable.improvement.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado con éxito.",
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
                datatable.improvement.object.ajax.reload();
            },
            init: function () {
                datatable.improvement.object = $("#datatable_improvements").DataTable(datatable.improvement.options);
                datatable.improvement.events.init();
            }
        },
        init: function () {
            datatable.processes.init();
            datatable.improvement.init();
        }
    }

    var modal = {
        processes: {
            object: $("#processes_modal"),
            form: {
                object: $("#processes_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.processes.object.find(":input").attr("disabled", true);

                        var message = $("#processes_form").data("message");

                        $.ajax({
                            url: $("#processes_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.processes.object.modal("hide");
                                datatable.processes.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: message,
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
                                modal.processes.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    $("#processes_add_btn").on("click", function () {
                        modal.processes.object.find(".modal-title").text("Agregar Proceso");
                        $("#processes_form").attr("action", "/admin/indicadores/mejoras-tecnologicas-implementadas/procesos/agregar");
                        $("#processes_form").attr("data-message", "Registro agregado con éxito");
                        modal.processes.object.modal("show");
                    })
                },
                init: function () {
                    this.show();
                }
            },
            edit: {
                show: function (data) {
                    modal.processes.object.find(".modal-title").text("Editar Proceso");
                    $("#processes_form").attr("action", "/admin/indicadores/mejoras-tecnologicas-implementadas/procesos/editar");
                    $("#processes_form").attr("data-message", "Registro actualizado con éxito");
                    modal.processes.object.find("[name='Id']").val(data.id);
                    modal.processes.object.find("[name='Code']").val(data.code);
                    modal.processes.object.find("[name='Description']").val(data.description);
                    modal.processes.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.processes.object.on('hidden.bs.modal', function (e) {
                        modal.processes.form.object.resetForm();
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.processes.add.init();
                modal.processes.events.init();
            }
        },
        improvement: {
            object: $("#improvements_modal"),
            form: {
                object: $("#improvements_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.improvement.object.find(":input").attr("disabled", true);

                        var message = $("#improvements_form").data("message");

                        $.ajax({
                            url: $("#improvements_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.improvement.object.modal("hide");
                                datatable.improvement.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: message,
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
                                modal.improvement.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    $("#improvements_add_btn").on("click", function () {
                        modal.improvement.object.find(".modal-title").text("Agregar Mejora");
                        $("#improvements_form").attr("action", "/admin/indicadores/mejoras-tecnologicas-implementadas/mejoras/agregar");
                        $("#improvements_form").attr("data-message", "Registro agregado con éxito");
                        modal.improvement.object.modal("show");
                    })
                },
                init: function () {
                    this.show();
                }
            },
            edit: {
                show: function (data) {
                    modal.improvement.object.find(".modal-title").text("Editar Mejora");
                    $("#improvements_form").attr("action", "/admin/indicadores/mejoras-tecnologicas-implementadas/mejoras/editar");
                    $("#improvements_form").attr("data-message", "Registro actualizado con éxito");

                    modal.improvement.object.find("[name='Id']").val(data.id);
                    modal.improvement.object.find("[name='Year']").val(data.year);
                    modal.improvement.object.find("[name='Number']").val(data.number);
                    modal.improvement.object.find("[name='IndicatorProcessesId']").val(data.indicatorProcessesId).trigger("change");

                    if (modal.improvement.object.find("[name='IndicatorProcessesId']").find("option[value='" + data.indicatorProcessesId + "']").length) {
                        modal.improvement.object.find("[name='IndicatorProcessesId']").val(data.indicatorProcessesId).trigger('change');
                    } else {
                        var newOption = new Option(data.indicatorProcesses, data.indicatorProcessesId, true, true);
                        modal.improvement.object.find("[name='IndicatorProcessesId']").append(newOption).trigger('change');
                    } 

                    modal.improvement.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.improvement.object.on('hidden.bs.modal', function (e) {
                        modal.improvement.form.object.resetForm();
                        modal.improvement.object.find("[name='IndicatorProcessesId']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.improvement.add.init();
                modal.improvement.events.init();
            },
        },
        init: function () {
            modal.processes.init();
            modal.improvement.init();
        }
    }

    var select = {
        indicatorProcesses: {
            load: function () {
                modal.improvement.object.find("[name='IndicatorProcessesId']").select2({
                    ajax: {
                        url: "/admin/indicadores/mejoras-tecnologicas-implementadas/procesos/select",
                        delay: 300
                    },
                    placeholder: 'Seleccione Proceso',
                    allowClear: true
                })

            }
        },
        init: function () {
            select.indicatorProcesses.load();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});