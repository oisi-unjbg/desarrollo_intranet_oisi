var manager = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/procesos-admision/encargados/${$("#ApplicationTermId").val()}/get-table`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.searchValue = $("#search").val();
                }
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: "user.fullName",
                    title: "Nombre",
                    sortable: false
                },
                {
                    data: "user.userName",
                    title: "Código",
                    sortable: false
                },
                {
                    data: "description",
                    title: "Responsabilidad",
                    sortable: false
                },
                {
                    data: null,
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        var template = "";
                        template += `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-edit" data-id="${row.id}"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                        template += `<button class="btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only" data-id="${row.id}"><i class="la la-trash"></i></button>`;
                        return template;
                    }
                }
            ],
            dom: 'Bfrtip',
            buttons: [
                {
                    text: 'PDF',
                    action: function (e, dt, node, config) {
                        var url= `/admin/procesos-admision/encargados/${$("#ApplicationTermId").val()}/get-pdf`.proto().parseURL();
                        window.open(url,"_blank");
                    }
                },
                {
                    text: 'Excel',
                    action: function (e, dt, node, config) {
                        var url = `/admin/procesos-admision/encargados/${$("#ApplicationTermId").val()}/get-excel`.proto().parseURL();
                        window.open(url, "_blank");
                    }
                }
            ]
        },
        reload: function () {
            this.object.ajax.reload();
        },
        events: {
            onEdit: function () {
                datatable.object.on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    modal.edit.events.show(id);
                });
            },
            onDelete: function () {
                datatable.object.on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará el registro seleccionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    url: `delete`,
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function () {
                                        datatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Encargado eliminado satisfactoriamente.",
                                            confirmButtonText: "Aceptar"
                                        });
                                    },
                                    error: function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            },
            init: function () {
                this.onEdit();
                this.onDelete();
            }
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);
            this.events.init();
        }
    };

    var select2 = {
        teachers: {
            load: function () {
                modal.create.object.find("[name='UserId']").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/personal/get`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione un personal",
                    dropdownParent: $('#create-modal')
                });

                modal.edit.object.find("[name='UserId']").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/personal/get`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione un personal",
                    dropdownParent: $('#edit-modal')
                });
            },
            events: {
                clean: function (modalObject) {
                    modalObject.find("[name='UserId']").val("").trigger("change");
                },
                set: function (modalObject, text, id) {
                    var newOption = new Option(text, id, true, true);
                    modalObject.find("[name='UserId']").append(newOption).trigger("change");
                }
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.teachers.init();
        }
    };

    var modal = {
        create: {
            object: $("#create-modal"),
            form: {
                object: $("#create-form"),
                validateObj: null,
                validate: function () {
                    modal.create.form.validateObj = modal.create.form.object.validate({
                        rules: {
                            Description: {
                                required: true
                            },
                            UserId: {
                                required: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            var formData = new FormData(formElement);
                            modal.create.form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            $.ajax({
                                url: `${$("#ApplicationTermId").val()}/create`,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (data) {
                                    modal.create.object.modal("hide");
                                    datatable.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Encargado agregado satisfactoriamente.",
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
                                    modal.create.form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            events: {
                onHide: function () {
                    modal.create.object.on('hide.bs.modal', function (e) {
                        modal.create.form.validateObj.resetForm();
                        select2.teachers.events.clean(modal.create.object);
                    });
                },
                init: function () {
                    this.onHide();
                }
            },
            init: function () {
                this.form.init();
                this.events.init();
            }
        },
        edit: {
            object: $("#edit-modal"),
            form: {
                validateObj: null,
                object: $("#edit-form"),
                validate: function () {
                    modal.edit.form.validateObj = modal.edit.form.object.validate({
                        rules: {
                            Description: {
                                required: true
                            },
                            UserId: {
                                required: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            var formData = new FormData(formElement);
                            modal.edit.form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            $.ajax({
                                url: `${$("#ApplicationTermId").val()}/edit`,
                                type: "POST",
                                data: formData,
                                contentType: false,
                                processData: false
                            })
                                .done(function (data) {
                                    modal.edit.object.modal("hide");
                                    datatable.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Encargado editado satisfactoriamente.",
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
                                    modal.edit.form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            events: {
                show: function (id) {
                    modal.edit.object.modal("show");
                    modal.edit.object.find(":input").attr("disabled", true);
                    $.ajax({
                        url: `/admin/procesos-admision/encargados/${$("#ApplicationTermId").val()}/get/${id}`
                    })
                        .done(function (e) {
                            modal.edit.form.object.find("[name='Id']").val(e.id);
                            modal.edit.form.object.find("[name='Description']").val(e.description);
                            select2.teachers.events.set(modal.edit.object, e.fullName, e.userId);
                            modal.edit.object.find(":input").attr("disabled", false);
                            modal.edit.form.object.find("[name='UserId']").attr("disabled", true);
                        })
                        .fail(function (e) {
                            toastr.error(e.responseText,"Error!")
                        });
                },
                onHide: function () {
                    modal.edit.object.on('hide.bs.modal', function (e) {
                        modal.edit.form.validateObj.resetForm();
                        select2.teachers.events.clean(modal.edit.object);
                    });
                },
                init: function () {
                    this.onHide();
                }
            },
            init: function () {
                this.form.validate();
                this.events.init();
            }
        },
        init: function () {
            this.create.init();
            this.edit.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        }
    };

    return {
        init: function () {
            select2.init();
            search.init();
            modal.init();
            datatable.init();
        }
    };
}();

jQuery(document).ready(function () {
    manager.init();
});