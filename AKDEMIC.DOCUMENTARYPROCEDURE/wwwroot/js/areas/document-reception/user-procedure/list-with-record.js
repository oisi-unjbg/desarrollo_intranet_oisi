
var withRecord = function () {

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
        search: {
            input: $("#search-with-record")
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
        ]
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

    var select2 = {
        init: function () {
            this.users.init();
            this.category.init();
        },
        loadTable: {
            init: function () {
                private.objects["tbl-with-record"].setDataSourceParam("userId", $("#select2-user-with-record").val());
                private.objects["tbl-with-record"].setDataSourceParam("procedureCategoryId", $("#select2-procedure-category-2").val());
                private.objects["tbl-with-record"].setDataSourceParam("procedureSubcategoryId", $("#select2-procedure-subcategory-2").val());
                private.objects["tbl-with-record"].reload();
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

                        $("#select2-user-with-record").select2({
                            placeholder: "Seleccione un Solicitante",
                            data: data,
                            allowClear: true
                        });

                        $("#select2-user-with-record").on("change", function (e) {
                            select2.loadTable.init();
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

                        $("#select2-procedure-category-2").select2({
                            placeholder: "Seleccione una categoría",
                            data: data,
                            allowClear: true
                        });

                        $("#select2-procedure-subcategory-2").select2({
                            placeholder: "Seleccione una subcategoría"
                        });

                        $("#select2-procedure-category-2").on("change", function (e) {
                            var categoryId = $("#select2-procedure-category-2").val();
                            if (categoryId) {
                                select2.subcategory.init();
                            } else {
                                $("#select2-procedure-subcategory-2").html("");
                                $("#select2-procedure-subcategory-2").select2({
                                    placeholder: "Seleccione una subcategoría"
                                });
                                select2.loadTable.init();
                            }
                        });
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
        subcategory: {
            init: function () {
                var categoryId = $("#select2-procedure-category-2").val();
                $.ajax({
                    type: "GET",
                    url: (`/admin/tramites/subcategorias/categorias/${categoryId}/get`).proto().parseURL()
                })
                    .done(function (result) {
                        var data = $.map(result, function (item) {
                            return { id: item.id, text: item.name };
                        });
                        console.log(data);
                        $("#select2-procedure-subcategory-2").html("");
                        $("#select2-procedure-subcategory-2").select2({
                            placeholder: "Seleccione una subcategoría",
                            data: data,
                            allowClear: true
                        });

                        $("#select2-procedure-subcategory-2").val(null).trigger("change");
                        select2.loadTable.init();

                        $("#select2-procedure-subcategory-2").on("change", function (e) {
                            select2.loadTable.init();
                        });
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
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
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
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

                private.objects["tbl-requirements"] = $("#tbl-requirements").mDatatable(requirementOptions.init(id));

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
            private.objects["tbl-with-record"].on("click", ".btn-create-record",
                function () {
                    var id = $(this).data("id");
                    form.load.createRecord(id);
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
        init: function () {
            select2.init();
            datatable.init();
            //validate.init();

            $(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
                private.objects["tbl-with-record"].adjustCellsWidth();
            });
        }
    };

}();

$(function () {
    withRecord.init();
});
