var InitApp = function () {
    var datatable = {
        regulations: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/administrador/reglamento-academico/lista`.proto().parseURL(),
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Título",
                        data: "title",
                        orderable: false
                    },
                    {
                        title: "Documento",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (data.isLink) {
                                template +=
                                    "<a href=" + data.url + " class='btn btn-primary m-btn btn-sm m-btn--icon' target='_blank'><i class='la la-file'></i> Documento </a>";

                            } else {
                                template +=
                                    "<a href=/documentos/" + data.url + " target='_blank' class='btn btn-primary m-btn btn-sm m-btn--icon'><i class='la la-file'></i> Documento </a>";
                            }
                    
                            return template;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                            //Edit
                            template += "<button ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                            //Delete
                            template += "<button ";
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.regulations.object = $("#data-table").DataTable(datatable.regulations.options);
                datatable.regulations.events();
            },
            reload: function () {
                datatable.regulations.object.ajax.reload();
            },
            events: function () {
                $('#data-table').on('click', '.btn-edit', function (e) {
                    var id = $(this).data('id');
                    form.edit.show(id);
                });
                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete(id);
                });
                $('.btn-addRegulation').on('click', function (e) {
                    form.create.show();
                });
            }
        },
        directives: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/administrador/reglamento-academico/directivas/get`.proto().parseURL(),
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Titutlo",
                        data: "title",
                        orderable: false
                    },
                    {
                        title: "Documento",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.isLink) {
                                template = `<a href="${data.path}" class='btn btn-info m-btn btn-sm m-btn--icon' target='_blank'><i class='la la-external-link'></i> Enlace </a>`;
                            }
                            else {
                                template = `<a href="/administrador/reglamento-academico/directivas/descargar/${data.id}" class='btn btn-primary m-btn btn-sm m-btn--icon' target='_blank'><i class='la la-file-pdf-o'></i> Documento </a>`;
                            }

                            return template;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";

                            template = `<button class='btn btn-info m-btn btn-sm m-btn--icon btn-edit' data-object="${data.proto().encode()}" data-id='${data.id}'><span><i class='la la-edit'></i><span>Editar</span></span></button>`
                                + ` <button class='btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only'  data-id='${data.id}'><i class='la la-trash'></i></button>`;

                            return template;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#directive-table").DataTable(this.options);
                this.events();
            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: function () {
                $('#directive-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.directive.edit.show(object);
                });
                $('#directive-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.directive.delete(id);
                });
            }
        },
        init: function () {
            datatable.regulations.init();
            this.directives.init();
        }

    };

    var form = {
        create: {
            object: $("#add-form").validate({
                rules: {
                    Url: {
                        url : true
                    }
                },
                submitHandler: function (formElements, e) {
                    e.preventDefault();
                    $("#btn-create").addLoader();
                    mApp.block("#add_regulation_modal");
                    var formData = new FormData(document.getElementById('add-form'));
                    $.ajax({
                        url: ("/administrador/reglamento-academico/agregar").proto().parseURL(),
                        type: 'POST',
                        cache: false,
                        contentType: false,
                        processData: false,
                        data: formData
                    }).done(function () {
                        $("#add_regulation_modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        datatable.regulations.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#add_regulation_modal");
                        $("#btn-create").removeLoader();
                    });

                }
            }),
            show: function () {
                $("#add_regulation_modal").modal("toggle");
                $("#add_regulation_modal").one("hidden.bs.modal",
                    function (e) {
                        $("#add_regulation_modal").find("input[name='IsLink'][value='false']").prop("checked", true).trigger("change")
                        form.create.clear();
                    });
            },
            clear: function () {
                $("#forFile").html("Seleccione un archivo"),
                    form.create.object.resetForm();
            }
        },
        edit: {
            object: $("#edit-form").validate({
                rules: {
                    Url: {
                        url : true
                    }
                },
                submitHandler: function (formElements, e) {
                    e.preventDefault();
                    $("#btn-edit").addLoader();
                    mApp.block("#edit_regulation_modal");
                    var formData = new FormData(document.getElementById('edit-form'));
                    $.ajax({
                        url: ("/administrador/reglamento-academico/editar").proto().parseURL(),
                        type: 'POST',
                        cache: false,
                        contentType: false,
                        processData: false,
                        data: formData
                    }).done(function () {
                        $("#edit_regulation_modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        datatable.regulations.reload();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#edit_form_msg_txt").html(error.responseText);
                        else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit_regulation_modal");
                        $("#btn-edit").removeLoader();
                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/administrador/reglamento-academico/${id}/get`.proto().parseURL(),
                    type: 'GET'
                }).done(function (data) {
                    $("#edit-form input[name='Id']").val(data.id);
                    $("#edit-form input[name='Title']").val(data.title);
                    if (data.isLink) {
                        $("#edit_regulation_modal").find("input[name='IsLink'][value='true']").prop("checked", true).trigger("change");
                        $("#edit-form input[name='Url']").val(data.url);
                    } else {
                        $("#edit_regulation_modal").find("input[name='IsLink'][value='false']").prop("checked", true).trigger("change")
                    }
                });
            },
            show: function (id) {
                $("#edit_regulation_modal").modal("toggle");
                $("#edit_regulation_modal").one("shown.bs.modal",
                    function (e) {
                        form.edit.load(id);
                    });
                $("#edit_regulation_modal").one("hidden.bs.modal",
                    function (e) {
                        form.edit.clear();
                    });
            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El reglamento académico será eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/administrador/reglamento-academico/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El reglamento académico ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.regulations.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El reglamento académico presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        directive: {
            create: {
                object: $("#add-directive-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#add-directive-modal .modal-content");

                        var formData = new FormData(document.getElementById('add-directive-form'));
                        $.ajax({
                            url: $(e).attr("action"),
                            type: 'POST',
                            cache: false,
                            contentType: false,
                            processData: false,
                            data: formData
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);

                            $(".m-alert").addClass("m--hide");
                            $("#add-directive-modal").modal("hide");

                            datatable.directives.reload();
                            form.directive.create.clear();
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#create-directive-alert-txt").html(error.responseText);
                            else $("#create-directive-alert-txt").html(_app.constants.ajax.message.error);

                            $("#create-directive-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#add-directive-modal .modal-content");
                        });

                    }
                }),
                show: function () {
                    $("#add-directive-modal").modal("toggle");
                    $("#add-directive-modal").one("hidden.bs.modal",
                        function (e) {
                            form.create.clear();
                        });
                },
                clear: function () {
                    $("#c-directive-file-text").html("Seleccione un archivo");
                    form.directive.create.object.resetForm();
                }
            },
            edit: {
                object: $("#edit-directive-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#edit-directive-modal .modal-content");

                        var formData = new FormData(document.getElementById('edit-directive-form'));
                        $.ajax({
                            url: $(e).attr("action"),
                            type: 'POST',
                            cache: false,
                            contentType: false,
                            processData: false,
                            data: formData
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);

                            $(".m-alert").addClass("m--hide");
                            $("#edit-directive-modal").modal("hide");

                            datatable.directives.reload();
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#edit-directive-alert-txt").html(error.responseText);
                            else $("#edit-directive-alert-txt").html(_app.constants.ajax.message.error);

                            $("#edit-directive-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#edit-directive-modal .modal-content");
                        });
                    }
                }),
                show: function (object) {
                    $("#e-directive-id").val(object.id);
                    $("#e-directive-title").val(object.title);

                    if (object.isLink) {
                        $("#e-link-container").removeClass("m--hide");
                        $("#e-file-container").addClass("m--hide");
                        $("#e-current-directive-link-container").addClass("m--hide");

                        $("#e-directive-is-link").prop("checked", true)

                        $("#e-directive-link").val(object.path);
                    }
                    else {
                        $("#e-link-container").addClass("m--hide");
                        $("#e-file-container").removeClass("m--hide");
                        $("#e-current-directive-link-container").removeClass("m--hide");

                        $("#e-directive-is-file").prop("checked", true)

                        $("#e-directive-current-link").attr("href", `/administrador/reglamento-academico/directivas/descargar/${object.id}`);
                    }

                    $("#edit-directive-modal").modal("show");
                },
                clear: function () {
                    $("#e-directive-file-text").html("Seleccione un archivo");
                    form.directive.edit.object.resetForm();
                }
            },
            delete: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "La directiva seleccionada será eliminada.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: ("/administrador/reglamento-academico/directivas/eliminar").proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La directiva ha sido eliminada con éxito",
                                        confirmButtonText: "Entendido"
                                    })
                                        .then(datatable.directives.reload());
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un problema al eliminar la directiva"
                                    });
                                }
                            });
                        });
                    },
                    allowOutsideClick: () => !swal.isLoading()
                });
            },
            title: {
                object: $("#edit-directive-title-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#edit-directive-title-modal .modal-content");
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#edit-directive-title-modal").modal("hide");
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#edit-directive-title-modal .modal-content");
                        });
                    }
                }),
                load: function () {
                    $.ajax({
                        url: "/administrador/reglamento-academico/directivas/get-titulo",
                        type: "GET"
                    })
                        .done(function (e) {
                            $("#directive-portal-title").val(e);
                        })
                }
            }
        }
    };

    var events = {
        onEditTitle: function () {
            $("#edit_title_btn").click(function () {
                modal.editTitle.show();
            });
        },
        init: function () {
            this.onEditTitle();

            $('.btn-addRegulation').on('click', function (e) {
                form.create.show();
            });

            $('#c-directive-is-file').click(function () {
                if (this.checked) {
                    $("#c-link-container").addClass("m--hide");
                    $("#c-file-container").removeClass("m--hide");
                }
            });

            $('#c-directive-is-link').click(function () {
                if (this.checked) {
                    $("#c-link-container").removeClass("m--hide");
                    $("#c-file-container").addClass("m--hide");
                }
            });


            $("#add_regulation_modal").find("[name='IsLink']").on("change", function () {
                var selected = $('#add_regulation_modal input[name="IsLink"]:checked').val();

                if (selected === "false") {
                    $("#div_url").addClass("d-none");
                    $("#div_file").removeClass("d-none");
                } else {
                    $("#div_url").removeClass("d-none");
                    $("#div_file").addClass("d-none");
                }
            });

            $("#edit_regulation_modal").find("[name='IsLink']").on("change", function () {
                var selected = $('#edit_regulation_modal input[name="IsLink"]:checked').val();

                if (selected === "false") {
                    $("#div_url_edit").addClass("d-none");
                    $("#div_file_edit").removeClass("d-none");
                } else {
                    $("#div_url_edit").removeClass("d-none");
                    $("#div_file_edit").addClass("d-none");
                }
            })


            $('#e-directive-is-file').click(function () {
                if (this.checked) {
                    $("#e-link-container").addClass("m--hide");
                    $("#e-file-container").removeClass("m--hide");
                }
            });

            $('#e-directive-is-link').click(function () {
                if (this.checked) {
                    $("#e-link-container").removeClass("m--hide");
                    $("#e-file-container").addClass("m--hide");
                }
            });
        }
    }

    var modal = {
        editTitle: {
            object: $("#edit_title"),
            show: function () {
                modal.editTitle.object.modal("show");
                modal.editTitle.object.find(":input").attr("disabled", true);
                $.ajax({
                    url: "/administrador/reglamento-academico/get-titulo",
                    type: "GEt"
                })
                    .done(function (e) {
                        modal.editTitle.object.find("[name='Title']").val(e);
                        modal.editTitle.object.find(":input").attr("disabled", false);
                    })
            },
            form: {
                object: $("#edit-title-form").validate({
                    submitHandler: function (formElements, e) {
                        e.preventDefault();
                        modal.editTitle.object.find(":input").attr("disabled", true);

                        var title = modal.editTitle.object.find("[name='Title']").val();

                        $.ajax({
                            url: (`/administrador/reglamento-academico/editar-titulo?title=${title}`).proto().parseURL(),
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
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();

            form.directive.title.load();
        }
    }
}();

$(function () {
    InitApp.init();
});