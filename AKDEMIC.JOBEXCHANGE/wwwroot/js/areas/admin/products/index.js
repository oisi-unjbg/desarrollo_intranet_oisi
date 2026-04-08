var productsTable = function () {
    var id = "#products-datatable";
    var datatable;
    var options = {
        search: {
            input: $("#search")
        },
        data: {
            source: {
                read: {
                    method: "GET",
                    url: ("/admin/productos/get").proto().parseURL()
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
                field: "code",
                title: "Código",
                width: 80
            },
            {
                field: "alternativecode",
                title: "Código Alternativo",
                width: 80
            },
            {
                field: "type",
                title: "Tipo de Producto",
                width: 120
            },
            {
                field: "category",
                title: "Categoría",
                width: 120
            },
            {
                field: "measurement",
                title: "Unid. de Medida",
                width: 80
            },
            {
                field: "state",
                title: "Estado",
                textAlign: "center",
                sortable: false,
                width: 80,
                filterable: false,
                template: function (row) {
                    switch (row.state) {
                        case 1:
                            return "<span class='m-badge m-badge--metal m-badge--wide'> Inactivo </span>";
                        case 2:
                            return "<span class='m-badge m-badge--success m-badge--wide'> Activo </span>";
                        case 3:
                            return "<span class='m-badge m-badge--danger m-badge--wide'> Agotado </span>";
                    }
                }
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
                    template += "<button data-toggle='modal' data-target='#edit_products_modal' data-id='" +
                        row.id +
                        "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                    template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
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
                        text: "El producto será eliminado",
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
                                    url: ("/admin/productos/eliminar/post").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: dataId
                                    },
                                    success: function () {
                                        datatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El producto ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function () {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Al parecer el producto tiene información relacionada"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
        }
    }
    var loadDatatable = function () {
        var typeid = $("#type-filter").val();
        var categoryid = $("#category-filter").val();
        var state = $("#state-filter").val();
        if (datatable !== undefined)
            datatable.destroy();
        options.data.source.read.url = ("/admin/productos/get?tid="
            + typeid + "&cid=" + categoryid + "&state=" + state).proto().parseURL();
        datatable = $(id).mDatatable(options);
        $(datatable).on("m-datatable--on-layout-updated", function () {
            events.init();
        });
    };
    return {
        init: function () {
            //  filters.init();
            loadDatatable();
            //fileInput.init();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

var Form = function () {
    var modalCreateId = "#add_products_modal";
    var formCreateId = "#add-products-form";
    var formCreateValidate;

    var modalEditId = "#edit_products_modal";
    var formEditId = "#edit-products-form";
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
                    productsTable.reload();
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
                    productsTable.reload();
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
                    url: `/admin/productos/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $(formEditId).get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Name"].value = result.name;
                    formElements["Edit_Description"].value = result.description;
                    formElements["Edit_Code"].value = result.code;
                    formElements["Edit_AlternativeCode"].value = result.alternativecode;
                    $("#Edit_ProductTypeId").val(result.producttypeid).trigger("change.select2");
                    $("#Edit_CategoryId").val(result.categoryid).trigger("change.select2");
                    $("#Edit_MeasurementUnitId").val(result.measurementunitid).trigger("change.select2");
                    $("#Edit_State").val(result.state).trigger("change.select2");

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
                $.when(
                $.ajax({
                    url: "/tiposdeproducto/get".proto().parseURL()
                }),
                $.ajax({
                    url: ("/categorias/get").proto().parseURL()
                }),
				$.ajax({
				    url: "/unidadesdemedida/get".proto().parseURL()
				}),
				$.ajax({
				    url: "/estadosdeproducto/get".proto().parseURL()
				})).then(function (data1, data2, data3, data4) {
				    $("#type-filter").select2({
				        placeholder: "Seleccione un tipo de producto",
				        minimumResultsForSearch: -1,
				        data: data1[0].items
				    });
				    $("#category-filter").select2({
				        placeholder: "Seleccione  una categoría",
				        minimumResultsForSearch: -1,
				        data: data2[0].items
				    });
				    $("#state-filter").select2({
				        placeholder: "Seleccione un estado",
				        minimumResultsForSearch: -1,
				        data: data4[0].items
				    });
				    $("#type-filter,#category-filter,#state-filter").on("change",
                      function (e) {
                          productsTable.init();
                      });
				    
				    $("#Add_ProductTypeId").select2({
				        placeholder: "Seleccione un tipo de producto",
				        minimumResultsForSearch: -1,
				        data: data1[0].items
				    });
				    $("#Edit_ProductTypeId").select2({
				        placeholder: "Seleccione un tipo de producto",
				        minimumResultsForSearch: -1,
				        data: data1[0].items
				    });
				    $("#Add_CategoryId").select2({
				        placeholder: "Seleccione una categoría",
				        minimumResultsForSearch: -1,
				        data: data2[0].items
				    });
				    $("#Edit_CategoryId").select2({
				        placeholder: "Seleccione una categoría",
				        minimumResultsForSearch: -1,
				        data: data2[0].items
				    });
				    $("#Add_MeasurementUnitId").select2({
				        placeholder: "Seleccione una unidad de medida",
				        minimumResultsForSearch: -1,
				        data: data3[0].items
				    });
				    $("#Edit_MeasurementUnitId").select2({
				        placeholder: "Seleccione una unidad de medida",
				        minimumResultsForSearch: -1,
				        data: data3[0].items
				    });
				    $("#Add_State").select2({
				        placeholder: "Seleccione el estado",
				        minimumResultsForSearch: -1,
				        data: data4[0].items
				    });
				    $("#Edit_State").select2({
				        placeholder: "Seleccione el estado",
				        minimumResultsForSearch: -1,
				        data: data4[0].items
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
    productsTable.init();
    Form.init();
});