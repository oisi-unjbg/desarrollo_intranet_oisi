var InitApp = function () {
    var datatable = {
        institution: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/instituciones/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Tipo",
                        data: "institutionTypeText"
                    },
                    {
                        title: "Esta entre las top 1000",
                        data: null,
                        orderable: false,
                        render: function (data)
                        {
                            var template = "";

                            if (data.isTop1000) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">SI</span>`
                            } else {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">NO</span>`
                            }
                            return template;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Edit
                            template += `<button type="button" `;
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                            //Delete
                            template += `<button type="button" `;
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.show(id);
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    modal.delete(id);
                });
            }
        },
        init: function () {
            this.institution.init();
        }
    };
    var uploadExcel = {
        institutions: {
            object: $("#excel-form").validate({
                submitHandler: function (formElement, e) {
                    $("#btnUploadExcel").addLoader();
                    e.preventDefault();
                    var formData = new FormData($(formElement).get(0));
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false,
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.institution.reload();
                        uploadExcel.institutions.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnUploadExcel").removeLoader();
                    }).always(function () {

                    });
                }
            }),
            clear: function () {
                $("#btnUploadExcel").removeLoader();
                uploadExcel.institutions.object.resetForm();
            },
        },
        template: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#download-template").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admin/instituciones/excel-template`.proto().parseURL(), {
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
        init: function () {
            this.template.init();
        }
    };

    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.institution.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            clear: function () {
                $("#btnSave").removeLoader();
                modal.create.object.resetForm();
                $("#add-form select[name=InstitutionType]").val(0).trigger("change");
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
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.institution.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnEdit").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/instituciones/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=Name]").val(result.name);
                    $("#edit-form input[name=Id]").val(result.id);
                    $("#edit-form select[name=InstitutionType]").val(result.institutionType).trigger("change");
                    $("#edit-form input[name=IsTop1000]").prop("checked", result.isTop1000).trigger("change");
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
                text: "La Institución será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/instituciones/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La institución ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.institution.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "La institución presenta información relacionada"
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
    var switchInput = {
        init: function () {
            this.isTop1000.init();
        },
        isTop1000: {
            init: function () {
                $(".switch_isTop1000").bootstrapSwitch({
                    onText: _app.sharedLocalizer.general.yes,
                    offText: _app.sharedLocalizer.general.no,
                    onColor: "success",
                    offColor: "danger"
                });
            }
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.institution.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.institutionType.init();
        },
        institutionType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/tipos-instituciones/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#add-form select[name='InstitutionType']").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });

                    $("#edit-form select[name='InstitutionType']").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });

                });
            }
        }
    };
    return {
        init: function () {
            switchInput.init();
            datatable.init();
            search.init();
            modal.init();
            select.init();
            uploadExcel.init();
        }
    }
}();

$(function () {
    InitApp.init();
})