var InitApp = function () {
    var competitionId = $("#CompetitionId").val();
    var datatable = {
        files: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/concursos/${competitionId}/detalle/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Archivo",
                        data: null,
                        render: function (data) {
                            var fileType = data.fileExtension.split('.').join("");
                            var template = "";
                            template += `<a href="/concursos/descargar/${data.id}">`;
                            template +=     `<img src="/images/demo/${fileType}.svg" class="custom--document-image">`;
                            template += `</a>`;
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
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: function () {
                $('#data-table').on('click', '.btn-edit', function (e) {
                    var id = $(this).data('id');
                    modal.edit.show(id);
                });
                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    modal.delete(id);
                });
            }
        },
        init: function () {
            this.files.init();
        }
    };
    var form = {
        init: function () {
            this.load();
        },
        load: function () {
            $.ajax({
                url: `/concursos/${competitionId}/detalle/get`.proto().parseURL(),
                type: "GET"
            }).done(function (data) {
                $("#Title").val(data.title);
                $("#Type").val(data.type);
                $("#PublishDate").val(data.publishDate);
                $("#State").val(data.state);
            }).fail(function (error) {

            }).always(function () {

            });
        }
    };
    var select2 = {
        init: function () {
            this.fileType.init();
        },
        fileType:{
            init: function(){
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/tipo-archivos-concursos/get").proto().parseURL()
                }).done(function (result) {
                    $("#Add_FileType").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#Edit_FileType").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                });
            }
        }
    };
    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    var formData = new FormData(document.getElementById('add-form'));
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        cache: false,
                        contentType: false,
                        processData: false,
                        data: formData
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.files.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                $("#Add_FileType").val(0).trigger("change");
                $("#Add_LabelCompetitionFile").text('Seleccione un archivo');
                modal.create.object.resetForm();
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (form, e) {
                    $("#btnEdit").addLoader();
                    e.preventDefault();
                    var formData = new FormData(document.getElementById('edit-form'));
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        cache: false,
                        contentType: false,
                        processData: false,
                        data: formData
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.files.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/concursos/archivo/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#Edit_CompetitionFileId").val(result.competitionFileId);
                    $("#Edit_FileType").val(result.type).trigger("change");
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                $("#btnEdit").removeLoader();
                modal.edit.load(id);
                $("#editModal").modal("toggle");
            },
            clear: function () {
                modal.edit.object.resetForm();
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El documento será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/concursos/archivo/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El documento ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.files.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El documento presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        init: function () {
            this.create.events();
        }

    };
    var events = {
        init: function () {
            $("#addFile").on('click', function () {
                modal.create.show();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            form.init();
            select2.init();
            events.init();
            modal.init();
        }
    }
}();

$(function () {
    InitApp.init();
})
