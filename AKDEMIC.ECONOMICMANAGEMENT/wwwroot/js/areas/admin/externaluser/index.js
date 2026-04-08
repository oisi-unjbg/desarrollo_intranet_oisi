var InitApp = function () {

    var reportExcel = {
        init: function () {
            this.template.init();
        },
        template: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#btnTemplateExcel").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admin/usuarios-externos/excel-template`.proto().parseURL(), {
                        httpMethod: 'GET',
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        },
        import: function () {
            swal({
                title: "¿Está seguro?",
                text: "El excel leerá los datos según el formato template, aseguresé que los campos esten en la posición correcta y siga las indicaciones de la plantilla",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, estoy seguro",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: () => {
                    return new Promise(() => {
                        var files = $('#excelFile').prop("files");
                        var formData = new FormData();
                        formData.append("file", files[0]);
                        $("#btnUpload").addLoader();
                        $.ajax({
                            url: ("/admin/usuarios-externos/subir-excel").proto().parseURL(),
                            type: "POST",
                            data: formData,
                            cache: false,
                            contentType: false,
                            processData: false,
                            success: function (result) {
                                console.log(result);
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Se ha importado el excel con éxito",
                                    confirmButtonText: "Excelente"
                                });
                                $("#btnUpload").removeLoader();
                            },
                            error: function (e) {
                                var arrErrors = JSON.parse(e.responseText);
                                if (arrErrors.length > 0) {
                                    $("#excelUploadErrors").html("Errores en Excel:");
                                    arrErrors.forEach(function (obj) {
                                        $("#excelUploadErrors").append(`<li class="m-alert alert alert-danger">${obj.error}</li>`);
                                    });
                                }

                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "Se han encontrado errores en el excel, corrigalos y vuelva a subir el excel"
                                });
                                $("#btnUpload").removeLoader();
                            },
                            complete: function (data) {
                                $('#uploadForm')[0].reset();
                                $("#fileLabel").html("Buscar archivo...");
                                $("#btnUpload").removeLoader();
                            }
                        });
                    });
                }
            });
        }
    };

    var datatable = {
        users: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/usuarios-externos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.documentType = $("#type-select").val();
                        data.publicSector = $("#show-public-checkbox").is(":checked");
                    }
                },
                columns: [
                    {
                        title: "Nombre",
                        data: "fullname"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Empresa",
                        data: "bussiness"
                    },
                    {
                        title: "Teléfono",
                        data: "phone"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var tmp = "";

                            tmp += `<button type="button" data-object="${data.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                            tmp += `<button type="button" data-id="${data.id}" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete"><i class="la la-trash"></i></button>`;

                            return tmp;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object
                    .on("click", ".btn-edit", function () {
                        var object = $(this).data("object");
                        object = object.proto().decode();

                        form.edit.load(object);
                    })
                    .on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        form.delete.confirmation(id);
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.users.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-alert-text").html(error.responseText);
                        else $("#create-alert-text").html(_app.constants.ajax.message.error);

                        $("#create-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                $('#DocumentType').val(2).trigger('change');
                form.create.object.resetForm();
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.users.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-alert-text").html(error.responseText);
                        else $("#edit-alert-text").html(_app.constants.ajax.message.error);

                        $("#edit-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $('#eDocumentType').val(object.documentType).trigger('change');
                $('#eDocumentNumber').val(object.document);
                $('#eName').val(object.name);
                $('#ePaternalSurname').val(object.paternalSurname);
                $('#eMaternalSurname').val(object.maternalSurname);

                $('#eEmail').val(object.email);
                $('#ePhonenumber').val(object.phone);
                $('#eAddress').val(object.address);
                $('#eId').val(object.id);
                $('#eIsPublicSector').prop("checked", object.isPublicSector);

                $("#edit-modal").modal("toggle");

            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el usuario externo seleccionado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/usuarios-externos/eliminar".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.users.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.reload();
            });

            $('#DocumentType').change(function () {
                if (this.value == 10) {
                    $('#PaternalSurname').val(null);
                    $('#MaternalSurname').val(null);
                    $('#create-surnames-container').addClass('m--hide');

                    $('#Name-label').text('NOMBRE EMPRESA');
                    $('#DocumentNumber').attr("maxlength", 11);
                    $('#create-sector-container').removeClass('m--hide');
                } else /*if (this.value == 2)*/ {
                    $('#create-surnames-container').removeClass('m--hide');

                    $('#Name-label').text('NOMBRE');
                    $('#DocumentNumber').attr("maxlength", 20);
                    $('#create-sector-container').addClass('m--hide');
                    $("#IsPublicSector").prop("checked", false);
                }
            });

            $('#eDocumentType').change(function () {
                if (this.value == 10) {
                    $('#ePaternalSurname').val(null);
                    $('#eMaternalSurname').val(null);
                    $('#edit-surnames-container').addClass('m--hide');

                    $('#eName-label').text('NOMBRE EMPRESA');
                    $('#eDocumentNumber').attr("maxlength", 11);
                    $('#edit-sector-container').removeClass('m--hide');
                } else /*if (this.value == 2)*/ {
                    $('#edit-surnames-container').removeClass('m--hide');

                    $('#eName-label').text('NOMBRE');
                    $('#eDocumentNumber').attr("maxlength", 20); //carne extranjeria hasta 20 caracteres
                    $('#edit-sector-container').addClass('m--hide');
                    $("#eIsPublicSector").prop("checked", false);
                }
            });

            $("#btnUpload").on("click", function () {
                $("#excelUploadErrors").empty();
                reportExcel.import();
            });

            $('#type-select').change(function () {
                if (this.value == 10) {
                    $('#show-public-container').removeClass('m--hide');
                } else {
                    $('#show-public-container').addClass('m--hide');
                }

                datatable.users.reload();
            });

            $('#show-public-checkbox').change(function () {
                datatable.users.reload();
            });
        }
    };

    var select = {
        init: function () {
            $('#type-select').select2({
                minimumResultsForSearch: -1
            });
            $('#DocumentType').select2({
                minimumResultsForSearch: -1
            });
            $('#eDocumentType').select2({
                minimumResultsForSearch: -1
            });
        }
    };

    return {
        init: function () {
            datatable.users.init();
            events.init();
            reportExcel.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});