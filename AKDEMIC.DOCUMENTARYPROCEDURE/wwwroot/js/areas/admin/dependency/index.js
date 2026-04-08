var dependency = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        private.datatable.objects["dependency-datatable-get"].draw();
                    });

                    private.datatable.objects["dependency-datatable-get"] = $("#dependency-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                                data["userId"] = $("#dependency-header-form .user-select2").val();
                            },
                            url: "/admin/dependencias/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre de la Dependencia"
                            },
                            {
                                data: "acronym",
                                name: "acronym",
                                title: "Acrónimo"
                            },
                            {
                                data: "user.fullName",
                                name: "user.fullName",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    if (row.user != null) {
                                        if (row.user.fullName != null) {
                                            render += row.user.fullName;

                                        } else {
                                            render += "---";
                                        }

                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Director"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="dependency.modal.load.detail(this, event, '${row.proto().encode()}')"><span><i class="la la-eye"></i><span> Detalle </span></span></button> 
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="dependency.modal.load.user(this, event, '${row.proto().encode()}')"><span><i class="la la-users"></i><span> Usuarios </span></span></button> 
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="dependency.modal.load.update(this, event, '${row.proto().encode()}')\"><span><i class=\"la la-edit\"></i><span> Editar </span></span></button> 
                                        <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only" onclick="dependency.swal.load.delete(this, event, '${"/admin/dependencias/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')\"><i class=\"la la-trash\"></i></button> 
                                    `;

                                    return render;
                                },
                                title: "Opciones"
                            }
                        ]
                    });
                }
            },
            userdependency: {
                get: function (dependencyId) {
                    $("#search-7").doneTyping(function () {
                        private.datatable.objects["procedure-user-datatable-get"].draw();
                    });
                    private.datatable.objects["procedure-user-datatable-get"] = $("#procedure-user-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["dependencyId"] = dependencyId;
                                data["searchValue"] = $("#search-7").val();
                            },
                            url: "/admin/dependencias/datatable/get-usuarios".proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre"
                            },
                            {
                                data: "options",
                                name: "options",
                                title: "Opciones",
                                sortable: false,
                                render: function (data, type, row, meta) {
                                    var template = "";
                                    template += "<span class=\"m-switch m-switch--outline m-switch--icon m-switch--primary\"><label>";
                                    template += "<input type=\"checkbox\" ";

                                    if (row.isDirector) {
                                        template += "checked=\"checked\" ";
                                    }

                                    template += "name=\"\" onclick=\"dependency.ajax.load.change(this, event, '";
                                    template += row.userId
                                    template += "', '";
                                    template += row.dependencyId;
                                    template += "')\"><span></span></label></span>";

                                    template += `<button style='position: fixed; margin-top: 2px;' type="button" data-userid="${row.userId}" data-dependencyid="${row.dependencyId}" class="btn btn-sm btn-danger delete"> <i class="fa fa-trash"></i> </button>`


                                    return template;
                                }
                            }
                        ]
                    });

                    private.datatable.objects["procedure-user-datatable-get"].on("click", ".delete", function () {
                        var userId = $(this).data("userid");
                        var dependencyId = $(this).data("dependencyid");
                        swal({
                            title: "¿Está seguro?",
                            text: "La información será permanentemente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    url: `/admin/dependencias/remover-usuario-dependencia`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        userId: userId,
                                        dependencyId: dependencyId
                                    },
                                    success: function () {
                                        private.datatable.objects["procedure-user-datatable-get"].draw();
                                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    },
                                    error: function (error) {
                                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                                    }
                                });
                            }
                        });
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
                dependencyUserEdit: function (id) {
                    $("#dependency-modal-update-form .dependency-useredit-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`dependency-useredit-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: `/admin/usuarios/user-dependencias/select2/get/${id}`.proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });



                },
                dependencyUser: function () {
                    $("#dependency-modal-create-form .dependency-user-select2, #dependency-modal-update-form .dependency-user-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`dependency-user-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/admin/usuarios/dependencias/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });
                },
                user: function () {
                    $("#dependency-header-form .user-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`user-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/admin/dependencias/directores/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#dependency-header-form .user-select2").on("change select2:select", function (e) {
                        private.datatable.objects["dependency-datatable-get"].draw();
                    });
                },
                dependencies: function () {
                    $("#dependency-modal-create-form .superior-dependency-select2, #dependency-modal-update-form .superior-dependency-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`superior-dependency-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/dependencia/dependencias/select2/get".proto().parseURL(),
                                data: function (params) {
                                    console.log(params);
                                    var data = {
                                        searchValue: params.term || params.q || "",
                                        query: params.q || params.term || "",
                                        type: params._type,
                                        page: params.page || 1
                                    };
                                    return data;
                                },
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });
                },
                dependencyType: function () {
                    $("#dependency-modal-create").find(".dependecy-type-select2").on("change", function () {
                        var value = $(this).val();
                        if (value == 1) {
                            $("#dependency-modal-create").find(".div-superior-dependency").removeClass("d-none");
                            $("#dependency-modal-create").find(".div-career-dependency").addClass("d-none");
                            $("#dependency-modal-create").find(".div-faculty-dependency").addClass("d-none");
                        }
                        else if (value == 2) {
                            $("#dependency-modal-create").find(".div-superior-dependency").addClass("d-none");
                            $("#dependency-modal-create").find(".div-career-dependency").addClass("d-none");
                            $("#dependency-modal-create").find(".div-faculty-dependency").removeClass("d-none");
                        }
                        else if (value == 3) {
                            $("#dependency-modal-create").find(".div-superior-dependency").addClass("d-none");
                            $("#dependency-modal-create").find(".div-career-dependency").removeClass("d-none");
                            $("#dependency-modal-create").find(".div-faculty-dependency").addClass("d-none");
                        }
                    });

                    $("#dependency-modal-update").find(".dependecy-type-select2").on("change", function () {
                        var value = $(this).val();
                        if (value == 1) {
                            $("#dependency-modal-update").find(".div-superior-dependency").removeClass("d-none");
                            $("#dependency-modal-update").find(".div-career-dependency").addClass("d-none");
                            $("#dependency-modal-update").find(".div-faculty-dependency").addClass("d-none");
                        }
                        else if (value == 2) {
                            $("#dependency-modal-update").find(".div-superior-dependency").addClass("d-none");
                            $("#dependency-modal-update").find(".div-career-dependency").addClass("d-none");
                            $("#dependency-modal-update").find(".div-faculty-dependency").removeClass("d-none");
                        }
                        else if (value == 3) {
                            $("#dependency-modal-update").find(".div-superior-dependency").addClass("d-none");
                            $("#dependency-modal-update").find(".div-career-dependency").removeClass("d-none");
                            $("#dependency-modal-update").find(".div-faculty-dependency").addClass("d-none");
                        }
                    });

                    $("#dependency-modal-create").find(".dependecy-type-select2").select2({
                        minimumResultsForSearch: -1
                    }).trigger("change");

                    $("#dependency-modal-update").find(".dependecy-type-select2").select2({
                        minimumResultsForSearch: -1
                    }).trigger("change");
                },
                faculty: function () {
                    $.ajax({
                        url: `/facultades/get`
                    })
                        .done(function (e) {
                            $("#dependency-modal-create").find(".faculty-select2").select2({
                                data: e.items,
                                placeholder: "Seleccionar facultad",
                                dropdownParent: $('#dependency-modal-create'),
                                allowClear: true
                            }).val(null).trigger("change");

                            $("#dependency-modal-update").find(".faculty-select2").select2({
                                data: e.items,
                                placeholder: "Seleccionar facultad",
                                dropdownParent: $('#dependency-modal-update'),
                                allowClear: true
                            }).val(null).trigger("change");
                        })
                },
                career: function () {
                    $.ajax({
                        url: `/carreras/get`
                    })
                        .done(function (e) {
                            $("#dependency-modal-create").find(".career-select2").select2({
                                data: e.items,
                                placeholder: "Seleccionar Escuela profesional",
                                dropdownParent: $('#dependency-modal-create'),
                                allowClear: true
                            }).val(null).trigger("change");

                            $("#dependency-modal-update").find(".career-select2").select2({
                                data: e.items,
                                placeholder: "Seleccionar Escuela profesional",
                                dropdownParent: $('#dependency-modal-update'),
                                allowClear : true
                            }).val(null).trigger("change");
                        })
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
                    private.validate.objects["dependency-modal-create-form"] = $("#dependency-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            dependency.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["dependency-modal-update-form"] = $("#dependency-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            dependency.ajax.load.update(form, event);
                        }
                    });
                }
            },
            objects: {}
        },
        other: {
            dependencyId: null
        },
    };

    var modal = {
        importFile: {
            object: $("#modal_import_excel"),
            form: {
                object: $("#form_import_Excel"),
                validateObj: null,
                validate: function () {
                    modal.importFile.form.validateObj = modal.importFile.form.object.validate({
                        rules: {
                            file: {
                                required: true
                            },
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.importFile.form.events.submit(formElement);
                        }
                    })
                },
                events: {
                    submit: function (formElement) {
                        var formData = new FormData($(formElement)[0]);
                        modal.importFile.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        $.ajax({
                            url: "/admin/dependencias/subir-excel",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                private.datatable.objects["dependency-datatable-get"].draw();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Data importada exitosamente.",
                                    confirmButtonText: "Aceptar"
                                });
                                $("#modal_import_excel").modal("hide");
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.importFile.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                },
                init: function () {
                    modal.importFile.form.validate();
                }
            },
            events: {
                show: function () {
                    $("#btn_import_excel").on("click", function () {
                        $("#modal_import_excel").modal("show");
                    })
                },
                onHidden: function () {
                    modal.importFile.object.on("hide.bs.modal", function () {
                        modal.importFile.form.validateObj.resetForm();
                        modal.importFile.form.object.find(".format_type").trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                    this.show();
                }
            },
            init: function () {
                modal.importFile.form.init();
                modal.importFile.events.init();
            }
        },
        importFileUsers: {
            object: $("#modal_import_user_excel"),
            form: {
                object: $("#form_import_user_Excel"),
                validateObj: null,
                validate: function () {
                    modal.importFileUsers.form.validateObj = modal.importFileUsers.form.object.validate({
                        rules: {
                            file: {
                                required: true
                            },
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.importFileUsers.form.events.submit(formElement);
                        }
                    })
                },
                events: {
                    submit: function (formElement) {
                        var formData = new FormData($(formElement)[0]);
                        modal.importFileUsers.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        $.ajax({
                            url: "/admin/dependencias/subir-usuarios-excel",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                private.datatable.objects["dependency-datatable-get"].draw();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Data importada exitosamente.",
                                    confirmButtonText: "Aceptar"
                                });
                                $("#modal_import_user_excel").modal("hide");
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.importFileUsers.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                },
                init: function () {
                    modal.importFileUsers.form.validate();
                }
            },
            events: {
                show: function () {
                    $("#btn_import_user_excel").on("click", function () {
                        $("#modal_import_user_excel").modal("show");
                    })
                },
                onHidden: function () {
                    modal.importFileUsers.object.on("hide.bs.modal", function () {
                        modal.importFileUsers.form.validateObj.resetForm();
                        modal.importFileUsers.form.object.find(".format_type").trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                    this.show();
                }
            },
            init: function () {
                modal.importFileUsers.form.init();
                modal.importFileUsers.events.init();
            }
        },
        init: function () {
            modal.importFile.init();
            modal.importFileUsers.init();
        }
    }


    var select = function () {
        $("#search-by-student").select2({
            width: "100%",
            placeholder: "Buscar...",
            ajax: {
                url: "/admin/dependencias/buscar".proto().parseURL(),
                dataType: "json",
                data: function (params) {
                    return {
                        term: params.term,
                        page: params.page
                    };
                },
                processResults: function (data, params) {
                    return {
                        results: data.items
                    };
                },
                cache: true
            },
            escapeMarkup: function (markup) {
                return markup;
            },
            minimumInputLength: 3,
            dropdownParent: $('#user-dependency-modal')
        });




        //$("#btn-search").on("click", function () {
        //    select.search.load();
        //});
    };

    var plusbuttom = function () {
        $("#btn-add-dependencyByUser").on('click', function (e) {
            e.preventDefault();
            if ($("#search-by-student").val() != null && $("#search-by-student").val() != undefined) {
                $.ajax({
                    type: 'POST',
                    url: '/admin/dependencias/agregar-usuario-dependencia',
                    data: {
                        userId: $("#search-by-student").val(),
                        dependencyId: $("#DependencyId_u").val()
                    },
                    beforeSend: function () {
                        $("#btn-add-dependencyByUser").addLoader();
                    },
                    success: function () {
                        private.datatable.objects["procedure-user-datatable-get"].draw();
                        $("#search-by-student").val(null).trigger("change");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#btn-add-dependencyByUser").removeLoader();
                    }
                })
            }
        });
    };

    var exportExcel = function () {
        $("#btn_export_excel").on('click', function (e) {
            e.preventDefault();
            var button = $(this)[0].node;
            $("#btn_export_excel").addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
            $.fileDownload(`/admin/dependencias/get-excel`.proto().parseURL(),
                {
                    httpMethod: 'GET',
                    data: {
                        userId: $("#UserId").val(),
                        search: $("#search").val()
                    },
                    successCallback: function () {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                }
            ).done(function () {
                console.log("entro");
            })
                .fail(function () {
                    toastr.error("Error al descargar el archivo", "Error");
                })
                .always(function () {
                    $("#btn_export_excel").removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                });
        });
    };

    var colorClasses = [
        "m-widget2__item--primary",
        "m-widget2__item--warning",
        "m-widget2__item--brand",
        "m-widget2__item--success",
        "m-widget2__item--danger",
        "m-widget2__item--info"
    ];

    var functions = {

        hierarchicalTreeBranchFiller: function (dependency, margin, dependencyId, index) {
            var html = "";
            console.log(dependency.name);

            if (index > 5) index = 0;

            if (dependency.id == dependencyId) {
                html += `<div class="m-widget2__item ${colorClasses[index]}" style="margin-left:${margin}rem;">
                                        <div class="m-widget2__checkbox">
                                            <label class="m-checkbox m-checkbox--solid m-checkbox--single m-checkbox--brand">
                                                <input type="checkbox" checked="checked" disabled>
                                                <span></span>
                                            </label>
                                        </div>
                                        <div class="m-widget2__desc align-middle">
                                            <span class="m-widget2__text">
                                               <b> ${dependency.name} </b>
                                            </span>
                                        </div>
                                    </div>`;
            }
            else
                html += `<div class="m-widget2__item ${colorClasses[index]}" style="margin-left:${margin}rem;">
                                        <div class="m-widget2__checkbox">
                                            <label class="m-checkbox m-checkbox--solid m-checkbox--single m-checkbox--brand">
                                                <input type="checkbox" disabled>
                                                <span></span>
                                            </label>
                                        </div>
                                        <div class="m-widget2__desc align-middle">
                                            <span class="m-widget2__text">
                                                ${dependency.name}
                                            </span>
                                        </div>
                                    </div>`;

            $.each(dependency.dependencies, function (i, value) {
                html += functions.hierarchicalTreeBranchFiller(value, margin + 2, dependencyId, index + 1);
            });

            return html;
        }
    };

    return {
        ajax: {
            load: {
                create: function (element, event) {
                    var formElements = element.elements;
                    var data = new FormData();

                    data.append("UserId", formElements["UserId"].value);
                    data.append("Acronym", formElements["Acronym"].value);
                    data.append("Name", formElements["Name"].value);
                    data.append("SuperiorDependencyId", formElements["SuperiorDependencyId"].value);
                    data.append("FacultyId", formElements["FacultyId"].value);
                    data.append("CareerId", formElements["CareerId"].value);
                    data.append("DependencyType", formElements["DependencyType"].value);
                    if (formElements["SignatureFile"] != null) {
                        data.append("SignatureFile", formElements["SignatureFile"].files[0]);
                    }
                    mApp.block(".modal-content");

                    private.ajax.objects["dependency-ajax-create"] = $.ajax({
                        contentType: false,
                        data: data,
                        processData: false,
                        type: element.method,
                        url: element.action                   
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            $(formElements["SignatureFile"]).parent().removeProgressBar();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            dependency.datatable.getObject("dependency-datatable-get").draw();
                            dependency.modal.getObject("dependency-modal-create").modal("hide");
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
                            dependency.datatable.getObject("dependency-datatable-get").draw();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            if (jqXHR.responseText != null) {
                                toastr.error(jqXHR.responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                            }
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;
                    var data = new FormData();

                    data.append("Id", formElements["Id"].value);
                    data.append("UserId", formElements["UserId"].value);
                    data.append("Acronym", formElements["Acronym"].value);
                    data.append("Name", formElements["Name"].value);
                    data.append("SuperiorDependencyId", formElements["SuperiorDependencyId"].value);
                    data.append("FacultyId", formElements["FacultyId"].value);
                    data.append("CareerId", formElements["CareerId"].value);
                    data.append("DependencyType", formElements["DependencyType"].value);

                    if (formElements["SignatureFile"] != null) { 
                        data.append("SignatureFile", formElements["SignatureFile"].files[0]);
                    }

                    mApp.block(".modal-content");

                    private.ajax.objects["dependency-ajax-update"] = $.ajax({
                        contentType: false,
                        data: data,
                        processData: false,
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            $(formElements["SignatureFile"]).parent().removeProgressBar();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            dependency.datatable.getObject("dependency-datatable-get").draw();
                            dependency.modal.getObject("dependency-modal-update").modal("hide");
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
                },
                change: function (element, event, userId, dependencyId) {
                    var permit = element.checked;
                    mApp.block(".modal-content");
                    private.ajax.objects["user-dependency-ajax-change"] = $.ajax({
                        data: {
                            UserId: userId,
                            DependencyId: dependencyId,
                            Check: permit
                        },
                        type: "POST",
                        url: "/admin/dependencias/change-director/post".proto().parseURL()
                    })
                        .always(function () {
                            mApp.unblock(".modal-content");
                            dependency.datatable.getObject("procedure-user-datatable-get").draw();
                            $("#add_form_msg").addClass("m--hide").hide();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            element.checked = data.isDirector;
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#add_form_msg_txt").html(e.responseText);
                            else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                            $("#add_form_msg").removeClass("m--hide").show();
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
            },
            reset: function (object) {
                object.clear();
                object.draw();
            }
        },
        file: {
            load: {
                signatureFileCreate: function (element, event) {
                    var target = event.target || window.event.srcElement;
                    var targetFiles = target.files;
                    var targetFilesLength = targetFiles.length;
                    var fileReader = new FileReader();

                    if (FileReader && targetFiles && targetFilesLength > 0) {
                        fileReader.onload = function (event) {
                            var signatureHtml = "";
                            signatureHtml += `
                                <div class="m--space-20"></div>
                                <img src="${event.target.result}" alt="Signature" height="300" width="300">
                            `;

                            document.getElementById("dependency-modal-create-signature-content").innerHTML = signatureHtml;
                        }
                        fileReader.readAsDataURL(targetFiles[0]);
                    }
                },
                signatureFileUpdate: function (element, event) {
                    var target = event.target || window.event.srcElement;
                    var targetFiles = target.files;
                    var targetFilesLength = targetFiles.length;
                    var fileReader = new FileReader();

                    if (FileReader && targetFiles && targetFilesLength > 0) {
                        fileReader.onload = function (event) {
                            var signatureHtml = "";
                            signatureHtml += `
                                <div class="m--space-20"></div>
                                <img src="${event.target.result}" alt="Signature" height="300" width="300">
                            `;

                            document.getElementById("dependency-modal-update-signature-content").innerHTML = signatureHtml;
                        }
                        fileReader.readAsDataURL(targetFiles[0]);
                    }
                }
            }
        },
        init: function () {
            $(".format_type").select2({
                minimumResultsForSearch: -1
            });

            private.datatable.load.get();
            private.select2.load.dependencyUser();
            private.select2.load.user();
            private.select2.load.dependencies();
            private.validate.load.create();
            private.validate.load.update();
            private.validate.load.update();
            private.select2.load.dependencyType();
            private.select2.load.faculty();
            private.select2.load.career();
            modal.init();
            select();
            plusbuttom();
            exportExcel();
        },
        modal: {
            load: {
                create: function (element, event) {
                    var dependencyModalCreateForm = document.getElementById("dependency-modal-create-form");
                    if (dependencyModalCreateForm["SignatureFile"] != null) {

                        dependencyModalCreateForm["SignatureFile"].value = null;
                        dependencyModalCreateForm["SignatureFile"].nextElementSibling.innerHTML = "Seleccione archivos";
                    }

                    if (document.getElementById("dependency-modal-create-signature-content") != null) {
                        document.getElementById("dependency-modal-create-signature-content").innerHTML = "";
                    }

                    private.modal.objects["dependency-modal-create"] = $("#dependency-modal-create").modal("show");

                },
                detail: function (element, event, data) {
                    var dependencyModalDetailForm = document.getElementById("dependency-modal-detail-form");
                    var signatureHtml = "";
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: dependencyModalDetailForm
                    });

                    _app.modules.form.fill({
                        element: dependencyModalDetailForm,
                        data: {
                            Id: data.id,
                            UserName: data.user != null ? data.user.fullName : "---",
                            Acronym: data.acronym,
                            Name: data.name
                        }
                    });

                    if (data.signature != null) {
                        signatureHtml += `<img src=/imagenes/"${data.signature}" alt="Signature" height="300" width="300">`;
                    } else {
                        signatureHtml += "<label>No hay una imágen disponible</label>";
                    }

                    document.getElementById("dependency-modal-detail-signature-content").innerHTML = signatureHtml;
                    private.modal.objects["dependency-modal-detail"] = $("#dependency-modal-detail").modal("show");

                    $("#hierarchical-tree-container").addClass("m--hide");

                    $.ajax({
                        url: `/admin/dependencias/${data.id}/get-jerarquia`,
                        type: "GET"
                    })
                        .done(function (result) {
                            console.log(result);
                            $("#hierarchical-tree-container").removeClass("m--hide");

                            var html = functions.hierarchicalTreeBranchFiller(result, 0, data.id, 0);
                            $("#hierarchical-tree").html(html);
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                        });
                },
                update: function (element, event, data) {
                    var dependencyModalUpdateForm = document.getElementById("dependency-modal-update-form");
                    var signatureHtml = "";
                    data = data.proto().decode();
                    console.log(data);
                    _app.modules.form.reset({
                        element: dependencyModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: dependencyModalUpdateForm,
                        data: {
                            Id: data.id,
                            UserId: data.userId,
                            Acronym: data.acronym,
                            Name: data.name,
                            SuperiorDependencyId: data.superiorDependencyId
                        }
                    });

                    $("#dependency-modal-update .dependency-useredit-select2").val(null).trigger("change");

                    $("#dependency-modal-update .superior-dependency-select2").val(null).trigger("change");

                    $("#dependency-modal-update .career-select2").val(null).trigger("change");

                    $("#dependency-modal-update .faculty-select2").val(null).trigger("change");

                    $("#dependency-modal-update .dependecy-type-select2").val(1).trigger("change");

                    if (data.user != null) {
                        $("#dependency-modal-update .dependency-useredit-select2").append(new Option(data.user.fullName, data.userId, true, true)).trigger("change");
                    }

                    if (data.superiorDependency != null) {
                        $("#dependency-modal-update .dependecy-type-select2").val(1).trigger("change");
                        $("#dependency-modal-update .superior-dependency-select2").append(new Option(data.superiorDependency.name, data.superiorDependencyId, true, true)).trigger("change");
                    }

                    if (data.careerId != null) {
                        $("#dependency-modal-update .dependecy-type-select2").val(3).trigger("change");
                        $("#dependency-modal-update .career-select2").val(data.careerId).trigger("change");
                    }

                    if (data.facultyId != null) {
                        $("#dependency-modal-update .dependecy-type-select2").val(2).trigger("change");
                        $("#dependency-modal-update .faculty-select2").val(data.facultyId).trigger("change");
                    }

                    if (data.signature != null) {
                        signatureHtml += `
                            <div class="m--space-20"></div>
                            <img src="/imagenes/${data.signature}" alt="Signature" height="300" width="300">
                        `;
                    }

                    if (document.getElementById("dependency-modal-update-signature-content") != null) {
                        document.getElementById("dependency-modal-update-signature-content").innerHTML = signatureHtml;
                    }

                    private.select2.load.dependencyUserEdit(data.id);
                    private.modal.objects["dependency-modal-update"] = $("#dependency-modal-update").modal("show");
                },
                user: function (element, event, data) {

                    data = data.proto().decode();
                    private.other.dependencyId = data.id;

                    private.datatable.userdependency.get(private.other.dependencyId);

                    $("#search-by-student").val(null).trigger("change");

                    private.modal.objects["user-dependency-modal"] = $("#user-dependency-modal").modal("show");

                    $("#DependencyId_u").val(data.id);

                    $("#user-dependency-modal").one("hidden.bs.modal",
                        function () {
                            $("#add_form_msg").addClass("m--hide").hide();
                            dependency.datatable.getObject("procedure-user-datatable-get").destroy();
                        });
                },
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

                    private.swal.objects["dependency-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                dependency.ajax.load.delete(data, url);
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

    dependency.init();
});
