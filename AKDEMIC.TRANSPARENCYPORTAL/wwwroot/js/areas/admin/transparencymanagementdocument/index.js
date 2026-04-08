var index = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/documentos-gestion/get`,
                type: "GET",
                data: function (data) {
                    data.searchvalue = $("#search").val();
                }
            },
            columns: [
                {
                    data: "title",
                    title: "Título"
                },
                {
                    data: null,
                    title: "Enlace",
                    render: function (row) {
                        var tpm = "";
                        if (!row.isLink) {
                            tpm += `<a href="/documentos/${row.url}" target='_blank' class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                        } else {
                            tpm += `<a href="${row.url}" target="_blank" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-file"></i></a>`;
                        }
                        return tpm;
                    }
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
                    modal.document.edit.show(id);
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
                                    url: `/admin/documentos-gestion/eliminar?id=${id}`,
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
        document: {
            object: $("#document_modal"),
            form: {
                object: $("#document_form").validate({
                    rules: {
                        Url: {
                            url : true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        modal.document.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        var isLink = $('input[name="type_filter"]:checked').val() === "1" ? false : true;
                        formData.append("IsLink", isLink);
                        $.ajax({
                            type: "POST",
                            url: $(formElement).attr("action"),
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                datatable.reload();
                                modal.document.object.modal("hide");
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
                                modal.document.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            })
                    }
                }),
                reset: function () {
                    modal.document.form.object.resetForm();
                }
            },
            add: {
                show: function () {
                    modal.document.object.find(".modal-title").text("Agregar");
                    $("#document_form").attr("action", "/admin/documentos-gestion/agregar");
                    modal.document.object.modal("show");
                }
            },
            edit: {
                show: function (id) {
                    modal.document.object.find(".modal-title").text("Editar");
                    $("#document_form").attr("action", "/admin/documentos-gestion/editar");
                    modal.document.object.modal("show");
                    this.getData(id);
                },
                getData: function (id) {
                    modal.document.object.find(":input").attr("disabled", true);
                    $.ajax({
                        url: `/admin/documentos-gestion/get/${id}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            modal.document.object.find("[name='Id']").val(e.id);
                            modal.document.object.find("[name='Title']").val(e.title);
                            var value = e.isLink ? "2" : "1";
                            $(`input[name=type_filter][value='${value}']`).prop("checked", true).trigger("change");
                            if (e.isLink) {
                                modal.document.object.find("[name='Url']").val(e.url);
                            }
                            modal.document.object.find(":input").attr("disabled", false);
                        })
                }
            },
            events: {
                onHidden: function () {
                    modal.document.object.on('hidden.bs.modal', function (e) {
                        modal.document.form.reset();
                        $("#div_url").addClass("d-none");
                        $("#div_file").removeClass("d-none");
                        $("#last_file").attr("href", "");
                        modal.document.object.find(".custom-file-label").text("Seleccionar archivo")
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
            this.document.init();
        }
    }

    var events = {
        onAddDocument: function () {
            $("#btn_add_scholarship").on("click", function () {
                modal.document.add.show();
            })
        },
        onChangeFilterType: function () {
            $("[name='type_filter']").on("change", function () {
                var selected = $('input[name="type_filter"]:checked').val();

                if (selected === "1") {
                    $("#div_url").addClass("d-none");
                    $("#div_file").removeClass("d-none");
                } else {
                    $("#div_url").removeClass("d-none");
                    $("#div_file").addClass("d-none");
                }
            })
        },
        init: function () {
            this.onAddDocument();
            this.onChangeFilterType();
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