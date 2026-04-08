var internalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        modal: {
            objects: {}
        },
        select2: {
            load: {
                documentType: function () {
                    $("#internal-procedure-modal-create-form .document-type-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`document-type-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/dependencia/documentos/tipos/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });
                }
            },
            objects: {}
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["internal-procedure-modal-create-form"] = $("#internal-procedure-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            internalProcedure.ajax.load.create(form, event);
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

                    private.ajax.objects["internal-procedure-ajax-create"] = $.ajax({
                        data: {
                            DocumentTypeId: formElements["DocumentTypeId"].value,
                            UserExternalProcedureId: formElements["UserExternalProcedureId"].value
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
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);

                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}`.proto().parseURL();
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
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.select2.load.documentType();
            private.validate.load.create();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event, data) {
                    var formElement = document.getElementById("internal-procedure-modal-create-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: formElement
                    });

                    _app.modules.form.fill({
                        element: formElement,
                        data: {
                            UserExternalProcedureId: data.id
                        }
                    });

                    private.modal.objects["internal-procedure-modal-create"] = $("#internal-procedure-modal-create").modal("show");
                }
            }
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
}());

var userExternalProcedure = (function () {
    var private = {
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        private.datatable.objects["user-external-procedure-datatable-get"].draw();
                    });

                    private.datatable.objects["user-external-procedure-datatable-get"] = $("#user-external-procedure-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                                data["externalUserId"] = $("#user-external-procedure-header-form .user-external-procedure-external-user-select2").val();
                            },
                            url: "/dependencia/tramites/externos/usuarios/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        order: [[4, "desc"]],
                        /*dom: 'Bfrtip',
                        buttons: [
                            {
                                text: 'My button',
                                action: function (e, dt, node, config) {
                                    console.log(e);
                                    console.log(dt);
                                    console.log(node);
                                    console.log(config);
                                }
                            }
                        ],*/
                        columns: [
                            {
                                data: "externalProcedure.name",
                                name: "externalProcedure.name",
                                title: "Nombre del Trámite",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.externalProcedure.isTransparency) {
                                        render += `<span class="m--font-danger">`;
                                    }

                                    render += row.externalProcedure.name;

                                    if (row.externalProcedure.isTransparency) {
                                        render += `</span>`;
                                    }

                                    return render;
                                }
                            },
                            {
                                data: "code",
                                name: "code",
                                title: "Código del Trámite"
                            },
                            {
                                data: "status",
                                name: "status",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += userExternalProcedureStatusValues[row.status];

                                    return render;
                                },
                                title: "Estado"
                            },
                            {
                                data: null,
                                title: "Archivos adjuntos",
                                render: function (row) {
                                    var render = "";

                                    if (row.userExternalProcedureRecords != null && row.userExternalProcedureRecords.length > 0) {
                                        $.each(row.userExternalProcedureRecords[0].userExternalProcedureRecordDocuments, function (i, v) {
                                            render += `- <a class='m-link' style="font-weight: bold;" href='/pdf/${v.documentUrl}' target="_blank">${v.name}</a><br>`;
                                        });
                                    }

                                    return render;
                                }
                            },
                            {
                                data: "externalUser.fullName",
                                name: "externalUser.fullName",
                                title: "Nombre del Solicitante"
                            },
                            {
                                data: "parsedCreatedAt",
                                name: "parsedCreatedAt",
                                title: "Fecha de Solicitud"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.status == userExternalProcedureStatusIndices["REQUESTED"]) {

                                        render += `
                                            <button title="Generar Trámite Interno" onclick="internalProcedure.modal.load.create(this, event, '${row.proto().encode()}')" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-file"></i></a> 
                                        `;

                                        //render += `
                                        //    <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="internalProcedure.modal.load.create(this, event, '${row.proto().encode()}')"><span><i class="la la-file"></i><span> Generar Trámite Interno </span></span></button> 
                                        //`;
                                    } else {

                                        render += `
                                            <a href="${"/dependencia/tramites/internos/usuarios".proto().parseURL()}" title="Ver Trámite Interno" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-file"></i></a> 
                                        `;

                                        //render += `
                                        //    <a href="${"/dependencia/tramites/internos/usuarios".proto().parseURL()}" class="btn btn-primary btn-sm m-btn m-btn--icon" title="Trámite Interno"><span><i class="la la-file"></i><span> Ver Trámite Interno </span></span></a> 
                                        //`;
                                    }

                                    render += `
                                            <button onclick="userExternalProcedure.details.load.redirect('${row.id}')" title="Ver detalle" class="btn btn-brand m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-eye"></i></button> 
                                        `;

                                    //render += `
                                    //        <button class="btn btn-brand btn-sm m-btn m-btn--icon" onclick="userExternalProcedure.details.load.redirect('${row.id}')"><span><i class="la la-eye"></i><span> Ver detalle </span></span></button> 
                                    //    `;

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
        select2: {
            load: {
                userExternalProcedureExternalUser: function () {
                    $("#user-external-procedure-header-form .user-external-procedure-external-user-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`user-external-procedure-external-user-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/dependencia/usuarios/externos/tramites/externos/usuarios/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#user-external-procedure-header-form .user-external-procedure-external-user-select2").on("change select2:select", function (e) {
                        private.datatable.objects["user-external-procedure-datatable-get"].draw();
                    });
                }
            },
            objects: {}
        },
        swal: {
            objects: {}
        }
    };

    return {
        details: {       
            load: {
                redirect: function (guid) {
                    window.location.href = `/dependencia/tramites/externos/usuarios/detalle/${guid}`;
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
            private.select2.load.userExternalProcedureExternalUser();
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["user-external-procedure-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userExternalProcedure.ajax.load.delete(data, url);
                            });
                        },
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                }
            }
        }
    };
}());

$(function () {
    internalProcedure.init();
    userExternalProcedure.init();
});














/*












































var activeUserExternalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["active-user-external-procedure-datatable-get"] = $("#active-user-external-procedure-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/dependencia/tramites/externos/usuarios/get".proto().parseURL()
                                }
                            }
                        },
                        columns: [
                            {
                                field: "generatedId",
                                title: "#",
                                width: 40
                            },
                            {
                                field: "externalProcedure.name",
                                title: "Nombre del Trámite"
                            },
                            {
                                field: "externalUser.fullName",
                                title: "Nombre del Solicitante"
                            },
                            {
                                field: "dependency.name",
                                title: "Nombre de la Dependencia",
                                template: function (row) {
                                    var template = "";

                                    if (row.dependency != null) {
                                        template += row.dependency.name;
                                    } else {
                                        template += "---";
                                    }

                                    return template;
                                }
                            },
                            {
                                field: "status",
                                title: "Estado",
                                template: function (row) {
                                    var template = "";
                                    template += userExternalProcedureStatusValues[row.status];

                                    return template;
                                }
                            },
                            {
                                field: "parsedCreatedAt",
                                title: "Fecha de Solicitud"
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                overflow: "visible",
                                template: function (row) {
                                    var template = "";

                                    if (row.status == userExternalProcedureStatusIndices["REQUESTED"]) {
                                        template += `
                                            <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="activeUserExternalProcedure.modal.load.assignInternalProcedure(this, event, '${row.proto().encode()}')"><span><i class="la la-file"></i><span> Generar Trámite Interno </span></span></button> 
                                        `;
                                    }

                                    if (row.status == userExternalProcedureStatusIndices["IN_PROCESS"]) {
                                        template += `
                                            <a href="${"/dependencia/tramites/internos/usuarios".proto().parseURL()}" class="btn btn-primary btn-sm m-btn m-btn--icon" title="Trámite Interno"><span><i class="la la-file"></i><span> Ver Trámites Internos </span></span></a> 
                                        `;
                                    }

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
        select2: {
            load: {
                user: function () {
                    $("#active-user-external-procedure-header-form .external-user-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var activeUserExternalProcedureDatatableGet = activeUserExternalProcedure.datatable.getObject("active-user-external-procedure-datatable-get");

                        activeUserExternalProcedureDatatableGet.setDataSourceParam("externalUserId", data.id);
                        activeUserExternalProcedureDatatableGet.load();
                    });
                }
            }
        },
        swal: {
            objects: {}
        },
        validate: {
            load: {
                accept: function () {
                    private.validate.objects["active-user-external-procedure-modal-accept-form"] = $("#active-user-external-procedure-modal-accept-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            activeUserExternalProcedure.swal.load.accept(form, event);
                        }
                    });
                },
                assignInternalProcedure: function () {
                    private.validate.objects["active-user-external-procedure-modal-assign-internal-procedure-form"] = $("#active-user-external-procedure-modal-assign-internal-procedure-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            activeUserExternalProcedure.ajax.load.assignInternalProcedure(form, event);
                        }
                    });
                },
                deny: function () {
                    private.validate.objects["active-user-external-procedure-modal-deny-form"] = $("#active-user-external-procedure-modal-deny-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            activeUserExternalProcedure.swal.load.deny(form, event);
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
                accept: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["active-user-external-procedure-ajax-accept"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            activeUserExternalProcedure.datatable.getObject("active-user-external-procedure-datatable-get").reload();
                            historicUserExternalProcedure.datatable.getObject("historic-user-external-procedure-datatable-get").reload();
                            activeUserExternalProcedure.modal.getObject("active-user-external-procedure-modal-accept").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                assignInternalProcedure: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["active-user-external-procedure-ajax-assign-internal-procedure"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            "InternalProcedureViewModel.DependencyId": formElements["InternalProcedureViewModel.DependencyId"].value,
                            "InternalProcedureViewModel.DocumentTypeId": formElements["InternalProcedureViewModel.DocumentTypeId"].value,
                            "InternalProcedureViewModel.Subject": formElements["InternalProcedureViewModel.Subject"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}`.proto().parseURL();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                deny: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["active-user-external-procedure-ajax-deny"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            activeUserExternalProcedure.datatable.getObject("active-user-external-procedure-datatable-get").reload();
                            historicUserExternalProcedure.datatable.getObject("historic-user-external-procedure-datatable-get").reload();
                            activeUserExternalProcedure.modal.getObject("active-user-external-procedure-modal-deny").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                documentType: function () {
                    private.ajax.objects["active-user-external-procedure-ajax-document-type"] = $.ajax({
                        type: "GET",
                        url: "/dependencia/documentos/tipos/select2/2/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#active-user-external-procedure-modal-assign-internal-procedure-form .document-type-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                externalUser: function () {
                    var userSelect2 = $("active-user-external-procedure-header-form .user-select2, #historic-user-external-procedure-header-form .user-select2");

                    userSelect2.proto().htmlElement(function (element) {
                        _app.modules.select.fill({
                            element: element,
                            nullable: true
                        });
                    });

                    userSelect2.select2();

                    private.ajax.objects["active-user-external-procedure-ajax-external-user"] = $.ajax({
                        type: "GET",
                        url: "/dependencia/usuarios/externos/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#active-user-external-procedure-header-form .external-user-select2, #historic-user-external-procedure-header-form .external-user-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    name: "fullName",
                                    nullable: true
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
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
            private.select2.load.user();
            private.validate.load.accept();
            private.validate.load.assignInternalProcedure();
            private.validate.load.deny();
            activeUserExternalProcedure.ajax.load.documentType();
            activeUserExternalProcedure.ajax.load.externalUser();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                accept: function (element, event, data) {
                    var activeUserExternalProcedureModalAcceptForm = document.getElementById("active-user-external-procedure-modal-accept-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: activeUserExternalProcedureModalAcceptForm
                    });

                    _app.modules.form.fill({
                        element: activeUserExternalProcedureModalAcceptForm,
                        data: {
                            Id: data.id,
                            ExternalProcedureName: data.externalProcedure.name
                        }
                    });

                    private.modal.objects["active-user-external-procedure-modal-accept"] = $("#active-user-external-procedure-modal-accept").modal("show");
                },
                assignInternalProcedure: function (element, event, data) {
                    var activeUserExternalProcedureModalAssignInternalProcedureForm = document.getElementById("active-user-external-procedure-modal-assign-internal-procedure-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: activeUserExternalProcedureModalAssignInternalProcedureForm
                    });

                    _app.modules.form.fill({
                        element: activeUserExternalProcedureModalAssignInternalProcedureForm,
                        data: {
                            Id: data.id,
                            "InternalProcedureViewModel.DependencyId": data.dependencyId,
                            "InternalProcedureViewModel.Subject": data.externalProcedure.name
                        }
                    });

                    private.modal.objects["active-user-external-procedure-modal-assign-internal-procedure"] = $("#active-user-external-procedure-modal-assign-internal-procedure").modal("show");
                },
                deny: function (element, event, data) {
                    var activeUserExternalProcedureModalDenyForm = document.getElementById("active-user-external-procedure-modal-deny-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: activeUserExternalProcedureModalDenyForm
                    });

                    _app.modules.form.fill({
                        element: activeUserExternalProcedureModalDenyForm,
                        data: {
                            Id: data.id,
                            ExternalProcedureName: data.externalProcedure.name
                        }
                    });

                    private.modal.objects["active-user-external-procedure-modal-deny"] = $("#active-user-external-procedure-modal-deny").modal("show");
                },
                observation: function (element, event, data) {
                    var observationTemplate = "";
                    data = data.proto().decode();

                    observationTemplate += `
                        <p>${data.observation != null ? data.observation : "No hay datos disponibles."}</p>
                    `;

                    document.getElementById("active-user-external-procedure-modal-observation-content").innerHTML = observationTemplate;
                    private.modal.objects["active-user-external-procedure-modal-observation"] = $("#active-user-external-procedure-modal-observation").modal("show");
                }
            }
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                accept: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["active-user-external-procedure-swal-accept"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                activeUserExternalProcedure.ajax.load.accept(element, event);
                            });
                        },
                        title: `¿Desea finalizar y aceptar el trámite "${formElements["ExternalProcedureName"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                },
                deny: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["active-user-external-procedure-swal-deny"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                activeUserExternalProcedure.ajax.load.deny(element, event);
                            });
                        },
                        title: `¿Desea finalizar y denegar el trámite "${formElements["ExternalProcedureName"].value}?"`,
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
})();

var historicUserExternalProcedure = (function () {
    var private = {
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["historic-user-external-procedure-datatable-get"] = $("#historic-user-external-procedure-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/dependencia/tramites/externos/usuarios/historicos/get".proto().parseURL()
                                }
                            }
                        },
                        columns: [
                            {
                                field: "generatedId",
                                title: "#",
                                width: 40
                            },
                            {
                                field: "externalProcedure.name",
                                title: "Nombre del Trámite"
                            },
                            {
                                field: "externalUser.fullName",
                                title: "Nombre del Solicitante"
                            },
                            {
                                field: "dependency.name",
                                title: "Nombre de la Dependencia",
                                template: function (row) {
                                    var template = "";

                                    if (row.dependency != null) {
                                        template += row.dependency.name;
                                    } else {
                                        template += "---";
                                    }

                                    return template;
                                }
                            },
                            {
                                field: "status",
                                title: "Estado",
                                template: function (row) {
                                    var template = "";
                                    template += userExternalProcedureStatusValues[row.status];

                                    return template;
                                }
                            },
                            {
                                field: "parsedCreatedAt",
                                title: "Fecha de Solicitud"
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                overflow: "visible",
                                template: function (row) {
                                    var template = "";
                                    template += `
                                        <button class="btn btn-primary m-btn m-btn--icon btn-sm" onclick="historicUserExternalProcedure.modal.load.observation(this, event, '${row.proto().encode()}')"><span><i class="la la-comment"></i><span> Observación </span></span></button> 
                                    `;

                                    return template;
                                }
                            }
                        ],
                        search: {
                            input: $("#search-2")
                        }
                    });
                }
            },
            objects: {}
        },
        modal: {
            objects: {}
        },
        select2: {
            load: {
                user: function () {
                    $("#historic-user-external-procedure-header-form .external-user-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var historicUserExternalProcedureDatatableGet = historicUserExternalProcedure.datatable.getObject("historic-user-external-procedure-datatable-get");

                        historicUserExternalProcedureDatatableGet.setDataSourceParam("externalUserId", data.id);
                        historicUserExternalProcedureDatatableGet.load();
                    });
                }
            }
        },
        swal: {
            objects: {}
        }
    };

    return {
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            private.select2.load.user();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                observation: function (element, event, data) {
                    var observationTemplate = "";
                    data = data.proto().decode();

                    observationTemplate += `
                        <p>${data.observation != null ? data.observation : "No hay datos disponibles."}</p>
                    `;

                    document.getElementById("historic-user-external-procedure-modal-observation-content").innerHTML = observationTemplate;
                    private.modal.objects["historic-user-external-procedure-modal-observation"] = $("#historic-user-external-procedure-modal-observation").modal("show");
                }
            }
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        }
    }
})();

$(function () {
    activeUserExternalProcedure.init();
});
*/