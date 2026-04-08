
var userProceduresWithoutRecord = function () {

    var private = {
        objects: {}
    };

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: ("/mesa-de-partes/usuarios/tramites/sin-expediente/get").proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "procedure.name",
                title: "Nombre del Trámite"
            },
            {
                field: "user.fullName",
                title: "Nombre del Solicitante"
            },
            {
                field: "status",
                title: "Estado",
                template: function (row) {
                    return userProcedureStatusValues[row.status];
                }
            },
            {
                field: "total",
                title: "Total",
                template: function (row) {
                    var template = "S/. ";
                    template += row.total.toFixed(2);
                    return template;
                }
            },
            {
                field: "paidAmount",
                title: "Monto Pagado",
                template: function (row) {
                    var template = "S/. ";
                    template += row.paidAmount.toFixed(2);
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
                template: function (row) {
                    return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-create-record" title="Crear Expediente">
                                <i class="flaticon-list-2"></i> Crear Expediente
                            </button>`;
                }
            }
        ],
        search: {
            input: $("#search-without-record")
        }
    };

    var requirementOptions = {
        init: function (id) {
            return {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: ("/mesa-de-partes/tramites/usuarios/requisitos/get").proto().parseURL(),
                            params: {
                                userProcedureId: id
                            }
                        }
                    }
                },
                columns: [
                    {
                        field: "name",
                        title: "Nombre del Requisito"
                    },
                    {
                        field: "options",
                        title: "Opciones",
                        sortable: false,
                        filterable: false,
                        template: function (row) {
                            var template = "";
                            template += "<span class=\"m-switch m-switch--outline m-switch--icon m-switch--primary\"><label>";
                            template += "<input type=\"checkbox\" ";

                            if (row.isInProcedure) {
                                template += "checked=\"checked\" ";
                            }
                            template += `data-id="${row.id}"`;
                            template += "id=\"chk-requirements\" name=\"chk-requirements\" onclick=\"";
                            template += "\"><span></span></label></span>";

                            return template;
                        }
                    }
                ]
            };
        }
    };
    
    var form = {
        submit: {
            createRecord: function (formElement) {
                $("#create-record-form input, select, .btn-submit").attr("disabled", true);
                mApp.block(".modal-content");

                var formElements = formElement.elements;
                var requirements = [];

                var numberOfRequirements = $("#create-record-form input:checkbox").length;
                if (numberOfRequirements > 1) {
                    $.each(formElements["chk-requirements"], function (index, item) {
                        requirements.push({
                            Id: item.getAttribute("data-id"),
                            Checked: item.checked
                        });
                    });
                } else if (numberOfRequirements === 1) {
                    requirements.push({
                        Id: formElements["chk-requirements"].getAttribute("data-id"),
                        Checked: formElements["chk-requirements"].checked
                    });
                }

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        UserProcedureId: formElements["UserProcedureId"].value,
                        RecordCode: formElements["RecordCode"].value,
                        Requirements: requirements
                    }
                })
                    .always(function () {
                        $("#create-record-form input, select, .btn-submit").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        private.objects["tbl-without-record"].reload();
                    })
                    .done(function () {
                        $("#create-record-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        var responseText = jqXHR.responseText;

                        if (responseText != "" && jqXHR.status == 400) {
                            toastr.error(responseText, _app.constants.toastr.title.error);
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
            }
        },
        load: {
            createRecord: function (id) {
                var formElements = $("#create-record-form").get(0).elements;
                formElements["UserProcedureId"].value = id;

                if (private.objects["tbl-requirements"] !== undefined) {
                    private.objects["tbl-requirements"].destroy();
                }

                private.objects["tbl-requirements"] = $("#create-record-form #tbl-requirements").mDatatable(requirementOptions.init(id));

                $("#create-record-modal").modal("show");

                $("#create-record-modal").on('shown.bs.modal', function () {
                    private.objects["tbl-requirements"].adjustCellsWidth();
                });

                $("#create-record-modal").one("hidden.bs.modal", function () {
                    private.objects["create-record-form"].resetForm();
                });
            }
        }
    };

    var validate = {
        init: function () {
            this.createRecord.init();
        },
        createRecord: {
            init: function () {
                private.objects["create-record-form"] = $("#create-record-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.createRecord(formElement);
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            private.objects["tbl-without-record"].on("click", ".btn-create-record",
                function () {
                    var id = $(this).data("id");
                    form.load.createRecord(id);
                });
        }
    };

    var datatable = {
        init: function () {
            private.objects["tbl-without-record"] = $("#tbl-without-record").mDatatable(options);
            events.init();
        }
    };

    return {
        getObject: function (key) {
            return private.objects[key];
        },
        init: function () {
            datatable.init();
            validate.init();
        }
    };

}();

var userProceduresWithRecord = function () {

    var private = {
        objects: {}
    };

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: ("/mesa-de-partes/usuarios/tramites/con-expediente/get").proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "procedure.name",
                title: "Nombre del Trámite"
            },
            {
                field: "user.fullName",
                title: "Nombre del Solicitante"
            },
            {
                field: "status",
                title: "Estado",
                template: function (row) {
                    return userProcedureStatusValues[row.status];
                }
            },
            {
                field: "total",
                title: "Total",
                template: function (row) {
                    var template = "S/. ";
                    template += row.total.toFixed(2);
                    return template;
                }
            },
            {
                field: "paidAmount",
                title: "Monto Pagado",
                template: function (row) {
                    var template = "S/. ";
                    template += row.paidAmount.toFixed(2);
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
                template: function (row) {
                    return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit-record" title="Editar Expediente">
                                <i class="flaticon-list-2"></i> Editar Expediente
                            </button>`;
                }
            }
        ],
        search: {
            input: $("#search-with-record")
        }
    };

    var requirementOptions = {
        init: function (id) {
            return {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: ("/mesa-de-partes/tramites/usuarios/requisitos/cumplidos/get").proto().parseURL(),
                            params: {
                                userProcedureId: id
                            }
                        }
                    }
                },
                columns: [
                    {
                        field: "name",
                        title: "Nombre del Requisito"
                    },
                    {
                        field: "options",
                        title: "Opciones",
                        sortable: false,
                        filterable: false,
                        template: function (row) {
                            var template = "";
                            template += "<span class=\"m-switch m-switch--outline m-switch--icon m-switch--primary\"><label>";
                            template += "<input type=\"checkbox\" ";

                            if (row.hasUserProcedureRecordRequirement) {
                                template += "checked=\"checked\" ";
                            }
                            template += `data-id="${row.id}"`;
                            template += "id=\"chk-requirements\" name=\"chk-requirements\" onclick=\"";
                            template += "\"><span></span></label></span>";

                            return template;
                        }
                    }
                ]
            };
        }
    };
    
    var form = {
        submit: {
            editRecord: function (formElement) {
                $("#edit-record-form input, select, .btn-submit").attr("disabled", true);
                mApp.block(".modal-content");

                var formElements = formElement.elements;
                var requirements = [];

                var numberOfRequirements = $("#edit-record-form input:checkbox").length;
                if (numberOfRequirements > 1) {
                    $.each(formElements["chk-requirements"], function (index, item) {
                        requirements.push({
                            Id: item.getAttribute("data-id"),
                            Checked: item.checked
                        });
                    });
                } else if (numberOfRequirements === 1) {
                    requirements.push({
                        Id: formElements["chk-requirements"].getAttribute("data-id"),
                        Checked: formElements["chk-requirements"].checked
                    });
                }

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        UserProcedureRecordId: formElements["UserProcedureRecordId"].value,
                        UserProcedureId: formElements["UserProcedureId"].value,
                        RecordCode: formElements["RecordCode"].value,
                        Requirements: requirements
                    }
                })
                    .always(function () {
                        $("#edit-record-form input, select, .btn-submit").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        private.objects["tbl-with-record"].reload();
                    })
                    .done(function () {
                        $("#edit-record-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        var responseText = jqXHR.responseText;

                        if (responseText != "" && jqXHR.status == 400) {
                            toastr.error(responseText, _app.constants.toastr.title.error);
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
            }
        },
        load: {
            editRecord: function (id) {
                $.ajax({
                        type: "GET",
                        url: (`/mesa-de-partes/usuarios/tramites/expediente/${id}/get`).proto().parseURL()
                    })
                    .always(function () {
                        //$("#create-record-form input, select, .btn-submit").attr("disabled", false);
                        //mApp.unblock(".modal-content");
                        //private.objects["tbl-without-record"].reload();
                    })
                    .done(function (result) {
                        var formElements = $("#edit-record-form").get(0).elements;
                        formElements["UserProcedureId"].value = id;
                        formElements["UserProcedureRecordId"].value = result.id;
                        formElements["RecordCode"].value = result.recordCode;
                        
                        if (private.objects["tbl-requirements"] !== undefined) {
                            private.objects["tbl-requirements"].destroy();
                        }

                        private.objects["tbl-requirements"] = $("#edit-record-form #tbl-requirements").mDatatable(requirementOptions.init(id));

                        $("#edit-record-modal").modal("show");

                        $("#edit-record-modal").on('shown.bs.modal', function () {
                            private.objects["tbl-requirements"].adjustCellsWidth();
                        });

                        $("#edit-record-modal").one("hidden.bs.modal", function () {
                            private.objects["edit-record-form"].resetForm();
                        });
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        }
    };

    var validate = {
        init: function () {
            this.editRecord.init();
        },
        editRecord: {
            init: function () {
                private.objects["edit-record-form"] = $("#edit-record-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.editRecord(formElement);
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            private.objects["tbl-with-record"].on("click", ".btn-edit-record",
                function () {
                    var id = $(this).data("id");
                    form.load.editRecord(id);
                });
        }
    };

    var datatable = {
        init: function () {
            private.objects["tbl-with-record"] = $("#tbl-with-record").mDatatable(options);
            events.init();
        }
    };

    return {
        getObject: function (key) {
            return private.objects[key];
        },
        init: function () {
            datatable.init();
            validate.init();
        }
    };

}();

var select2Fields = function () {
    
    var select2 = {
        init: function () {
            this.users.init();
            this.category.init();
        },
        loadTableUserProceduresWithoutRecord: {
            init: function () {
                userProceduresWithoutRecord.getObject("tbl-without-record").setDataSourceParam("userId", $("#select2-user-without-record").val());
                userProceduresWithoutRecord.getObject("tbl-without-record").setDataSourceParam("procedureCategoryId", $("#select2-procedure-category").val());
                userProceduresWithoutRecord.getObject("tbl-without-record").setDataSourceParam("procedureSubcategoryId", $("#select2-procedure-subcategory").val());
                userProceduresWithoutRecord.getObject("tbl-without-record").reload();
            }
        },
        loadTableUserProceduresWithRecord: {
            init: function () {
                userProceduresWithRecord.getObject("tbl-with-record").setDataSourceParam("userId", $("#select2-user-with-record").val());
                userProceduresWithRecord.getObject("tbl-with-record").setDataSourceParam("procedureCategoryId", $("#select2-procedure-category-2").val());
                userProceduresWithRecord.getObject("tbl-with-record").setDataSourceParam("procedureSubcategoryId", $("#select2-procedure-subcategory-2").val());
                userProceduresWithRecord.getObject("tbl-with-record").reload();
            }
        },
        users: {
            init: function () {
                $.ajax({
                    type: "GET",
                    url: ("/dependencia/usuarios/get").proto().parseURL()
                })
                    .done(function (result) {
                        var data = $.map(result, function (item) {
                            return { id: item.id, text: item.fullName };
                        });

                        $("#select2-user-without-record, #select2-user-with-record").select2({
                            placeholder: "Seleccione un Solicitante",
                            data: data,
                            allowClear: true
                        });

                        $("#select2-user-without-record").on("change", function (e) {
                            select2.loadTableUserProceduresWithoutRecord.init();
                        });

                        $("#select2-user-with-record").on("change", function (e) {
                            select2.loadTableUserProceduresWithRecord.init();
                        });
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
        category: {
            init: function () {
                $.ajax({
                    type: "GET",
                    url: ("/admin/tramites/categorias/get").proto().parseURL()
                })
                    .done(function (result) {
                        var data = $.map(result, function (item) {
                            return { id: item.id, text: item.name };
                        });

                        $("#select2-procedure-category, #select2-procedure-category-2").select2({
                            placeholder: "Seleccione una categoría",
                            data: data,
                            allowClear: true
                        });

                        $("#select2-procedure-subcategory, #select2-procedure-subcategory-2").select2({
                            placeholder: "Seleccione una subcategoría"
                        });

                        $("#select2-procedure-category").on("change", function (e) {
                            select2.subcategory.init("#select2-procedure-category", "#select2-procedure-subcategory",
                                select2.loadTableUserProceduresWithoutRecord.init);
                        });

                        $("#select2-procedure-category-2").on("change", function (e) {
                            select2.subcategory.init("#select2-procedure-category-2", "#select2-procedure-subcategory-2",
                                select2.loadTableUserProceduresWithRecord.init);
                        });
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
        subcategory: {
            init: function (selectCategoryElement, selectSubcategoryElement, loadTableFunction) {
                var categoryId = $(selectCategoryElement).val();
                if (categoryId) {
                    $.ajax({
                            type: "GET",
                        url: (`/admin/tramites/subcategorias/categorias/${categoryId}/get`).proto().parseURL()
                        })
                        .done(function (result) {
                            var data = $.map(result, function (item) {
                                return { id: item.id, text: item.name };
                            });
                            
                            $(selectSubcategoryElement).html("");
                            $(selectSubcategoryElement).select2({
                                placeholder: "Seleccione una subcategoría",
                                data: data,
                                allowClear: true
                            });

                            $(selectSubcategoryElement).val(null).trigger("change");
                            loadTableFunction();

                            $(selectSubcategoryElement).on("change", function (e) {
                                loadTableFunction();
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                } else {
                    $(selectSubcategoryElement).html("");
                    $(selectSubcategoryElement).select2({
                        placeholder: "Seleccione una subcategoría"
                    });
                    loadTableFunction();
                }
            }
        }
    };

    return {
        init: function () {
            select2.init();
        }
    };

}();

$(function () {
    select2Fields.init();
    userProceduresWithoutRecord.init();
    userProceduresWithRecord.init();

    $(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
        userProceduresWithoutRecord.getObject("tbl-without-record").adjustCellsWidth();
        userProceduresWithRecord.getObject("tbl-with-record").adjustCellsWidth();
    });
});
