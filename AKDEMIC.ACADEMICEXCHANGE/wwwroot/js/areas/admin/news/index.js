var index = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admin/gestion-noticias/get",
                data: function (data) {
                    data.search = $("#title").val();
                }
            },
            columns: [
                {
                    data: "parsedCreatedAt",
                    title : "Fec. Creación"
                },
                {
                    data: "title",
                    title: "Titulo",
                },
                {
                    data: null,
                    title : "Opciones",
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-secondary btn-sm m-btn--icon btn-edit'><i class='la la-edit'></i></button>";
                        tmp += "<button data-url='" + row.url + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-url'><i class='la la-reply'></i></button>";
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                        tmp += ``;
                        return tmp;
                    }
                }
            ]
        },
        events: {
            onEdit: function () {
                $("#datatable").on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    modal.edit.events.getData(id);
                    modal.edit.events.show();
                });
            },
            onGoUrl: function () {
                $("#datatable").on("click", ".btn-url", function () {
                    var url = $(this).data("url");
                    window.open(url, "_blank");
                });
            },
            onDelete: function () {
                $("#datatable").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará el registro selecionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    type: "GET",
                                    url: `/admin/gestion-noticias/eliminar?id=${id}`.proto().parseURL()
                                })
                                    .done(function (data) {
                                        datatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Archivo eliminado satisfactoriamente.",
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
                            });
                        }
                    });
                });
            },
            init: function () {
                datatable.events.onEdit();
                datatable.events.onGoUrl();
                datatable.events.onDelete();
            }
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#title").doneTyping(function () {
                datatable.reload();
            });
        },
        init: function () {
            events.onSearch();
        }
    }

    var modal = {
        add: {
            object: $("#add_news_modal"),
            form: $("#add_news_form"),
            events: {
                validate: function () {
                    modal.add.form.validate({
                        rules: {
                            Title: {
                                required: true,
                                maxlength: 30
                            },
                            Description: {
                                required: true,
                                maxlength: 500
                            },
                            Url: {
                                required: true,
                                maxlength: 300,
                                url: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.add.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: "/admin/gestion-noticias/agregar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modal.add.object.modal('hide');
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Noticia creada satisfactoriamente.",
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
                            datatable.reload();
                            modal.add.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                onHide: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        modal.add.form.find("[name='Title']").val("");
                        modal.add.form.find("[name='Description']").val("");
                        modal.add.form.find("[name='Url']").val("");
                    });
                },
                init: function () {
                    this.validate();
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        edit: {
            object: $("#edit_news_modal"),
            form: $("#edit_news_form"),
            events: {
                validate: function () {
                    modal.edit.form.validate({
                        rules: {
                            Title: {
                                required: true,
                                maxlength: 30
                            },
                            Description: {
                                required: true,
                                maxlength: 500
                            },
                            Url: {
                                required: true,
                                maxlength: 300,
                                url: true
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.edit.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.edit.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: "/admin/gestion-noticias/actualizar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modal.edit.object.modal('hide');
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Noticia actualizada satisfactoriamente.",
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
                            datatable.reload();
                            modal.edit.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);

                        });
                },
                show: function () {
                    modal.edit.events.blockUI();
                    modal.edit.object.modal('show');
                },
                getData: function (id) {
                    modal.edit.object.find("[name='Id']").val(id);
                    $.ajax({
                        type: "get",
                        url: "/admin/gestion-noticias/detalles?id=" + id
                    })
                        .done(function (data) {
                            console.log(data);
                            modal.edit.form.find("input[name='Id']").val(data.id);
                            modal.edit.form.find("input[name='Title']").val(data.title);
                            modal.edit.form.find("textarea[name='Description']").val(data.description);
                            modal.edit.form.find("input[name='Url']").val(data.url);
                            modal.edit.events.unBlockUI();
                        })
                },
                blockUI: function () {
                    modal.edit.object.find("button[type='submit']").attr("disabled", true);
                    modal.edit.object.find("input[name='Id']").attr("disabled", true);
                    modal.edit.object.find("input[name='Title']").attr("disabled", true);
                    modal.edit.object.find("textarea[name='Description']").attr("disabled", true);
                    modal.edit.object.find("input[name='Url']").attr("disabled", true);
                },
                unBlockUI: function () {
                    modal.edit.object.find("button[type='submit']").attr("disabled", false);
                    modal.edit.object.find("input[name='Id']").attr("disabled", false);
                    modal.edit.object.find("input[name='Title']").attr("disabled", false);
                    modal.edit.object.find("textarea[name='Description']").attr("disabled", false);
                    modal.edit.object.find("input[name='Url']").attr("disabled", false);
                },
                onHide: function () {
                    modal.edit.object.on('hidden.bs.modal', function (e) {
                        modal.edit.object.find("input[name='Id']").val("");
                        modal.edit.object.find("input[name='Title']").val("");
                        modal.edit.object.find("textarea[name='Description']").val("");
                        modal.edit.object.find("input[name='Url']").val("");
                        modal.edit.form.trigger("reset");
                    });
                },
                init: function () {
                    this.onHide();
                    this.validate();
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


    return {
        init: function () {
            datatable.init();
            modal.init();
            events.init();
        }
    };
}();

$(function () {
    index.init();
})