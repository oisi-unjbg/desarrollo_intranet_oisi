var subcategoryTable = function () {
    var id = "#subcategory-datatable";
    var datatable;
    var options = {
        search: {
            input: $("#search")
        },
        data: {
            source: {
                read: {
                    method: "GET",
                    url: ("/admin/subcategoria/get").proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "name",
                title: "Nombre",
                width: 220
            },
            {
                field: "category",
                title: "Categoría",
                width: 220
            },
            {
                field: "options",
                title: "Opciones",
                textAlign: "center",
                width: 200,
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    var template = "";
                    template += "<button data-toggle='modal' data-target='#edit_subcategory_modal' data-id='" +
                        row.id +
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
                        text: "La sub categoría será eliminada",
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
                                    url: ("/admin/subcategoria/eliminar/post").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: dataId
                                    },
                                    success: function () {
                                        datatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La sub categoría ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer la sub categoría tiene información relacionada"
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
                       title: `Estás ${msg} la sub categoría <strong>${dataName}</strong> ¿Desea continuar?`,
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
                                   url: `/admin/subcategoria/${dataId}/editar/estado/post`.proto().parseURL(),
                                   data: {
                                       isActive: isActive
                                   },
                                   type: "POST",
                                   success: function (result) {
                                       swal({
                                           type: "success",
                                           title: "Completado",
                                           text: `Se actualizó el estado de la sub categoría ${dataName}`,
                                           confirmButtonText: "Excelente"
                                       });
                                   },
                                   error: function (errormessage) {
                                       swal({
                                           type: "error",
                                           title: "Error",
                                           confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                           confirmButtonText: "Entendido",
                                           text: "Ocurrió un error al intentar actualizar el estado de la sub categoría"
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
        // var cid = $(".select2-category").val();
        //var aid = $("#areacareer-filter").val();
        //var aydid = $("#academicyear-filter").val();
        if (datatable !== undefined)
            datatable.destroy();
        options.data.source.read.url = ("/admin/subcategoria/get").proto().parseURL();
        datatable = $(id).mDatatable(options);
        $(datatable).on("m-datatable--on-layout-updated", function () {
            events.init();
        });
    };
    return {
        init: function () {
            //   filters.init();
            loadDatatable();
            //fileInput.init();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

var Form = function () {
    var modalCreateId = "#add_subcategory_modal";
    var formCreateId = "#add-subcategory-form";
    var formCreateValidate;

    var modalEditId = "#edit_subcategory_modal";
    var formEditId = "#edit-subcategory-form";
    var formEditValidate;
    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {
                    $(modalCreateId).one("hidden.bs.modal", function () {
                        form.reset.create();
                    });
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
                    subcategoryTable.reload();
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
                    subcategoryTable.reload();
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
                    url: `/admin/subcategoria/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $(formEditId).get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Name"].value = result.name;
                    formElements["Edit_Description"].value = result.description;
                    $("#Edit_CategoryId").val(result.categoryid).trigger("change.select2");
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


    var validate = {
        init: function () {
            this.create.init();
            this.edit.init();
        },
        create: {
            init: function () {
                formCreateValidate = $(formCreateId).validate({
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
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.edit(formElement);
                    }
                });
            }
        }
    }

    var select = {
        modal: {
            init: function () {
                $.ajax({
                    url: ("/categorias/get").proto().parseURL()
                }).done(function (data) {
                    $("#Add_CategoryId").select2({
                        placeholder: "Seleccione una categoría",
                        minimumResultsForSearch: -1,
                        data: data.items
                    });
                    $("#Edit_CategoryId").select2({
                        placeholder: "Seleccione una categoría",
                        minimumResultsForSearch: -1,
                        data: data.items
                    });

                });
            }
        }
    }
    return {
        init: function () {
            validate.init();
            events.init();
            select.modal.init();
        },
        Edit: {
            show: function (id) {
                select.modal.init();

                form.show.edit(id);
            }
        }
    }
}();
$(function () {
    subcategoryTable.init();
    Form.init();
});