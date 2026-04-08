var externalProcedure = (function () {
    var hasConcept = $("#hasconcept").val();
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        private.datatable.objects["external-procedure-datatable-get"].draw();
                    });

                    private.datatable.objects["external-procedure-datatable-get"] = $("#external-procedure-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                                data["classifierId"] = $("#external-procedure-header-form .classifier-select2").val();
                                data["dependencyId"] = $("#external-procedure-header-form .dependency-select2").val();
                            },
                            url: "/admin/tramites/externos/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Trámite",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.isTransparency) {
                                        render += `<span class="m--font-bold m--font-danger">`;
                                    }

                                    render += row.name;

                                    if (row.isTransparency) {
                                        render += `</span>`;
                                    }

                                    return render;
                                }
                            },
                            {
                                data: "code",
                                name: "code",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.code != null) {
                                        render += row.code;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Código del Trámite"
                            },
                            {
                                data: "classifier",
                                name: "classifier",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.classifier != null) {
                                        render += row.classifier.name;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Clasificador"
                            },
                            {
                                data: "dependency",
                                name: "dependency",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.dependency != null) {
                                        render += row.dependency.name;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Dependencia"
                            },
                            {
                                data: "concept.amount",
                                name: "concept.amount",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    if (row.concept == null)
                                        return "S/. " + row.cost.toFixed(2);
                                    render += "S/. ";
                                    render += row.concept.amount.toFixed(2);

                                    return render;
                                },
                                title: "Costo"
                            },
                            {
                                data: "uit",
                                name: "uit",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    if (row.uitId != null) {
                                        render += (row.cost / row.uit.value).toFixed(2);
                                        render += " UITs";
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "UITs"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="externalProcedure.modal.load.detail(this, event, '${row.proto().encode()}')"><span><i class="la la-eye"></i><span> Detalle </span></span></button> 
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="externalProcedure.modal.load.update(this, event, '${row.proto().encode()}')\"><span><i class="la la-edit"></i><span> Editar </span></span></button> 
                                        <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only" onclick="externalProcedure.swal.load.delete(this, event, '${"/admin/tramites/externos/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')\"><i class=\"la la-trash\"></i></button> 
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
        select2: {
            load: {
                concept: function () {
                    var data = [];

                    $("#contepId").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);
                        var jQueryElementVal = jQueryElement.val();

                        _app.modules.select.fill({
                            data: data,
                            element: element,
                            nullable: true,
                            selectedValue: jQueryElementVal
                        });

                        jQueryElement.select2();
                    });


                    private.ajax.objects["procedure-ajax-concept"] = $("#contepId").select2({
                        ajax: {
                            delay: 1000,
                            url: "/admin/tramites/concept/get".proto().parseURL(),
                        },
                        allowClear: true,
                        dropdownParent: $("#contepId").closest(".modal-body"),
                    });

                    $("#contepId").on("change", function () {
                        externalProcedure.ajax.load.getConcept(this.value);
                    });

                },
                conceptide: function () {
                    var data = [];

                    $("#conceptide").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);
                        var jQueryElementVal = jQueryElement.val();

                        _app.modules.select.fill({
                            data: data,
                            element: element,
                            nullable: true,
                            selectedValue: jQueryElementVal
                        });

                        jQueryElement.select2();
                    });


                    private.ajax.objects["procedure-ajax-concept"] = $("#conceptide").select2({
                        ajax: {
                            delay: 1000,
                            url: "/admin/tramites/concept/get".proto().parseURL(),
                        },
                        allowClear: true,
                        dropdownParent: $("#conceptide").closest(".modal-body"),
                    });

                    $("#conceptide").on("change", function () {
                        externalProcedure.ajax.load.getConcept(this.value);
                    });

                },
                classifier: function () {
                    $("#external-procedure-header-form .classifier-select2, #external-procedure-modal-create-form .classifier-select2, #external-procedure-modal-update-form .classifier-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`classifier-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/admin/clasificadores/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#external-procedure-header-form .classifier-select2").on("change select2:select", function (e) {
                        private.datatable.objects["external-procedure-datatable-get"].draw();
                    });
                },
                dependency: function () {
                    $("#external-procedure-header-form .dependency-select2, #external-procedure-modal-create-form .dependency-select2, #external-procedure-modal-update-form .dependency-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`dependency-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/admin/dependencias/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#external-procedure-header-form .dependency-select2").on("change select2:select", function (e) {
                        private.datatable.objects["external-procedure-datatable-get"].draw();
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
                    private.validate.objects["external-procedure-modal-create-form"] = $("#external-procedure-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            externalProcedure.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["external-procedure-modal-update-form"] = $("#external-procedure-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            externalProcedure.ajax.load.update(form, event);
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

                    private.ajax.objects["external-procedure-ajax-create"] = $.ajax({
                        data: {
                            ClassifierId: formElements["ClassifierId"].value,
                            DependencyId: formElements["DependencyId"].value,
                            Code: formElements["Code"].value,
                            Comment: formElements["Comment"].value,
                            Cost: formElements["Cost"].value,
                            ConceptId: hasConcept ? formElements["ConceptId"].value : "00000000-0000-0000-0000-000000000000",
                            IsTransparency: formElements["IsTransparency"].checked,
                            Name: formElements["Name"].value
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

                            externalProcedure.datatable.getObject("external-procedure-datatable-get").draw();
                            externalProcedure.modal.getObject("external-procedure-modal-create").modal("hide");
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
                    private.ajax.objects["external-procedure-ajax-delete"] = $.ajax({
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
                            externalProcedure.datatable.getObject("external-procedure-datatable-get").draw();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["external-procedure-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            ClassifierId: formElements["ClassifierId"].value,
                            DependencyId: formElements["DependencyId"].value,
                            Code: formElements["Code"].value,
                            Comment: formElements["Comment"].value,
                            Cost: formElements["Cost"].value,
                            IsTransparency: formElements["IsTransparency"].checked,
                            ConceptId: hasConcept ? formElements["ConceptId"].value : "00000000-0000-0000-0000-000000000000",
                            Name: formElements["Name"].value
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

                            externalProcedure.datatable.getObject("external-procedure-datatable-get").draw();
                            externalProcedure.modal.getObject("external-procedure-modal-update").modal("hide");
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
                getConcept: function (element) {
                    mApp.block(".m-portlet");
                    var id = element;
                    private.ajax.objects["procedure-ajax-getConcept"] = $.ajax({
                        data: {
                            Id: element
                        },
                        type: "GET",
                        url: `/admin/tramites/externos/concepto/get/${id}`.proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".m-portlet");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $(".cost").val(data.amount);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                           // toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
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
            private.select2.load.classifier();
            private.select2.load.dependency();
            private.select2.load.concept();
            private.select2.load.conceptide();
            //private.select2.load.externalProcedureDependency();
            private.validate.load.create();
            private.validate.load.update();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    var formElement = document.getElementById("external-procedure-modal-update-form");

                    _app.modules.form.reset({
                        element: formElement
                    });

                    private.modal.objects["external-procedure-modal-create"] = $("#external-procedure-modal-create").modal("show");
                },
                detail: function (element, event, data) {
                    var formElement = document.getElementById("external-procedure-modal-detail-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: formElement
                    });

                    if (hasConcept) {
                        _app.modules.form.fill({
                            element: formElement,
                            data: {
                                Id: data.id,
                                DependencyName: data.dependency != null ? data.dependency.name : "---",
                                ClassifierName: data.classifier != null ? data.classifier.name : "---",
                                Code: data.code,
                                Comment: data.comment,
                                Cost: data.cost,
                                IsTransparency: data.isTransparency,
                                ConceptId: data.concept != null ? data.concept.description : "---",
                                Name: data.name
                            }
                        });
                    }
                    else {
                        _app.modules.form.fill({
                            element: formElement,
                            data: {
                                Id: data.id,
                                DependencyName: data.dependency != null ? data.dependency.name : "---",
                                ClassifierName: data.classifier != null ? data.classifier.name : "---",
                                Code: data.code,
                                Comment: data.comment,
                                Cost: data.cost,
                                IsTransparency: data.isTransparency,
                                Name: data.name
                            }
                        });
                    }



                    private.modal.objects["external-procedure-modal-detail"] = $("#external-procedure-modal-detail").modal("show");
                },
                update: function (element, event, data) {
                    var formElement = document.getElementById("external-procedure-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: formElement
                    });

                    _app.modules.form.fill({
                        element: formElement,
                        data: {
                            Id: data.id,
                            ClassifierId: data.classifierId,
                            DependencyId: data.dependencyId,
                            Code: data.code,
                            Comment: data.comment,
                            Cost: data.cost,
                            IsTransparency: data.isTransparency,
                            ConceptId: data.conceptId,
                            Name: data.name
                        }
                    });

                    $("#external-procedure-modal-update .dependency-select2").val(null).trigger("change");
                    $("#external-procedure-modal-update .concept-select2").val(null).trigger("change");
                    $("#external-procedure-modal-update .classifier-select2").val(null).trigger("change");

                    if (data.dependency != null) {
                        $("#external-procedure-modal-update .dependency-select2").append(new Option(data.dependency.name, data.dependencyId, true, true)).trigger("change");
                    }
                    if (data.concept != null) {
                        $("#external-procedure-modal-update .concept-select2").append(new Option(data.concept.description, data.conceptId, true, true)).trigger("change");
                    }
                    if (data.classifier != null) {
                        $("#external-procedure-modal-update .classifier-select2").append(new Option(data.classifier.name, data.classifierId, true, true)).trigger("change");
                    }

                    private.modal.objects["external-procedure-modal-update"] = $("#external-procedure-modal-update").modal("show");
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
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["external-procedure-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                externalProcedure.ajax.load.delete(data, url);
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
    externalProcedure.init();
});
