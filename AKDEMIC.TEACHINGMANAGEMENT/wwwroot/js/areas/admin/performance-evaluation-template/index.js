const Datatable = function () {
    const id = "#performance-evaluation-template-datatable";
    let datatable;

    const options = {
        ajax: {
            data: function (data, settings) {
                data["searchValue"] = $("#search").val();
            },
            url: `/admin/plantilla-evaluacion-desempenio/get`.proto().parseURL(),
            type: "GET"
        },
        columns: [
            {
                data: "name",
                title: "Nombre"
            },
            {
                data: "role",
                title: "Dirigido a"
            },
            {
                data: "max",
                title: "Rango de calificación"
            },
            {
                data: "isActive",
                title: "¿Es activo?",
                className: "text-center",
                render: function (data, type, row) {
                    if (row.isActive) {
                        return `<span class="m--font-success m--font-boldest2">ACTIVA</span>`;
                    } else {
                        return `<span class="m--font-danger m--font-boldest2">NO ACTIVA</span>`;
                    }
                }
            },
            {
                data: "questions",
                title: "Preguntas"
            },
            {
                data: "options",
                title: "Opciones",
                className: "text-center",
                orderable: false,
                render: function (data, type, row) {
                    var template = "";

                    template += "<button data-id='" + row.id + "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit' data-toggle='modal' data-target='#edit_modal'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";

                    if (row.users > 0) {
                        template += "<button class='btn btn-brand btn-sm m-btn--icon btn-deny'>Preguntas</button>";
                    }
                    else if (row.hasRaitingScale) {
                        template += "<button class='btn btn-brand btn-sm m-btn--icon btn-deny-2'>Preguntas</button>";
                    }
                    else {
                        if (!row.isActive) {
                            template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button> ";
                        }
                        template += "<button data-id='" + row.id + "' class='btn btn-brand btn-sm m-btn--icon btn-questions'>Preguntas</button> ";
                    }

                    if (row.isActive) {
                        template += `<a href='/admin/plantilla-evaluacion-desempenio/previsualizar/${row.id}' class='ml-1 btn btn-secondary btn-sm m-btn--icon'>Previsualizar</a>`;
                    }

                    if (row.isActive !== true && row.questions > 0) {
                        template += "<button data-id='" + row.id + "' class='btn btn-dark btn-sm m-btn--icon btn-active'>Establecer activo</button>";
                    }

                    return template;
                }
            }
        ]
    };

    var events = {
        init: function () {
            $(id).on("click", ".btn-delete", function () {
                var dataId = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La plantilla será eliminada",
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
                                url: "/admin/plantilla-evaluacion-desempenio/eliminar".proto().parseURL(),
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
            $(id).on("click", ".btn-edit", function () {
                var dataId = $(this).data("id");
                Form.Edit.show(dataId);
            });
            $(id).on("click", ".btn-questions", function () {
                var dataId = $(this).data("id");
                window.location.href = `/admin/plantilla-evaluacion-desempenio/${dataId}/preguntas`;
            });
            $(id).on("click", ".btn-deny", function () {
                swal({
                    type: "info",
                    title: "Información",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    confirmButtonText: "Entendido",
                    text: "No se puede modificar porque hay evaluaciones resueltas con esta plantilla"
                });
            });

            $(id).on("click", ".btn-deny-2", function () {
                swal({
                    type: "info",
                    title: "Información",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    confirmButtonText: "Entendido",
                    text: "No se puede modificar porque se ha registrado la escala valorativa"
                });
            });

            $(id).on("click", ".btn-active", function () {
                var dataId = $(this).data("id");
                $.ajax({
                    url: "/admin/plantilla-evaluacion-desempenio/activar".proto().parseURL(),
                    type: "POST",
                    data: {
                        id: dataId
                    },
                    success: function (e) {
                        datatable.ajax.reload();
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "La plantilla se estableció como activa",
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
    };

    var select = {
        init: function () {
            $(".max_select").select2({
                placeholder: "Seleccionar puntaje máximo",
                minimumResultsForSearch: -1,
            });

            $.when(
                $.ajax({
                    url: `/evaluacion-desempenio/roles`.proto().parseURL()
                })
            ).then(function (data) {
                $("#Add_RoleId").select2({
                    placeholder: "Seleccione un rol",
                    minimumResultsForSearch: -1,
                    allowClear: true,
                    data: data.items
                });
                $('#Add_RoleId').val('').trigger('change');
                $("#Edit_RoleId").select2({
                    placeholder: "Seleccione un rol",
                    minimumResultsForSearch: -1,
                    allowClear: true,
                    data: data.items
                });
                $('#Edit_RoleId').val('').trigger('change');
            });

            $("#import_modal").find("[name='PerformanceEvaluationTemplateId']").select2({
                allowClear: true,
                ajax: {
                    delay: 1000,
                    url: (`/admin/plantilla-evaluacion-desempenio/get/plantillas`).proto().parseURL(),
                },
                placeholder: "Seleccionar plantilla",
                dropdownParent: $('#import_modal')
            })
        }
    };

    var loadDatatable = function () {
        $("#Add_IsActive").parent().parent().hide();
        $("#search").doneTyping(function () {
            datatable.ajax.reload();
        });
        datatable = $(id).DataTable(options);
        events.init();
        select.init();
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
    var modalCreateId = "#add_modal";
    var formCreateId = "#add-form";
    var formCreateValidate;

    var modalEditId = "#edit_modal";
    var formEditId = "#edit-form";
    var formEditValidate;

    var modalImportId = "#import_modal";
    var formImportId = "#import-form";
    var formImportValidate;

    var events = {
        init: function () {
            $(modalCreateId).on("hidden.bs.modal", function () {
                form.reset.create();
                $('#Add_IsActive').prop('checked', false);
                $('#Add_TermId').val('').trigger('change');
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
                        text: "La plantilla se creó correctamente",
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
            import: function (formElements) {
                var formData = new FormData($(formElements)[0]);
                $(`${modalImportId} input, ${modalImportId} select, ${modalImportId} textarea`).attr("disabled", true);
                $("#btnImport").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalImportId} input, ${modalImportId} select, ${modalImportId} textarea`).attr("disabled", false);
                    $("#btnImport").removeLoader();
                }).done(function () {
                    $(modalImportId).modal('hide');
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "La plantilla se importó correctamente",
                        confirmButtonText: "Excelente"
                    });
                    Datatable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText !== null) $("#import_form_msg").html(e.responseText);
                    else $("#import_form_msg").html(_app.constants.ajax.message.error);
                    $("#import_form_msg").removeClass("m--hide").show();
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
                $('#Add_RoleId').val('').trigger('change');
                $(".max_select").val(null).trigger("change");
                formCreateValidate.resetForm();
            },
            edit: function () {
                $("#edit_form_msg").addClass("m--hide").hide();
                formEditValidate.reset();
                $(".max_select").val(null).trigger("change");
            },
            import: function () {
                $("#import_form_msg").addClass("m--hide").hide();
                formImportValidate.reset();
                $("#import_modal").find("[name='PerformanceEvaluationTemplateId']").val(null).trigger("change");
            }
        },
        show: {
            edit: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/plantilla-evaluacion-desempenio/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    console.log(result);
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Name"].value = result.name;
                    formElements["Edit_Target"].value = result.target;
                    formElements["Edit_Instructions"].value = result.instructions;

                    $("#Edit_Max").val(result.max).trigger("change");
                    $('#Edit_RoleId').val(result.roleId).trigger('change');
                    $("#Edit_RoleId>option").prop('disabled', false);
                    $("#Edit_RoleId").select2({
                        placeholder: "Seleccione un rol",
                        minimumResultsForSearch: -1,
                        allowClear: true
                    });
                    $("#Edit_EnabledCriterions").prop("checked", result.enabledCriterions);
                    if (result.questions > 0) {
                        $("#Edit_IsActive").parent().parent().show();
                    }
                    else {
                        $("#Edit_IsActive").parent().parent().hide();
                    }

                    if (result.isActive) {
                        $('#Edit_IsActive').prop('checked', true);
                    }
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
            formImportValidate = $(formImportId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.import(formElement);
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