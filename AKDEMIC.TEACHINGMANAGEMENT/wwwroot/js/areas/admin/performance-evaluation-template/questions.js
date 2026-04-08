const templateId = $("#id").val();

const Datatable = function () {
    const id = "#performance-evaluation-question-datatable";
    let datatable;


    const options_1 = {
        ajax: {
            data: function (data, settings) {
                data["searchValue"] = $("#search").val();
            },
            url: `/admin/plantilla-evaluacion-desempenio/preguntas/${templateId}/get`.proto().parseURL(),
            type: "GET"
        },
        ordering: false,
        columns: [
            {
                data: "description",
                title: "Descripción"
            },
            {
                data: "criterion",
                title: "Criterio",
                visible: enabledCriterions
            },
            {
                data: "options",
                title: "Opciones",
                className: "text-center",
                orderable: false,
                render: function (data, type, row) {
                    var template = "";
                    template += "<button data-id='" + row.id + "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit' data-toggle='modal' data-target='#edit_modal'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                    template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                    return template;
                }
            }
        ]
    };

    const options_by_criterions = {
        ajax: {
            data: function (data, settings) {
                data["searchValue"] = $("#search").val();
            },
            url: `/admin/plantilla-evaluacion-desempenio/preguntas/${templateId}/get`.proto().parseURL(),
            type: "GET"
        },
        ordering: false,
        columns: [
            {
                data: "criterion",
                title: "Criterio",
            },
            {
                data: "description",
                title: "Descripción"
            },
            {
                data: "options",
                title: "Opciones",
                className: "text-center",
                orderable: false,
                render: function (data, type, row) {
                    var template = "";
                    template += "<button data-id='" + row.id + "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit' data-toggle='modal' data-target='#edit_modal'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                    template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                    return template;
                }
            }
        ],
        rowGroup: {
            dataSrc: "criterion"
        },
        columnDefs: [
            {
                visible: false,
                targets: 0
            }
        ],
    }

    const options = enabledCriterions ? options_by_criterions : options_1;

    var events = {
        init: function () {
            $(id).on("click", ".btn-delete", function () {
                var dataId = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La pregunta será eliminada",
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
                                url: "/admin/plantilla-evaluacion-desempenio/preguntas/eliminar".proto().parseURL(),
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
        }
    };

    var loadDatatable = function () {
        $("#search").doneTyping(function () {
            datatable.ajax.reload();
        });
        datatable = $(id).DataTable(options);
        events.init();
        $("#Add_TemplateId").val(templateId);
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

const Datatatble_Criterions = function () {
    let datatable;
    const options = {
        ajax: {
            url: `/admin/plantilla-evaluacion-desempenio/criterios/${templateId}/get-datatable`,
            type: "GET",
            data: function (data) {
                data["searchValue"] = $("#search_criterion").val();
            }
        },
        columns: [
            {
                data: "name",
                title: "Nombre",
                orderable: false
            },
            {
                data: null,
                orderable: false,
                title: "Opciones",
                render: function (row) {
                    var template = "";
                    template += "<button type='button' data-id='" + row.id + "' data-name='" + row.name + "' data-description='" + row.description + "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                    template += "<button type='button' data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                    return template;
                }
            }
        ]
    }

    var modal = {
        object: $("#modal_criterions"),
        form: {
            object: $("#form_criterion").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var msg = $("#form_criterion").data("msg");
                    var formData = new FormData($(formElement)[0]);
                    formData.append("TemplateId", templateId);
                    $("#form_criterion").find(":input").attr("disabled", true);

                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function () {
                            modal.events.clean();
                            swal({
                                type: "success",
                                title: "Completado",
                                text: msg,
                                confirmButtonText: "Excelente"
                            });
                            Datatatble_Criterions.reload();
                        }).fail(function (e) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        }).
                        always(function (e) {
                            $("#form_criterion").find(":input").attr("disabled", false);
                        })
                }
            })
        },
        add: {
            show: function () {
                $("#form_criterion").attr("action", "/admin/plantilla-evaluacion-desempenio/criterios/agregar");
                $("#form_criterion").data("msg", "El criterio se creó correctamente");
            }
        },
        edit: {
            show: function (id, name, description) {
                $("#form_criterion").attr("action", "/admin/plantilla-evaluacion-desempenio/criterios/editar");
                $("#form_criterion").find("[name='Id']").val(id);
                $("#form_criterion").find("[name='Name']").val(name);
                $("#form_criterion").find("[name='Description']").val(description);
                $("#form_criterion").data("msg", "El criterio se actualizó correctamente");
            }
        },
        events: {
            onHidden: function () {
                modal.object.on('hidden.bs.modal', function (e) {
                    modal.form.object.resetForm();
                })
            },
            clean: function () {
                $(".btn-edit-criterions").addClass("d-none");
                $(".btn-add-criterion").removeClass("d-none");
                modal.add.show();
                modal.form.object.resetForm();
            },
            init: function () {
                this.onHidden();
            }
        },
        init: function () {
            modal.events.init();
        }
    }

    var events = {
        onDelete: function () {
            datatable.on("click", ".btn-delete", function () {
                var dataId = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El criterio será eliminada",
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
                                url: "/admin/plantilla-evaluacion-desempenio/criterios/eliminar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: dataId
                                },
                                success: function (e) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El criterio ha sido eliminado con éxito",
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
        },
        onEdit: function () {
            datatable.on("click", ".btn-edit", function () {
                var dataId = $(this).data("id");
                var name = $(this).data("name");
                var description = $(this).data("description");
                modal.edit.show(dataId, name, description);

                $(".btn-edit-criterions").removeClass("d-none");
                $(".btn-add-criterion").addClass("d-none");
            });
        },
        onCancel: function () {
            modal.object.on("click", ".btn-cancel-criterion", function () {
                modal.events.clean();
            });
        },
        init: function () {
            this.onDelete();
            this.onEdit();
            this.onCancel();
        }
    }

    return {
        init: function () {
            datatable = $("#performance-evaluation-criterion-datatable").DataTable(options);
            events.init();
            modal.init();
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

    var events = {
        init: function () {
            $(modalCreateId).on("hidden.bs.modal", function () {
                form.reset.create();
                $("#Add_TemplateId").val(templateId);
                $('#Add_IsActive').prop('checked', false);
                $('#Add_TermId').val('').trigger('change');
                $('#Add_CriterionId').val(null).trigger('change');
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
                        text: "La pregunta se creó correctamente",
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
                    url: `/admin/plantilla-evaluacion-desempenio/pregunta/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Description"].value = result.description;

                    $("#Edit_TemplateId").val(templateId);

                    if (enabledCriterions) {
                        if (!$('#Edit_CriterionId').find("option[value='" + result.criterionId + "']").length) {
                            var option = new Option(result.criterion, result.criterionId);
                            $("#Edit_CriterionId").append(option);
                            $("#Edit_CriterionId").val(result.criterionId).trigger("change");
                        }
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

const Select = function () {

    var criterion = {
        init: function () {
            $("#Add_CriterionId").select2({
                ajax: {
                    url: `/get-evaluacion-desempeño-criterios?templateId=${templateId}`,
                    data: {
                        templateId: templateId
                    },
                    type: "GET"
                },
                delay: 500,
                placeholder: "Seleccionar criterio",
                dropdownParent: $("#add_modal")
            })

            $("#Edit_CriterionId").select2({
                ajax: {
                    url: `/get-evaluacion-desempeño-criterios`,
                    data: {
                        templateId: templateId
                    },
                    type: "GET"
                },
                delay: 500,
                placeholder: "Seleccionar criterio",
                dropdownParent: $("#edit_modal")
            })
        }
    }

    return {
        init: function () {
            criterion.init();
        }
    }
}();

$(function () {
    Datatable.init();
    Datatatble_Criterions.init();
    Form.init();
    Select.init();
});