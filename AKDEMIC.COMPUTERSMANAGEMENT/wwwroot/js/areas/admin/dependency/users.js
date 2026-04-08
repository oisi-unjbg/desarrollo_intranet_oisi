var users = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        private.datatable.objects["users-datatable-get"].draw();
                    });

                    private.datatable.objects["users-datatable-get"] = $("#users-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                            },
                            url: `${location.pathname}/datatable/get`,
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre"
                            },
                            {
                                data: "email",
                                name: "email",
                                title: "Correo electrónico"
                            },
                            {
                                data: "phone",
                                name: "phone",
                                title: "Nro. Teléfono"
                            },
                            //{
                            //    orderable: false,
                            //    render: function (data, type, row, meta) {
                            //        var render = `
                            //            <button class ="btn btn-primary btn-sm m-btn m-btn--icon" onclick="users.modal.load.update(this, event, '${row.proto().encode()}')\"><span><i class=\"la la-edit\"></i><span> Editar </span></span></button>
                            //            <button class ="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only" onclick="users.swal.load.delete(this, event,  '${location.pathname + "/user/delete/post"}', '${row.proto().encode()}')\"><i class=\"la la-trash\"></i></button>
                            //        `;

                            //        return render;
                            //    },
                            //    title: "Opciones"
                            //}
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
                    private.validate.objects["dependency-users-modal-create-form"] = $("#dependency-users-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            users.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["dependency-users-modal-update-form"] = $("#dependency-users-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            users.ajax.load.update(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    var events = {
        init: function () {
            $("#searchUser").doneTyping(function () {

                mApp.block("#dependency-users-modal-create-form .modal-content", { type: "loader", message: "Cargando..." });
                $("#searchUser").prop("disabled", true);

                $.ajax({
                    data: {
                        searchUser: $("#searchUser").val()
                    },
                    type: "GET",
                    url: `${location.pathname}/user/get`,
                })
                 .always(function (data, textStatus, jqXHR) {

                     //swal.close();
                 })
                 .done(function (data, textStatus, jqXHR) {
                     var formElements = $("#dependency-users-modal-create-form").get(0).elements;

                     formElements["UserId"].value = data.userId;
                     formElements["Names"].value = data.names;
                     formElements["PaternalSurname"].value = data.paternalSurname;
                     formElements["MaternalSurname"].value = data.maternalSurname;
                     formElements["IntitutionalEmail"].value = data.intitutionalEmail;
                     formElements["PersonalEmail"].value = data.personalEmail || "";
                     formElements["Phone"].value = data.phone;


                     mApp.unblock("#dependency-users-modal-create-form .modal-content");
                     //$("#searchUser").val("")
                     $("#searchUser").prop("disabled", false);
                 })
                 .fail(function (jqXHR, textStatus, errorThrown) {
                     toastr.error("No se encontró el usuario o no cumple con los requisitos.", _app.constants.toastr.title.error);
                     $("#searchUser").prop("disabled", false);
                     $("#searchUser").focus();
                 });
            });
        }
    };

    return {
        ajax: {
            load: {
                create: function (element, event) {
                    var formElements = element.elements;
                    var data = new FormData();

                    data.append("UserId", formElements["UserId"].value);
                    data.append("Names", formElements["Names"].value);
                    data.append("PaternalSurname", formElements["PaternalSurname"].value);
                    data.append("MaternalSurname", formElements["MaternalSurname"].value);
                    data.append("PersonalEmail", formElements["PersonalEmail"].value);
                    data.append("IntitutionalEmail", formElements["IntitutionalEmail"].value);
                    data.append("Phone", formElements["Phone"].value);
                    mApp.block(".modal-content");

                    private.ajax.objects["dependency-users-ajax-create"] = $.ajax({
                        contentType: false,
                        data: data,
                        processData: false,
                        type: element.method,
                        url: element.action,
                    })
                    .always(function (data, textStatus, jqXHR) {
                        mApp.unblock(".modal-content");
                    })
                    .done(function (data, textStatus, jqXHR) {
                        _app.modules.form.reset({
                            element: element
                        });

                        users.datatable.getObject("users-datatable-get").draw();
                        users.modal.getObject("dependency-users-modal-create").modal("hide");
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
                            userId: data.userId
                        },
                        type: "POST",
                        url: url
                    })
                        .always(function (data, textStatus, jqXHR) {
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            users.datatable.getObject("users-datatable-get").draw();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;
                    var data = new FormData();

                    data.append("UserId", formElements["UserId"].value);
                    data.append("Names", formElements["Names"].value);
                    data.append("PaternalSurname", formElements["PaternalSurname"].value);
                    data.append("MaternalSurname", formElements["MaternalSurname"].value);
                    data.append("PersonalEmail", formElements["PersonalEmail"].value);
                    data.append("IntitutionalEmail", formElements["IntitutionalEmail"].value);
                    data.append("Phone", formElements["Phone"].value);
                    mApp.block(".modal-content");

                    private.ajax.objects["dependency-users-ajax-update"] = $.ajax({
                        contentType: false,
                        data: data,
                        processData: false,
                        type: element.method,
                        url: element.action,
                    })
                    .always(function (data, textStatus, jqXHR) {
                        mApp.unblock(".modal-content");
                    })
                    .done(function (data, textStatus, jqXHR) {
                        _app.modules.form.reset({
                            element: element
                        });

                        users.datatable.getObject("users-datatable-get").draw();
                        users.modal.getObject("dependency-users-modal-update").modal("hide");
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
            private.validate.load.create();
            private.validate.load.update();
            private.datatable.load.get();
            events.init();
        },
        modal: {
            load: {
                create: function (element, event) {
                    var dependencyModalCreateForm = document.getElementById("dependency-users-modal-create-form");

                    _app.modules.form.reset({
                        element: dependencyModalCreateForm
                    });

                    private.modal.objects["dependency-users-modal-create"] = $("#dependency-users-modal-create").modal("show");
                },
                update: function (element, event, data) {
                    var dependencyModalUpdateForm = document.getElementById("dependency-users-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: dependencyModalUpdateForm
                    });

                    $.ajax({
                        type: "GET",
                        url: `${location.pathname}/user/${data.userId}/get`,
                    })
                     .always(function (data, textStatus, jqXHR) {

                         //swal.close();
                     })
                     .done(function (data, textStatus, jqXHR) {
                         var formElements = $("#dependency-users-modal-update-form").get(0).elements;

                         formElements["UserId"].value = data.userId;
                         formElements["Names"].value = data.names;
                         formElements["PaternalSurname"].value = data.paternalSurname;
                         formElements["MaternalSurname"].value = data.paternalSurname;
                         formElements["IntitutionalEmail"].value = data.intitutionalEmail;
                         formElements["PersonalEmail"].value = data.personalEmail || "";
                         formElements["Phone"].value = data.phone;


                         mApp.unblock("#dependency-users-modal-update-form .modal-content");
                     })
                     .fail(function (jqXHR, textStatus, errorThrown) {
                         toastr.error("No se encontró el usuario en el sistema.", _app.constants.toastr.title.error);
                     });

                    private.modal.objects["dependency-users-modal-update"] = $("#dependency-users-modal-update").modal("show");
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

                    private.swal.objects["dependency-users-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                users.ajax.load.delete(data, url);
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
    };
}());

$(function () {
    users.init();
});
