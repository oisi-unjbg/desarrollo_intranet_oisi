var index = function () {

    var datatable = {
        pei: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/pei/get-datatable",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre",
                        orderable: false
                    },
                    {
                        data: "year",
                        title: "Año",
                        orderable: false
                    },
                    {
                        data: "description",
                        title: "Descripción",
                        orderable: false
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
                    $("#data-table").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.pei.edit.show(data);
                    })
                },
                onDelete: function () {
                    $("#data-table").on("click", ".btn-delete", function () {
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
                                        url: "/admin/pei/eliminar".proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (e) {
                                            datatable.pei.reload();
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
                datatable.pei.object.ajax.reload();
            },
            init: function () {
                datatable.pei.object = $("#data-table").DataTable(datatable.pei.options);
                datatable.pei.events.init();
            }
        },
        init: function () {
            datatable.pei.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.pei.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    var modal = {
        pei: {
            object: $("#pei_modal"),
            form: {
                object: $("#pei_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.pei.object.find(":input").attr("disabled", true);

                        var message = $("#pei_form").data("message");

                        $.ajax({
                            url: $("#pei_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.pei.object.modal("hide");
                                datatable.pei.reload();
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
                                modal.pei.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    $("#add_pei").on("click", function () {
                        modal.pei.object.find(".modal-title").text("Agregar PEI");
                        modal.pei.object.find(".file_pei_modal").addClass("d-none");
                        $("#pei_form").attr("action", "/admin/pei/agregar");
                        $("#pei_form").attr("data-message", "Registro agregado con éxito");
                        modal.pei.object.modal("show");
                    })
                },
                init: function () {
                    this.show();
                }
            },
            edit: {
                show: function (data) {
                    modal.pei.object.find(".modal-title").text("Editar PEI");
                    $("#pei_form").attr("action", "/admin/pei/editar");
                    $("#pei_form").attr("data-message", "Registro actualizado con éxito");
                    modal.pei.object.find("[name='Id']").val(data.id);
                    modal.pei.object.find("[name='Name']").val(data.name);
                    modal.pei.object.find("[name='Year']").val(data.year);
                    modal.pei.object.find("[name='Description']").val(data.description);

                    if (data.fileUrl != null) {
                        modal.pei.object.find(".file_pei_modal").removeClass("d-none");
                        modal.pei.object.find(".file_pei_modal").attr("href", `/imagenes/${data.fileUrl}`);
                    } else {
                        modal.pei.object.find(".file_pei_modal").addClass("d-none");
                    }

                    modal.pei.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.pei.object.on('hidden.bs.modal', function (e) {
                        modal.pei.form.object.resetForm();
                        modal.pei.object.find(".custom-file-label").text("Seleccione un archivo");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.pei.add.init();
                modal.pei.events.init();
            }
        },
        init: function () {
            modal.pei.init();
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