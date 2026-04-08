var procedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        procedure.datatable.getObject("procedure-datatable-get").draw();
                    });

                    private.datatable.objects["procedure-datatable-get"] = $("#procedure-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val().toUpperCase();
                                data["procedureCategoryId"] = $("#procedure-header-form .procedure-category-select2").val();
                                data["procedureSubcategoryId"] = $("#procedure-header-form .procedure-subcategory-select2").val();
                            },
                            url: "/admin/tramites/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        searching: false,
                        dom: 'Bfrtip',
                        buttons: [
                            {
                                text: "Excel",
                                action: function () {
                                    var url = `/admin/tramites/get-excel`.proto().parseURL();
                                    window.open(url, "_blank");
                                }
                            }
                        ],
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Trámite",
                                width: 300
                            },
                            {
                                data: "procedureCategory.name",
                                name: "procedureCategory.name",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.procedureCategory != null) {
                                        render += row.procedureCategory.name;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Categoría del Trámite"
                            },
                            {
                                data: "procedureSubcategory.name",
                                name: "procedureSubcategory.name",
                                render: function (data, type, row, meta) {
                                    var render = "";

                                    if (row.procedureSubcategory != null) {
                                        render += row.procedureSubcategory.name;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Subcategoría del Trámite"
                            },
                            {
                                data: "duration",
                                name: "duration",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += row.duration;
                                    render += row.duration !== 1 ? " días" : " día";

                                    return render;
                                },
                                title: "Duración"
                            },
                            {
                                data: "score",
                                name: "score",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    render += procedureScores[row.score];

                                    return render;
                                },
                                title: "Calificación"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <a class="btn btn-primary btn-sm m-btn m-btn--icon" href="${"/admin/tramites/editar".proto().parseURL()}/${row.id}"><span><i class="la la-edit"></i><span> Editar </span></span></a> 
                                        <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only" onclick="procedure.swal.load.delete(this, event, '${"/admin/tramites/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')\"><i class=\"la la-trash\"></i></button> 
                                    `;

                                    return render;
                                },
                                title: "Opciones"
                            }
                        ],
                        search: {
                            input: $("#search-5")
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
                procedureCategory: function () {
                    $("#procedure-header-form .procedure-category-select2, #procedure-modal-create-form .procedure-category-select2, #procedure-modal-update-form .procedure-category-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`procedure-category-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/admin/tramites/categorias/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#procedure-header-form .procedure-category-select2").on("change select2:select", function (e) {
                        var procedureCategoryId = $(e.target).val();

                        private.select2.load.procedureSubcategory(0, procedureCategoryId);
                        procedure.datatable.getObject("procedure-datatable-get").draw();
                    });

                    $("#procedure-modal-create-form .procedure-category-select2").on("change select2:select", function (e) {
                        var procedureCategoryId = $(e.target).val();

                        private.select2.load.procedureSubcategory(1, procedureCategoryId);
                    });

                    $("#procedure-modal-update-form .procedure-category-select2").on("change select2:select", function (e) {
                        var procedureCategoryId = $(e.target).val();

                        private.select2.load.procedureSubcategory(2, procedureCategoryId);
                    });
                },
                procedureSubcategory: function (index, procedureCategoryId) {
                    var jQueryElement = $("#procedure-header-form .procedure-subcategory-select2, #procedure-modal-create-form .procedure-subcategory-select2, #procedure-modal-update-form .procedure-subcategory-select2");

                    if (index != null) {
                        jQueryElement = jQueryElement.eq(index);
                    }

                    jQueryElement.val(null).trigger("change");
                    jQueryElement.each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`procedure-subcategory-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: `/admin/tramites/subcategorias/tramites/categorias/${procedureCategoryId}/select2/get`.proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#procedure-header-form .procedure-subcategory-select2").on("change select2:select", function (e) {
                        procedure.datatable.getObject("procedure-datatable-get").draw();
                    });
                },
                score: function () {
                    var data = [];

                    for (var key in procedureScores) {
                        var value = procedureScores[key];

                        data.push({
                            id: key,
                            text: value
                        });
                    }

                    $("#procedure-modal-create-form .score-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`score-select2-${index}`] = jQueryElement.select2({
                            allowClear: true,
                            data: data,
                            dropdownParent: dropdownParent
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
                    private.validate.objects["procedure-modal-create-form"] = $("#procedure-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedure.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["procedure-modal-update-form"] = $("#procedure-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedure.ajax.load.update(form, event);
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

                    private.ajax.objects["procedure-ajax-create"] = $.ajax({
                        data: {
                            Name: formElements["Name"].value,
                            ProcedureCategoryId: formElements["ProcedureCategoryId"].value,
                            ProcedureSubcategoryId: formElements["ProcedureSubcategoryId"].value,
                            Duration: formElements["Duration"].value,
                            Score: formElements["Score"].value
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

                            window.location.href = "/admin/tramites/editar".proto().parseURL() + "/" + data.id;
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
                    private.ajax.objects["procedure-ajax-delete"] = $.ajax({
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
                            procedure.datatable.getObject("procedure-datatable-get").draw();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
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
            private.select2.load.procedureCategory();
            private.select2.load.procedureSubcategory();
            private.select2.load.score();
            private.validate.load.create();
            private.validate.load.update();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    private.modal.objects["procedure-modal-create"] = $("#procedure-modal-create").modal("show");
                }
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

                    private.swal.objects["procedure-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                procedure.ajax.load.delete(data, url);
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

var procedureCategory = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search-2").doneTyping(function () {
                        procedureCategory.datatable.getObject("procedure-category-datatable-get").draw();
                    });

                    private.datatable.objects["procedure-category-datatable-get"] = $("#procedure-category-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search-2").val();
                            },
                            url: "/admin/tramites/categorias/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Trámite"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="procedureCategory.modal.load.update(this, event, '${row.proto().encode()}')"><span><i class="la la-edit"></i><span> Editar </span></span></button> 
                                        <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only" onclick="procedureCategory.swal.load.delete(this, event, '${"/admin/tramites/categorias/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')\"><i class=\"la la-trash\"></i></button> 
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
        swal: {
            objects: {}
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["procedure-category-modal-create-form"] = $("#procedure-category-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureCategory.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["procedure-category-modal-update-form"] = $("#procedure-category-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureCategory.ajax.load.update(form, event);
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

                    private.ajax.objects["procedure-category-ajax-create"] = $.ajax({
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
                            _app.modules.form.reset({
                                element: element
                            });

                            $(".procedure-category-select2").val(null).trigger("change");
                            procedure.datatable.getObject("procedure-datatable-get").draw();
                            procedureCategory.datatable.getObject("procedure-category-datatable-get").draw();
                            procedureCategory.modal.getObject("procedure-category-modal-create").modal("hide");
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
                    private.ajax.objects["procedure-category-ajax-delete"] = $.ajax({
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
                            procedureCategory.datatable.getObject("procedure-category-datatable-get").draw();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["procedure-category-ajax-update"] = $.ajax({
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
                            _app.modules.form.reset({
                                element: element
                            });

                            $(".procedure-category-select2").val(null).trigger("change");
                            procedure.datatable.getObject("procedure-datatable-get").draw();
                            procedureCategory.datatable.getObject("procedure-category-datatable-get").draw();
                            procedureCategory.modal.getObject("procedure-category-modal-update").modal("hide");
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
            private.validate.load.create();
            private.validate.load.update();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    private.modal.objects["procedure-category-modal-create"] = $("#procedure-category-modal-create").modal("show");
                },
                update: function (element, event, data) {
                    var procedureCategoryModalUpdateForm = document.getElementById("procedure-category-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: procedureCategoryModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: procedureCategoryModalUpdateForm,
                        data: {
                            Id: data.id,
                            Name: data.name
                        }
                    });

                    private.modal.objects["procedure-category-modal-update"] = $("#procedure-category-modal-update").modal("show");
                }
            }
        },
        swal: {
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["procedure-category-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                procedureCategory.ajax.load.delete(data, url);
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

var procedureSubcategory = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search-3").doneTyping(function () {
                        procedureSubcategory.datatable.getObject("procedure-subcategory-datatable-get").draw();
                    });

                    private.datatable.objects["procedure-subcategory-datatable-get"] = $("#procedure-subcategory-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search-3").val();
                                data["procedureCategoryId"] = $("#procedure-subcategory-header-form .procedure-category-select2").val();
                            },
                            url: "/admin/tramites/subcategorias/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Trámite"
                            },
                            {
                                data: "procedureCategory.name",
                                name: "procedureCategory.name",
                                title: "Categoría"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <button class="btn btn-primary btn-sm m-btn m-btn--icon" onclick="procedureSubcategory.modal.load.update(this, event, '${row.proto().encode()}')"><span><i class="la la-edit"></i><span> Editar </span></span></button> 
                                        <button class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only" onclick="procedureSubcategory.swal.load.delete(this, event, '${"/admin/tramites/subcategorias/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')\"><i class=\"la la-trash\"></i></button> 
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
                procedureCategory: function () {
                    $("#procedure-subcategory-header-form .procedure-category-select2, #procedure-subcategory-modal-create-form .procedure-category-select2, #procedure-subcategory-modal-update-form .procedure-category-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`procedure-category-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/admin/tramites/categorias/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#procedure-subcategory-header-form .procedure-category-select2").on("change select2:select", function (e) {
                        procedureSubcategory.datatable.getObject("procedure-subcategory-datatable-get").draw();
                    });
                },
            },
            objects: {}
        },
        swal: {
            objects: {}
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["procedure-subcategory-modal-create-form"] = $("#procedure-subcategory-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureSubcategory.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["procedure-subcategory-modal-update-form"] = $("#procedure-subcategory-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureSubcategory.ajax.load.update(form, event);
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

                    private.ajax.objects["procedure-subcategory-ajax-create"] = $.ajax({
                        data: {
                            ProcedureCategoryId: formElements["ProcedureCategoryId"].value,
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

                            $(".procedure-subcategory-select2").val(null).trigger("change");
                            procedure.datatable.getObject("procedure-datatable-get").draw();
                            procedureCategory.datatable.getObject("procedure-category-datatable-get").draw();
                            procedureSubcategory.datatable.getObject("procedure-subcategory-datatable-get").draw();
                            procedureSubcategory.modal.getObject("procedure-subcategory-modal-create").modal("hide");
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
                    private.ajax.objects["procedure-subcategory-ajax-delete"] = $.ajax({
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
                            procedureSubcategory.datatable.getObject("procedure-subcategory-datatable-get").draw();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["procedure-subcategory-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            ProcedureCategoryId: formElements["ProcedureCategoryId"].value,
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

                            $(".procedure-subcategory-select2").val(null).trigger("change");
                            procedure.datatable.getObject("procedure-datatable-get").draw();
                            procedureCategory.datatable.getObject("procedure-category-datatable-get").draw();
                            procedureSubcategory.datatable.getObject("procedure-subcategory-datatable-get").draw();
                            procedureSubcategory.modal.getObject("procedure-subcategory-modal-update").modal("hide");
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
            private.select2.load.procedureCategory();
            private.validate.load.create();
            private.validate.load.update();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    private.modal.objects["procedure-subcategory-modal-create"] = $("#procedure-subcategory-modal-create").modal("show");
                },
                update: function (element, event, data) {
                    var procedureSubcategoryModalUpdateForm = document.getElementById("procedure-subcategory-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: procedureSubcategoryModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: procedureSubcategoryModalUpdateForm,
                        data: {
                            Id: data.id,
                            ProcedureCategoryId: data.procedureCategoryId,
                            Name: data.name
                        }
                    });

                    $("#procedure-subcategory-modal-update .procedure-category-select2").val(null).trigger("change");

                    if (data.procedureCategory != null) {
                        $("#procedure-subcategory-modal-update .procedure-category-select2").append(new Option(data.procedureCategory.name, data.procedureCategoryId, true, true)).trigger("change");
                    }

                    private.modal.objects["procedure-subcategory-modal-update"] = $("#procedure-subcategory-modal-update").modal("show");
                }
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

                    private.swal.objects["procedure-subcategory-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                procedureSubcategory.ajax.load.delete(data, url);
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
    procedure.init();
    procedureCategory.init();
    procedureSubcategory.init();
});
