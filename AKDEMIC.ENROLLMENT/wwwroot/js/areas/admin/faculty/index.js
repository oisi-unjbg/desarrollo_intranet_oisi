const Datatable = function () {
    const id = "#faculty-datatable";
    let datatable;

    const options = {
        ajax: {
            url: "/admin/facultades/get".proto().parseURL(),
            type: "GET",
            dataType: "JSON",
            data: function (data) {
                delete data.columns;
                data.search = $("#search").val();
            }
        },
        serverSide: false,
        order: [[0, "asc"]],
        columns: [
            {
                title: "Código",
                data: "code"
            },
            {
                title: "Nombre",
                data: "name"
            },
            {
                title: "Res. decanal",
                orderable: false,
                data: "decanalResolutionNumber"
            },
            {
                title: "Res. rectoral",
                orderable: false,
                data: "rectoralResolutionNumber"
            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data) {
                    return `<button type="button" data-id="${data.id}" data-obj="${data.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar" data-toggle="modal" data-target="#edit-modal"><i class="la la-edit"></i> Editar</button> ` +
                        `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: "Excel",
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/admin/facultades/facultades/excel`.proto().parseURL(), {
                        httpMethod: 'GET'
                    }).done(function () {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }).fail(function () {
                        toastr.error("Error al descargar el archivo", "Error");
                    }).always(function () {
                        $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                    });
                }
            },
            {
                text: "Pdf",
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/admin/facultades/facultades/pdf`.proto().parseURL(), {
                        httpMethod: 'GET'
                    }).done(function () {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }).fail(function () {
                        toastr.error("Error al descargar el archivo", "Error");
                    }).always(function () {
                        $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                    });
                }
            }
        ]
    };

    var events = {
        init: function () {
            $(id).on("click", ".btn-edit", function () {
                //var dataId = $(this).data("id");
                var obj = $(this).data("obj");
                obj = obj.proto().decode();
                //Form.Edit.show(dataId);

                var formElements = $("#edit-form").get(0).elements;
                formElements["Edit_Id"].value = obj.id;
                formElements["Edit_Name"].value = obj.name;
                formElements["Edit_DecanalResolution"].value = obj.decanalResolutionNumber;
                formElements["Edit_RectoralResolution"].value = obj.rectoralResolutionNumber;
                formElements["Edit_Abbreviation"].value = obj.abbreviation;
                formElements["Edit_SuneduCode"].value = obj.suneduCode;
                obj.isValid ? $("#Edit_IsValid").prop("checked", true) : $("#Edit_IsValid").prop("checked", false);
            });

            $(id).on("click", ".btn-delete", function () {
                var dataId = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La plantilla será eliminada. **No es posible eliminar una facultad con información relacionada.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                url: "/admin/facultades/eliminar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: dataId
                                },
                                success: function (e) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: e,
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };

    var loadDatatable = function () {
        $("#search").doneTyping(function () {
            datatable.ajax.reload();
        });
        datatable = $(id).DataTable(options);
        events.init();
    };

    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.ajax.reload();
        }
    };
}();

var Form = function () {

    var modalCreateId = "#add-modal";
    var formCreateId = "#add-form";
    var formCreateValidate;

    var modalEditId = "#edit-modal";
    var formEditId = "#edit-form";
    var formEditValidate;

    var events = {
        init: function () {
            $(modalCreateId).on("hidden.bs.modal", function () {
                form.reset.create();
            });
        }
    };

    var form = {
        submit: {
            create: function (formElements) {
                var formData = new FormData($(formElements)[0]);
                $(`${modalCreateId} input, ${modalCreateId} select, ${modalCreateId} textarea`).attr("disabled", true);
                $("#btnCreate").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalCreateId} input, ${modalCreateId} select, ${modalCreateId} textarea`).attr("disabled", false);
                    $("#btnCreate").removeLoader();
                }).done(function () {
                    $(modalCreateId).modal('hide');
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "La facultad se creó correctamente",
                        confirmButtonText: "Excelente"
                    });
                    Datatable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText !== null) $("#add_form_msg_txt").html(e.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                });
            },
            edit: function (formElements) {
                var formData = new FormData($(formElements)[0]);
                $(`${modalEditId} input, ${modalEditId} select, ${modalEditId} textarea`).attr("disabled", true);
                $("#btnEdit").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalEditId} input, ${modalEditId} select, ${modalEditId} textarea`).attr("disabled", false);
                    $("#btnEdit").removeLoader();
                }).done(function () {
                    $(modalEditId).modal('hide');
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    Datatable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText !== null) $("#edit_form_msg_txt").html(e.responseText);
                    else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#edit_form_msg").removeClass("m--hide").show();
                });
            }
        },
        reset: {
            create: function () {
                $("#add_form_msg").addClass("m--hide").hide();
                $('#Add_CareerId').val('').trigger('change');
                formCreateValidate.resetForm();
            },
            edit: function () {
                $("#edit_form_msg").addClass("m--hide").hide();
                formEditValidate.reset();
            }
        },
        show: {
            edit: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/facultades/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Name"].value = result.name;
                    formElements["Edit_Resolution"].value = result.resolution;
                    formElements["Edit_Abbreviation"].value = result.abbreviation;

                    result.isValid ? $("#Edit_IsValid").prop("checked", true) : $("#Edit_IsValid").prop("checked", false);

                    mApp.unblockPage();
                    $(modalEditId).on("hidden.bs.modal", function () {
                        form.reset.edit();
                    });
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        }
    };

    var validateRules = {
        Add_Name: {
            required: true,
            maxlength: 100
        },
        Edit_Name: {
            required: true,
            maxlength: 100
        }
    };
    var validate = {
        init: function () {
            formCreateValidate = $(formCreateId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.create(formElement);
                }
            });
            formEditValidate = $(formEditId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit(formElement);
                }
            });
        }
    };
    return {
        init: function () {
            events.init();
            validate.init();
        },
        Edit: {
            show: function (id) {
                form.show.edit(id);
            }
        }
    };
}();

$(function () {
    Datatable.init();
    Form.init();
});