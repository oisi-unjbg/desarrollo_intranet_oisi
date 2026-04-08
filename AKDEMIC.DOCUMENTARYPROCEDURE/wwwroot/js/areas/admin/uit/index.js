var uit = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["uit-datatable-get"] = $("#uit-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/uits/get".proto().parseURL(),
                                },
                            },
                        },
                        columns: [
                            {
                                field: "value",
                                title: "Valor del UIT"
                            },
                            {
                                field: "year",
                                title: "Año"
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    template += "<button class=\"btn btn-primary btn-sm m-btn m-btn--icon\" onclick=\"uit.modal.load.update(this, event, '";
                                    template += row.proto().encode();
                                    template += "')\"><span><i class=\"la la-edit\"></i><span> Editar </span></span></button> ";
                                    template += "<button class=\"btn btn-danger m-btn btn-sm m-btn--icon\" onclick =\"uit.swal.load.delete(this, event, '";
                                    template += "/admin/uits/eliminar/post".proto().parseURL();
                                    template += "', '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-trash\"></i></button>";

                                    return template;
                                }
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
        swal: {
            objects: {}
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["uit-modal-create-form"] = $("#uit-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            uit.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["uit-modal-update-form"] = $("#uit-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            uit.ajax.load.update(form, event);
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

                    private.ajax.objects["uit-ajax-create"] = $.ajax({
                        data: {
                            Value: formElements["Value"].value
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

                            uit.datatable.getObject("uit-datatable-get").reload();
                            uit.modal.getObject("uit-modal-create").modal("hide");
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
                            uit.datatable.getObject("uit-datatable-get").reload();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["uit-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Value: formElements["Value"].value,
                            Year: formElements["Year"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            uit.datatable.getObject("uit-datatable-get").reload();
                            uit.modal.getObject("uit-modal-update").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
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
            private.validate.load.create();
            private.validate.load.update();
        },
        modal: {
            load: {
                create: function (element, event) {
                    private.modal.objects["uit-modal-create"] = $("#uit-modal-create").modal("show");
                },
                update: function (element, event, data) {
                    var uitModalUpdateForm = document.getElementById("uit-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: uitModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: uitModalUpdateForm,
                        data: {
                            Id: data.id,
                            Value: data.value,
                            Year: data.year
                        }
                    });

                    private.modal.objects["uit-modal-update"] = $("#uit-modal-update").modal("show");
                }
            },
            getObject: function (key) {
                return private.modal.objects[key];
            }
        },
        swal: {
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["uit-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                uit.ajax.load.delete(data, url);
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
    uit.init();
});
