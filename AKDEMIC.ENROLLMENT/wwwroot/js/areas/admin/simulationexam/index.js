var simulationExam = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["simulation-exam-datatable-get"] = $("#simulation-exam-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/simulaciones/examenes/get".proto().parseURL(),
                                },
                            },
                        },
                        columns: [
                            {
                                field: "name",
                                title: "Nombre"
                            },
                            {
                                field: "code",
                                title: "Código del Exámen"
                            },
                            {
                                field: "faculty.name",
                                title: "Facultad"
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = `
                                        <a class="btn btn-primary btn-sm m-btn m-btn--icon" href="${"/admin/simulaciones/examenes/editar".proto().parseURL()}/${row.id}"><span><i class=\"la la-edit\"></i><span> Editar </span></span></a>
                                        <button class="btn btn-danger m-btn btn-sm m-btn--icon" onclick ="simulationExam.swal.load.delete(this, event, '${"/admin/simulaciones/examenes/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')"><i class=\"la la-trash\"></i></button>
                                    `;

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
                    private.validate.objects["simulation-exam-modal-create-form"] = $("#simulation-exam-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            simulationExam.ajax.load.create(form, event);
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

                    mApp.block(".modal-content");

                    private.ajax.objects["simulation-exam-ajax-create"] = $.ajax({
                        data: {
                            FacultyId: formElements["FacultyId"].value,
                            Name: formElements["Name"].value,
                            Code: formElements["Code"].value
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

                            //$("#simulation-exam-modal-create-form .select2-hidden-accessible").val(null).trigger("change");
                            //simulationExam.datatable.getObject("simulation-exam-datatable-get").reload();
                            //simulationExam.modal.getObject("simulation-exam-modal-create").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            window.location.href = "/admin/simulaciones/examenes/editar".proto().parseURL() + "/" + data.id;
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        });
                },
                delete: function (data, url) {
                    private.ajax.objects["simulation-exam-ajax-delete"] = $.ajax({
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
                            simulationExam.datatable.getObject("simulation-exam-datatable-get").reload();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                faculty: function () {
                    private.ajax.objects["simulation-exam-ajax-faculty"] = $.ajax({
                        type: "GET",
                        url: "/admin/facultades/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#simulation-exam-modal-create-form .faculty-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: false,
                                    selectedValue: jQueryElementVal
                                });

                                jQueryElement.select2();
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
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
            simulationExam.ajax.load.faculty();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    private.modal.objects["simulation-exam-modal-create"] = $("#simulation-exam-modal-create").modal("show");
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

                    private.swal.objects["simulation-exam-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                simulationExam.ajax.load.delete(data, url);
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
    simulationExam.init();
});
