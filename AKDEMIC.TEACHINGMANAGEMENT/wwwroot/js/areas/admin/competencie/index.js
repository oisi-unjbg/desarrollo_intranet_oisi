var index = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/competencias/get`,
                data: function (data) {
                    data.searchValue = $("#search").val()
                }
            },
            columns: [
                {
                    data: "name",
                    title: "Nombre",
                },
                {
                    data: "type",
                    title: "Tipo",
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tmp = "";
                        tmp += `<button data-id='${row.id}' class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only btn-edit"><i class="la la-edit"></i></button>`;
                        tmp += `<button data-id='${row.id}' class="ml-1 btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only btn-delete"><i class="la la-trash"></i></button>`;
                        return tmp;
                    }
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        events: {
            onDelete: function () {
                $("#datatable_competencie").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");

                    swal({
                        type: "warning",
                        title: "Eliminará el registro seleccionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                    }).then(function (isConfirm) {
                        if (isConfirm.value) {
                            $.ajax({
                                type: "POST",
                                url: "/admin/competencias/eliminar?id=" + id
                            })
                                .done(function (data) {
                                    datatable.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Competencia eliminada satisfactoriamente.",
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
                                });
                        }
                    });
                });
            },
            onEdit: function () {
                $("#datatable_competencie").on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    modal.edit.events.getData(id);
                    modal.edit.events.show();
                });
            },
            init: function () {
                this.onEdit();
                this.onDelete();
            }
        },
        init: function () {
            datatable.events.init();
            datatable.object = $("#datatable_competencie").DataTable(datatable.options);
        }
    };

    var modal = {
        add: {
            object: $("#add_competencie_modal"),
            form: {
                object: $("#add_competencie_form").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData($(formElement)[0]);
                        modal.add.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: "/admin/competencias/nuevo",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                modal.add.object.modal('hide');
                                datatable.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Competencia creada satisfactoriamente.",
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
                                modal.add.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            events: {
                onHide: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        modal.add.form.object.resetForm();
                        modal.add.object.find("[name='Type']").val(1).trigger("change");
                    });
                },
                init: function () {
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        edit: {
            object: $("#edit_competencie_modal"),
            form: {
                object: $("#edit_competencie_form").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData($(formElement)[0]);
                        modal.edit.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: "/admin/competencias/editar",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                modal.edit.object.modal('hide');
                                datatable.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Competencia editada satisfactoriamente.",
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
                                modal.edit.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            events: {
                show: function () {
                    modal.edit.object.modal('show');
                },
                getData: function (id) {
                    modal.edit.object.find("button[type='submit']").attr("disabled", true);

                    modal.edit.object.find("[name='Id']").val(id);
                    $.ajax({
                        type: "get",
                        url: "/admin/competencias/get-detalle?id=" + id
                    })
                        .done(function (data) {
                            modal.edit.object.find("input[name='Id']").val(data.id);
                            modal.edit.object.find("input[name='Name']").val(data.name);
                            modal.edit.object.find("[name='Type']").val(data.type).trigger("change");
                            modal.edit.object.find("button[type='submit']").attr("disabled", false);
                        });
                },
                onHide: function () {
                    modal.edit.object.on('hidden.bs.modal', function (e) {
                        modal.edit.form.object.resetForm();
                    });
                },
                init: function () {
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
            this.edit.init();
        }
    };

    var select = {
        init: function () {
            $("[name='Type']").select2({
                minimumResultsForSearch: -1
            });
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    return {
        init: function () {
            datatable.init();
            modal.init();
            events.init();
            select.init();
        }
    };
}();

$(function () {
    index.init();
});