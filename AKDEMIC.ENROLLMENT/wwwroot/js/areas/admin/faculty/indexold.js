var faculty = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["faculty-datatable-get"] = $("#faculty-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/facultades/get".proto().parseURL(),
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
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    template += "<button class=\"btn btn-primary btn-sm m-btn m-btn--icon\" onclick=\"faculty.modal.load.update(this, event, '";
                                    template += row.proto().encode();
                                    template += "')\"><span><i class=\"la la-edit\"></i><span> Editar </span></span></button> ";
                                    template += "<button class=\"btn btn-danger m-btn btn-sm m-btn--icon\" onclick =\"faculty.swal.load.delete(this, event, '";
                                    template += "/admin/facultades/eliminar/post".proto().parseURL();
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
                    private.validate.objects["faculty-modal-create-form"] = $("#faculty-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            faculty.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["faculty-modal-update-form"] = $("#faculty-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            faculty.ajax.load.update(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                create: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content")

                    private.ajax.objects["faculty-ajax-create"] = $.ajax({
                        data: {
                            Name: formElements["Name"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            faculty.datatable.getObject("faculty-datatable-get").reload();
                            faculty.modal.getObject("faculty-modal-create").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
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
                            faculty.datatable.getObject("faculty-datatable-get").reload();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["faculty-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Name: formElements["Name"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            faculty.datatable.getObject("faculty-datatable-get").reload();
                            faculty.modal.getObject("faculty-modal-update").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                        });
                }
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
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    var facultyModalCreateForm = document.getElementById("faculty-modal-create-form");

                    _app.modules.form.reset({
                        element: facultyModalCreateForm
                    });

                    private.modal.objects["faculty-modal-create"] = $("#faculty-modal-create").modal("show");
                },
                update: function (element, event, data) {
                    var facultyModalUpdateForm = document.getElementById("faculty-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: facultyModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: facultyModalUpdateForm,
                        data: {
                            Id: data.id,
                            Name: data.name
                        }
                    });

                    private.modal.objects["faculty-modal-update"] = $("#faculty-modal-update").modal("show");
                }
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["faculty-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                faculty.ajax.load.delete(data, url);
                            });
                        },
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                }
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
    faculty.init();
});
