var supplier = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        private.datatable.objects["supplier-datatable-get"].draw();
                    });

                    private.datatable.objects["supplier-datatable-get"] = $("#supplier-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                                data["userId"] = $("#supplier-header-form .user-select2").val();
                            },
                            url: "/tesoreria/proveedores/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        serverSide: true,
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Proveedor"
                            },
                            {
                                data: "ruc",
                                name: "ruc",
                                title: "RUC"
                            },
                            {
                                data: "user.fullName",
                                name: "user.fullName",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    if (row.user != null) {
                                        render += row.user.fullName;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Usuario"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="supplier.modal.load.detail(this, event, '${row.proto().encode()}')"><span><i class="la la-eye"></i><span> Detalle </span></span></button> 
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="supplier.modal.load.update(this, event, '${row.proto().encode()}')\"><span><i class=\"la la-edit\"></i><span> Editar </span></span></button> 
                                        <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only" onclick="supplier.swal.load.delete(this, event, '${"/tesoreria/proveedores/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')\"><i class=\"la la-trash\"></i></button> 
                                    `;

                                    return render;
                                },
                                title: "Opciones"
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        modal: {
            objects: {}
        },
        events: {
            init: function () {
                $("#supplier-modal-create-form input[name='PhoneNumber']").keypress(function (event) {
                    if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                        event.preventDefault();
                    }
                }).on('paste', function (event) {
                    event.preventDefault();
                });

                $("#supplier-modal-update-form input[name='PhoneNumber']").keypress(function (event) {
                    if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                        event.preventDefault();
                    }
                }).on('paste', function (event) {
                    event.preventDefault();
                });
            }
        },
        select2: {
            load: {
                supplierUser: function () {
                    $("#supplier-modal-create-form .supplier-user-select2, #supplier-modal-update-form .supplier-user-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`supplier-user-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/tesoreria/usuarios/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });
                },
                user: function () {
                    $("#supplier-header-form .user-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`user-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/tesoreria/usuarios/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#supplier-header-form .user-select2").on("change select2:select", function (e) {
                        private.datatable.objects["supplier-datatable-get"].draw();
                    });
                },
                states: function () {
                    $("#supplier-modal-create-form .state-select").select2();
                    $("#supplier-modal-update-form .state-select").select2();
                },
                supplierCategory: function () {
                    $.ajax({
                        url: ("/proveedor-rubros/get").proto().parseURL(),
                        type: "GET"
                    }).done(function (result) {
                        $("#supplier-modal-create-form .supplier-category-select2").select2({
                            data: result
                        });

                        $("#supplier-modal-update-form .supplier-category-select2").select2({
                            data: result
                        });
                    });
                }
            },
            objects: {}
        },
        swal: {
            objects: {}
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["supplier-modal-create-form"] = $("#supplier-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            supplier.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["supplier-modal-update-form"] = $("#supplier-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            supplier.ajax.load.update(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    return {
        ajax: {
            load: {
                create: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["supplier-ajax-create"] = $.ajax({
                        data: {
                            UserId: formElements["UserId"].value,
                            Name: formElements["Name"].value,
                            RUC: formElements["RUC"].value,
                            Address: formElements["Address"].value,
                            PhoneNumber: formElements["PhoneNumber"].value,
                            Email: formElements["Email"].value,
                            State: formElements["State"].value,
                            SupplierCategoryId: formElements["SupplierCategoryId"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            supplier.datatable.getObject("supplier-datatable-get").draw();
                            supplier.modal.getObject("supplier-modal-create").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                            }
                        });
                },
                delete: function (data, url) {
                    $.ajax({
                        data: {
                            Id: data.id
                        },
                        type: "POST",
                        url: url
                    })
                        .always(function (data, textStatus, jqXHR) {
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            supplier.datatable.getObject("supplier-datatable-get").draw();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["supplier-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            UserId: formElements["UserId"].value,
                            Name: formElements["Name"].value,
                            RUC: formElements["RUC"].value,
                            Address: formElements["Address"].value,
                            PhoneNumber: formElements["PhoneNumber"].value,
                            Email: formElements["Email"].value,
                            State: formElements["State"].value,
                            SupplierCategoryId: formElements["SupplierCategoryId"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            supplier.datatable.getObject("supplier-datatable-get").draw();
                            supplier.modal.getObject("supplier-modal-update").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                            }
                        });
                }
            },
            getObject: function (key) {
                return private.ajax.objects[key];
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            private.events.init();
            private.select2.load.supplierUser();
            private.select2.load.user();
            private.select2.load.states();
            private.select2.load.supplierCategory();
            private.validate.load.create();
            private.validate.load.update();
        },
        modal: {
            load: {
                create: function (element, event) {
                    var supplierModalCreateForm = document.getElementById("supplier-modal-create-form");
                    private.modal.objects["supplier-modal-create"] = $("#supplier-modal-create").modal("show");
                },
                detail: function (element, event, data) {
                    var supplierModalDetailForm = document.getElementById("supplier-modal-detail-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: supplierModalDetailForm
                    });

                    _app.modules.form.fill({
                        element: supplierModalDetailForm,
                        data: {
                            Id: data.id,
                            UserName: data.user != null ? data.user.fullName : "---",
                            Name: data.name,
                            RUC: data.ruc,
                            Address: data.address,
                            PhoneNumber: data.phoneNumber,
                            Email: data.email,
                            StateText: data.stateText,
                            SupplierCategoryText: data.supplierCategory.name
                        }
                    });

                    private.modal.objects["supplier-modal-detail"] = $("#supplier-modal-detail").modal("show");
                },
                update: function (element, event, data) {
                    var supplierModalUpdateForm = document.getElementById("supplier-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: supplierModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: supplierModalUpdateForm,
                        data: {
                            Id: data.id,
                            UserId: data.userId,
                            Name: data.name,
                            RUC: data.ruc,
                            Address: data.address,
                            PhoneNumber: data.phoneNumber,
                            Email: data.email,
                            State: data.state,
                            SupplierCategoryId: data.supplierCategoryId
                        }
                    });


                    $("#supplier-modal-update .state-select").val(data.state).trigger("change");
                    $("#supplier-modal-update .supplier-category-select2").val(data.supplierCategoryId).trigger("change");

                    $("#supplier-modal-update .supplier-user-select2").val(null).trigger("change");

                    if (data.user != null) {
                        $("#supplier-modal-update .supplier-user-select2").append(new Option(data.user.fullName, data.userId, true, true)).trigger("change");
                    }

                    private.modal.objects["supplier-modal-update"] = $("#supplier-modal-update").modal("show");
                }
            },
            getObject: function (key) {
                return private.modal.objects[key];
            }
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        },
        swal: {
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["supplier-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                supplier.ajax.load.delete(data, url);
                            });
                        },
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                }
            },
            getObject: function (key) {
                return private.swal.objects[key];
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
}());

$(function () {
    supplier.init();
});
