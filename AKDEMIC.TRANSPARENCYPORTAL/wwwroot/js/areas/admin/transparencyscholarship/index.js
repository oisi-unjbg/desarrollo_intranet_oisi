var index = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/becas-otorgadas/get`,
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
                        if (row.isFile) {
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
                    modal.scholarship.edit.show(id);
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
                                    url: `/admin/becas-otorgadas/eliminar?id=${id}`,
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
        scholarship: {
            object : $("#scholarship_modal"),
            form: {
                object: $("#scholarship_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        modal.scholarship.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        var isFile = $('input[name="type_filter"]:checked').val() === "1" ? true : false;
                        formData.append("IsFile", isFile);
                        $.ajax({
                            type: "POST",
                            url: $(formElement).attr("action"),
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                datatable.reload();
                                modal.scholarship.object.modal("hide");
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
                                modal.scholarship.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            })
                    }
                }),
                reset: function () {
                    modal.scholarship.form.object.resetForm();
                }
            },
            add: {
                show: function () {
                    modal.scholarship.object.find(".modal-title").text("Agregar");
                    $("#scholarship_form").attr("action", "/admin/becas-otorgadas/agregar");
                    modal.scholarship.object.modal("show");
                }
            },
            edit: {
                show: function (id) {
                    modal.scholarship.object.find(".modal-title").text("Editar");
                    $("#scholarship_form").attr("action", "/admin/becas-otorgadas/editar");
                    modal.scholarship.object.modal("show");
                    this.getData(id);
                },
                getData: function (id) {
                    modal.scholarship.object.find(":input").attr("disabled", true);
                    $.ajax({
                        url: `/admin/becas-otorgadas/get/${id}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            modal.scholarship.object.find("[name='Id']").val(e.id);
                            modal.scholarship.object.find("[name='Title']").val(e.title);
                            var value = e.isFile ? "1" : "2";
                            $(`input[name=type_filter][value='${value}']`).prop("checked", true).trigger("change");
                            if (!e.isFile) {
                                modal.scholarship.object.find("[name='Url']").val(e.url);
                            } 
                            modal.scholarship.object.find(":input").attr("disabled", false);
                        })
                }
            },
            events: {
                onHidden: function () {
                    modal.scholarship.object.on('hidden.bs.modal', function (e) {
                        modal.scholarship.form.reset();
                        $("#div_url").addClass("d-none");
                        $("#div_file").removeClass("d-none");
                        $("#last_file").attr("href", "");
                        modal.scholarship.object.find(".custom-file-label").text("Seleccionar archivo")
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
        editTitle: {
            object: $("#edit_title"),
            show: function () {
                modal.editTitle.object.modal("show");
                modal.editTitle.object.find(":input").attr("disabled", true);
                $.ajax({
                    url: "/admin/becas-otorgadas/get-detalles",
                    type: "GEt"
                })
                    .done(function (e) {
                        modal.editTitle.object.find("[name='Footer']").val(e);
                        modal.editTitle.object.find(":input").attr("disabled", false);
                    })
            },
            form: {
                object: $("#edit-title-form").validate({
                    submitHandler: function (formElements, e) {
                        e.preventDefault();
                        modal.editTitle.object.find(":input").attr("disabled", true);

                        var footer = modal.editTitle.object.find("[name='Footer']").val();

                        $.ajax({
                            url: (`/admin/becas-otorgadas/editar-detalles?footer=${footer}`).proto().parseURL(),
                            type: 'GET'
                        }).done(function () {
                            modal.editTitle.object.modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            modal.editTitle.object.find(":input").attr("disabled", false);
                        });

                    }
                }),
            }
        },
        init: function () {
            this.scholarship.init();
        }
    }

    var events = {
        onEditTitle: function () {
            $("#edit_title_btn").click(function () {
                modal.editTitle.show();
            });
        },
        onAddScholarship: function () {
            $("#add_scholarship").on("click", function () {
                modal.scholarship.add.show();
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
            this.onAddScholarship();
            this.onChangeFilterType();
            this.onEditTitle();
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