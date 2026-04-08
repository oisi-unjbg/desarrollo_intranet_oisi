var MeasurementUnitTable = function () {
    var id = "#measurementUnit-datatable";
    var datatable;
    var options = {
        search: {
            input: $("#search")
        },
        data: {
            source: {
                read: {
                    method: "GET",
                    url: ("/admin/unidades/get").proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "name",
                title: "Nombre"
            },
            {
                field: "options",
                title: "Opciones",
                textAlign: "center",
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var template = "";
                    template += "<button data-toggle='modal' data-target='#edit_measurementUnit_modal' data-id='" + row.id +
                        "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                    template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                    return template;
                }
            },
            {
                field: "isactive",
                title: "Activo",
                width: 100,
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    var template = "";
                    if (row.isactive) {
                        template += "<span class='m-switch m-switch--outline m-switch--icon m-switch--primary'><label><input id='IsActive' type='checkbox' data-id='" +
                            row.id + "' data-name='" +
                            row.name + "' checked><span></span></label></span>";
                    } else {
                        template += "<span class='m-switch m-switch--outline m-switch--icon m-switch--primary'><label><input id='IsActive' type='checkbox' data-id='" +
                            row.id + "' data-name='" +
                            row.name + "' ><span></span></label></span>";
                    }
                    return template;
                }
            }
        ]
    }
    var events = {
        init: function () {
            $(".btn-edit").on("click",
            function () {
                var dataId = $(this).data("id");
                Form.Edit.show(dataId);
            });
            $('.letters').keypress(function (event) {
                var inputValue = event.which;
                // allow letters and whitespaces only.
                if (!(inputValue >= 65 && inputValue <= 120) && (inputValue != 32 && inputValue != 0)) {
                    event.preventDefault();
                }
            });
            $(".btn-delete").on("click",
                function () {
                    var dataId = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La unidad de medida será eliminado",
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
                                    url: ("/admin/unidades/eliminar/post").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: dataId
                                    },
                                    success: function () {
                                        datatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La unidad de medida ha sido eliminada con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "La unidad de medida tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            $("[id *=IsActive]").on("change",
               function () {
                   var thisChk = $(this);
                   var dataId = $(this).data("id");
                   var dataName = $(this).data("name");
                   var isActive = $(this).prop("checked");
                   var prevValue = !isActive;
                   var msg = isActive ? "habilitando" : "deshabilitando";
                   swal({
                       title: `Estás ${msg} la unidad de medida <strong>${dataName}</strong> ¿Desea continuar?`,
                       text: "Los cambios se guardarán permanentemente",
                       type: "warning",
                       showCancelButton: true,
                       confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                       cancelButtonText: "Cancelar",
                       showLoaderOnConfirm: true,
                       confirmButtonText: "Sí, continuar",
                       allowOutsideClick: false,
                       preConfirm: () => {
                           return new Promise((resolve) => {
                               $.ajax({
                                   url: `/admin/unidades/${dataId}/editar/estado/post`.proto().parseURL(),
                                   data: {
                                       isActive: isActive
                                   },
                                   type: "POST",
                                   success: function (result) {
                                       swal({
                                           type: "success",
                                           title: "Completado",
                                           text: `Se actualizó el estado de la unidad de medida ${dataName}`,
                                           confirmButtonText: "Excelente"
                                       });
                                   },
                                   error: function (errormessage) {
                                       swal({
                                           type: "error",
                                           title: "Error",
                                           confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                           confirmButtonText: "Entendido",
                                           text: "Ocurrió un error al intentar actualizar el estado de la unidad de medida"
                                       });
                                       thisChk.prop("checked", prevValue);
                                   }
                               });
                           });
                       }
                   }).then((result) => {
                       if (!result.value) {
                           thisChk.prop("checked", prevValue);
                       }
                   });
               });
        }
    }
    var loadDatatable = function () {
        if (datatable !== undefined)
            datatable.destroy();
        options.data.source.read.url = ("/admin/unidades/get").proto().parseURL();
        datatable = $(id).mDatatable(options);
        $(datatable).on("m-datatable--on-layout-updated", function () {
            events.init();
        });
    };
    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

var Form = function () {
    var modalCreateId = "#add_measurementUnit_modal";
    var formCreateId = "#add-measurementUnit-form";
    var formCreateValidate;

    var modalEditId = "#edit_measurementUnit_modal";
    var formEditId = "#edit-measurementUnit-form";
    var formEditValidate;
    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {

                    $(modalCreateId).one("hidden.bs.modal", function () {
                        form.reset.create();
                    });
                });
            $(".integer").keypress(function (e) {
                //if the letter is not digit then display error and don't type anything
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //display error message
                    return false;
                }
            });
        }
    }
    var form = {
        submit: {
            create: function (formElements) {
                var data = $(formElements).serialize();
                $(`${modalCreateId} input, ${modalCreateId} select`).attr("disabled", true);
                $("#btnCreate").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: data
                }).always(function () {
                    $(`${modalCreateId} input, ${modalCreateId} select`).attr("disabled", false);
                    $("#btnCreate").removeLoader();
                }).done(function () {
                    $(modalCreateId).modal("toggle");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    MeasurementUnitTable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                });
            },
            edit: function (formElements) {
                var data = $(formElements).serialize();
                $(`${modalEditId} input, ${modalEditId} select`).attr("disabled", true);
                $("#btnEdit").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: data
                }).always(function () {
                    $(`${modalEditId} input, ${modalEditId} select`).attr("disabled", false);
                    $("#btnEdit").removeLoader();
                }).done(function () {
                    $(modalEditId).modal("toggle");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    MeasurementUnitTable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
                    else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#edit_form_msg").removeClass("m--hide").show();
                });
            }
        },
        reset: {
            create: function () {
                $("#add_form_msg").addClass("m--hide").hide();
                formCreateValidate.resetForm();
            },
            edit: function () {
                $("#edit_form_msg").addClass("m--hide").hide();
                formEditValidate.resetForm();
            }
        },
        show: {
            edit: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/unidades/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $(formEditId).get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Name"].value = result.name;
                   
                    mApp.unblockPage();
                    $(modalEditId).one("hidden.bs.modal", function () {
                        form.reset.edit();
                    });
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        }
    }

    var validateRules = {
        Add_PhoneNumber: {
            digits: true
        },
        Edit_PhoneNumber: {
            digits: true
        }
    };
    var validate = {
        init: function () {
            this.create.init();
            this.edit.init();
        },
        create: {
            init: function () {
                formCreateValidate = $(formCreateId).validate({
                    rules: validateRules,
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.create(formElement);
                    }
                });
            }
        },
        edit: {
            init: function () {
                formEditValidate = $(formEditId).validate({
                    rules: validateRules,
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.edit(formElement);
                    }
                });
            }
        }
    }
    return {
        init: function () {
            validate.init();
            events.init();
        },
        Edit: {
            show: function (id) {
                form.show.edit(id);
            }
        }
    }
}();
$(function () {
    MeasurementUnitTable.init();
    Form.init();
});