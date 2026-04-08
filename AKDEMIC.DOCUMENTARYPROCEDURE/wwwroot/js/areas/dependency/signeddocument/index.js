var initApp = function () {

    //var deleteConfirmation = function (id) {
    //    swal({
    //        title: "¿Está seguro?",
    //        text: "El periodo académico será eliminado permanentemente",
    //        type: "warning",
    //        showCancelButton: true,
    //        confirmButtonText: "Si, eliminarlo",
    //        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
    //        cancelButtonText: "Cancelar",
    //    }).then(function (result) {
    //        if (result.value) {
    //            $.ajax({
    //                url: "/admin/periodos/eliminar",
    //                type: "POST",
    //                data: {
    //                    id: id
    //                },
    //                success: function () {
    //                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
    //                    datatable.reload();
    //                },
    //                error: function () {
    //                    toastr.error("El periodo tiene información relacionada", _app.constants.toastr.title.error);
    //                }
    //            });
    //        }
    //    });
    //};

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/dependencia/documentos-digitales/get".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.search = $("#search").val();
                }
            },
            pageLength: 50,
            order: [["3", "desc"]],
            columns: [
                {
                    data: "fileName",
                    title: "Documento"
                },
                {
                    data: "user",
                    title: "Usuario"
                },
                {
                    data: "fullName",
                    title: "Nombre completo"
                },
                {
                    data: "date",
                    title: "F. creación"
                },
                {
                    data: "isSigned",
                    title: "Estado",
                    width: "150px",
                    className: "text-center",
                    render: function (data) {
                        if (data) {
                            return '<span class="m-badge m-badge--success m-badge--wide">Firmado</span>';
                        }

                        return '<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>';
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    width: "120px",
                    render: function (data) {
                        var signUrl = `/dependencia/documentos-digitales/firmar/${data.id}`.proto().parseURL();
                        var editUrl = `/dependencia/documentos-digitales/editar/${data.id}`.proto().parseURL();
                        var fileUrl = `/dependencia/documentos-digitales/descargar/${data.id}`.proto().parseURL();

                        if (data.isSigned == true) {
                            return `<a href="${fileUrl}" class="btn btn-success btn-sm m-btn m-btn--icon" download><span><i class="la la-file-pdf-o"></i><span> Descargar </span></span></a>`;
                        }

                        if (data.isImported == true) {
                            return `<a href="${signUrl}" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-check"></i><span> Firmar </span></span></a>`;
                        }

                        return `<a href="${editUrl}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>`;
                    }
                }
            ]
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);

            $('#data-table').on('click', '.btn-delete', function (e) {
                var id = $(this).data("id");
                deleteConfirmation(id);
            });
        },
        reload: function () {
            this.object.ajax.reload();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        }

    };

    var form = {
        upload: {
            object: null,
            init: function () {
                this.object = $("#upload-form").validate({
                    submitHandler: function (e) {
                        mApp.block("#upload-file-modal .modal-content");
                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function () {
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.reload();
                                $(".modal").modal("toggle");
                            })
                            .fail(function () {
                                toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                            })
                            .always(function () {
                                mApp.unblock("#upload-file-modal .modal-content");
                            });
                    }
                });
            },
            clear: function () {
                this.object.resetForm();
            }
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
            form.upload.init();
        }
    };
}();

$(function () {
    initApp.init();
});

