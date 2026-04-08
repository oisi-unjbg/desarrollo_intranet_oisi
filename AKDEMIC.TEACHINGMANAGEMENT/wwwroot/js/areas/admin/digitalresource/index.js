var index = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/recursos-digitales/get-datatable`,
                type: "GET",
                data: function (data) {
                    data.searchValue = $("#search").val();
                }
            },
            columns: [
                {
                    data: "title",
                    title: "Título"
                },
                {
                    data: "tipo",
                    title: "Tipo"
                },
                {
                    data: "createdAtFormatted",
                    title: "Fec. Subida"
                },
                {
                    data: "sorter",
                    title: "Clasificador"
                },
                {
                    data: "careers",
                    title : "Escuela Profesional"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tpm = "";
                        tpm += `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button>`;
                        tpm += `<button data-id="${row.id}" class="ml-1 btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i>Eliminar</span></button>`;
                        return tpm;
                    }
                }
            ]
        },
        events: {
            onEdit: function () {
                datatable.object.on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    modal.resource.edit.show(id);
                })
            },
            onDelete: function () {
                datatable.object.on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    swal({
                        title: '¿Está seguro?',
                        text: "Se eliminará el registro seleccionado",
                        type: 'warning',
                        showCancelButton: true,
                        confirmButtonText: 'Sí, eliminarla',
                        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                        cancelButtonText: 'Cancelar',
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: `/admin/recursos-digitales/eliminar?id=${id}`,
                                    type: "POST"
                                })
                                    .done(function (e) {
                                        datatable.reload();
                                        swal({
                                            type: 'success',
                                            title: 'Completado',
                                            text: 'El registro ha sido eliminado con éxito',
                                            confirmButtonText: 'Excelente'
                                        });
                                    })
                                    .fail(function () {
                                        swal({
                                            type: 'error',
                                            title: 'Error',
                                            confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                            confirmButtonText: 'Entendido',
                                            text: 'El registro tiene información relacionada'
                                        });
                                    })
                            })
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
            this.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
            datatable.events.init();
        }
    }

    var modal = {
        resource: {
            object: $("#document-modal"),
            form: {
                object: $("#document-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        modal.resource.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        $.ajax({
                            type: "POST",
                            url: $(formElement).attr("action"),
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                datatable.reload();
                                modal.resource.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Proceso Completado.",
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
                                modal.resource.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            })
                    }
                }),
                reset: function () {
                    modal.resource.form.object.resetForm();
                }
            },
            add: {
                show: function () {
                    modal.resource.object.find(".modal-title").text("Agregar Recurso");
                    $("#document-form").attr("action", "/admin/recursos-digitales/agregar");
                    modal.resource.object.modal("show");
                }
            },
            edit: {
                show: function (id) {
                    modal.resource.object.find(".modal-title").text("Editar Recurso");
                    $("#document-form").attr("action", "/admin/recursos-digitales/editar");
                    modal.resource.object.modal("show");
                    this.getData(id);
                },
                getData: function (id) {
                    modal.resource.object.find(":input").attr("disabled",true);
                    $.ajax({
                        url: `/admin/recursos-digitales/get/${id}`,
                        type : "GET"
                    })
                        .done(function (e) {
                            modal.resource.object.find("[name='Id']").val(e.id);
                            modal.resource.object.find("[name='Sorter']").val(e.sorter);
                            modal.resource.object.find("[name='Title']").val(e.title);
                            select2.career.setValue(e.careers);

                            $("#div_last_file").removeClass("d-none");
                            $("#last_file").attr("href",`/documentos/${e.fileUrl}`);
                            modal.resource.object.find(":input").attr("disabled", false);
                        })
                }
            },
            events: {
                onHidden: function () {
                    modal.resource.object.on('hidden.bs.modal', function (e) {
                        modal.resource.form.reset();
                        $("#div_last_file").addClass("d-none");
                        $("#last_file").attr("href", "");
                        modal.resource.object.find(".custom-file-label").text("Seleccionar archivo")
                        select2.career.clear();
                        $("#container_select").addClass("d-none");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.resource.init();
        }
    }

    var select2 = {
        career: {
            object: $(".carrerid-select2"),
            load: function () {
                select2.career.object.select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
            },
            setValue(object) {
                var options = [];

                if (object.length > 0) {
                    $("input[name=filter_career][value='2']").prop("checked", true).trigger("change");
                    $.each(object, function (i, v) {
                        if (!select2.career.object.find("option[value='" + v.id + "']").length) {
                            var option = new Option(v.text, v.id, true, true);
                            select2.career.object.append(option);
                        }

                        options[i] = v.id;

                    });
                    select2.career.object.val(options).trigger("change");
                } else {
                    $("input[name=filter_career][value='1']").prop("checked", true).trigger("change");
                    select2.career.object.val(null).trigger("change");
                }

             
            },
            clear: function () {
                select2.career.object.val(null).trigger("change");
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.career.init();
        }
    }

    var events = {
        onAddResource: function () {
            $("#add_resource").on("click", function () {
                modal.resource.add.show();
            });
        },
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            })
        },
        onChangeFilterCareer: function () {
            $("[name='filter_career']").on("change", function () {
                var selected = $('input[name="filter_career"]:checked').val();

                if (selected === "1") {
                    $("#container_select").addClass("d-none");
                    select2.career.clear();
                } else {
                    $("#container_select").removeClass("d-none");
                }
            })
        },
        init: function () {
            this.onAddResource();
            this.onSearch();
            this.onChangeFilterCareer();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            modal.init();
            select2.init();
        }
    }
}();

$(() => {
    index.init();
});