var RequirementAdd = function () {

    var validate = {
        add: function () {
            $("#add-form").validate({
                rules: {
                    'Folio': {
                        number: true
                    }
                },
                submitHandler: function (form) {
                    var itemAdded = [];
                    var insertItems = [];


                    var filesAdded = [];
                    var insertFiles = [];
                    $(form).find('button[type=submit]').addLoader();
                    mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
                    var formData = new FormData($(form).get(0));


                    filesAdded = filesTable.arrayData();
                    itemAdded = catalogTable.arrayData();

                    for (var j = 0; j < filesAdded.length; j++) {
                        insertFiles.push({
                            file: filesAdded[j].file, name: filesAdded[j].name

                        });
                        formData.append("DocumentFiles", insertFiles[j].file);
                    }


                    for (var i = 0; i < itemAdded.length; i++) {
                        insertItems.push({
                            CatalogItemId: itemAdded[i].id,
                            CatalogGoalSecFunctionId: itemAdded[i].idGoal,
                            Values: itemAdded[i].value,
                            Quantity: itemAdded[i].quantity,
                            Total: itemAdded[i].total,
                            CommentItem: itemAdded[i].comment,
                            Classifier: itemAdded[i].classifiersec,
                            Activity: itemAdded[i].activitysec
                        });
                        formData.append("CatalogItemId", insertItems[i].CatalogItemId);
                        formData.append("CatalogGoalSecFunctionId", insertItems[i].CatalogGoalSecFunctionId);
                        formData.append("Values", insertItems[i].Values);
                        formData.append("Quantity", insertItems[i].Quantity);
                        formData.append("Total", insertItems[i].Total);
                        formData.append("CommentItem", insertItems[i].CommentItem);
                        formData.append("Classifier", insertItems[i].Classifier);
                        formData.append("Activity", insertItems[i].Activity);
                    }

                    $.ajax({
                        type: "POST",
                        url: `/listado-de-requerimientos-de-usuario/agregar-requerimiento`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function () {
                            window.location.href = `/listado-de-requerimientos-de-usuario`.proto().parseURL();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            mApp.unblock(".m-portlet", { type: "loader", message: "Cargando..." });
                            $(form).find('button[type=submit]').removeLoader();

                        }
                    });

                }
            });

        }

    };


    var selectUserDependencies = function () {
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-dependencias-por-usuario`.proto().parseURL()
        }).done(function (data) {
            $("#upDependencyId").select2({
                data: data
            });
        });
    }


    return {
        init: function () {
            validate.add();
            selectUserDependencies();
        }
    };
}();

var catalogTable = function () {

    var itemId = null;
    var private = {
        objects: {}
    };

    var select = {
        init: function () {
            this.secFunction.init();
            this.classifier.init();
            this.activity.init();
            this.typeRequirement.init();
        },
        secFunction: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: "/listado-de-requerimientos-de-usuario/meta/sec-function".proto().parseURL()
                }).done(function (result) {
                    $("#secFunction").select2({
                        data: result,
                        dropdownParent: $("#secFunction").closest(".modal-body")
                    });
                    $("#secFunction").on("change", function () {
                        let id = $(this).attr("id");
                        select.program.init(this.value);
                    }).trigger("change");

                    $("#edit_secFunction").select2({
                        data: result,
                        dropdownParent: $("#edit_secFunction").closest(".modal-body")
                    });
                    $("#edit_secFunction").on("change", function () {
                        let id = $(this).attr("id");
                        select.program.init(this.value);
                    }).trigger("change");
                });
            }
        },
        typeRequirement: {
            init: function () {
                $("#typeReq").select2({
                });
                $("#typeReq").on("change", function () {
                    datatableitem.items.object.ajax.reload();
                }).trigger("change");
            }
        },
        program: {
            init: function (value) {
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/meta/${value}/get`.proto().parseURL()
                }).done(function (result) {
                    //$("#secFunction").val(result.secFunction);
                    $("#program").val(result.program);
                    $("#prodPry").val(result.prodPry);
                    $("#actWork").val(result.actWork);
                    $("#function").val(result.function);
                    $("#divisionFunc").val(result.divisionFunc);
                    $("#description").val(result.description);

                    $("#edit_program").val(result.program);
                    $("#edit_prodPry").val(result.prodPry);
                    $("#edit_actWork").val(result.actWork);
                    $("#edit_function").val(result.function);
                    $("#edit_divisionFunc").val(result.divisionFunc);
                    $("#edit_description").val(result.description);
                });
            }
        },
        programDetail: {
            init: function (value) {
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/meta/${value}/get`.proto().parseURL()
                }).done(function (result) {
                    $("#secFunction").val(value).trigger("change");
                    $("#program").val(result.program);
                    $("#prodPry").val(result.prodPry);
                    $("#actWork").val(result.actWork);
                    $("#function").val(result.function);
                    $("#divisionFunc").val(result.divisionFunc);
                    $("#description").val(result.description);
                });
            }
        },
        programEdit: {
            init: function (value) {
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/meta/${value}/get`.proto().parseURL()
                }).done(function (result) {
                    $("#edit_secFunction").val(value).trigger("change");
                    $("#edit_program").val(result.program);
                    $("#edit_prodPry").val(result.prodPry);
                    $("#edit_actWork").val(result.actWork);
                    $("#edit_function").val(result.function);
                    $("#edit_divisionFunc").val(result.divisionFunc);
                    $("#edit_description").val(result.description);
                });
            }
        },
        classifier: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: "/listado-de-requerimientos-de-usuario/clasificador/get".proto().parseURL()
                }).done(function (result) {
                    $("#classifierSelect").select2({
                        data: result.items,
                        dropdownParent: $("#classifierSelect").closest(".modal-body")
                    });
                    $("#classifierSelect").on("change", function () {
                    }).trigger("change");

                    $("#edit_classifierSelect").select2({
                        data: result.items,
                        dropdownParent: $("#edit_classifierSelect").closest(".modal-body")
                    });
                    $("#edit_classifierSelect").on("change", function () {
                    }).trigger("change");
                });
            }
        },
        activity: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: "/listado-de-requerimientos-de-usuario/actividades/get".proto().parseURL()
                }).done(function (result) {
                    $("#activitySelect").select2({
                        data: result.items,
                        dropdownParent: $("#activitySelect").closest(".modal-body")
                    });
                    $("#activitySelect").on("change", function () {
                    }).trigger("change");

                    $("#edit_activitySelect").select2({
                        data: result.items,
                        dropdownParent: $("#edit_activitySelect").closest(".modal-body")
                    });
                    $("#edit_activitySelect").on("change", function () {
                    }).trigger("change");
                });
            }
        }
    }

    var options = {
        serverSide: false,
        processing: false,
        lengthChange: false,
        lengthMenu: [5],
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        data: private.objects["lst-items"],
        columns: [
            {
                data: "code"
            },
            {
                data: "descriptionItem"
            },
            {
                data: "unitMeasurement"
            },
            {
                data: null,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.type == 1)
                        tmp += "BIENES";
                    if (row.type == 2)
                        tmp += "SERVICIOS";

                    return tmp;
                }
            },
            {
                data: "value"
            },
            {
                data: "quantity"
            },
            {
                data: "total"
            },
            {
                data: null,
                render: function (result, type, full, meta) {
                    return `<div class="table-options-section">
                                <button data-id="${result.id}" data-row="${meta.row}" type="button" class ="btn btn-info btn-sm m-btn m-btn--icon btn-comment" title="Comment"><i class ="la la-comment"></i></button>
                                <button data-id="${result.id}" data-row="${meta.row}" type="button" data-idGoal="${result.idGoal}" data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><i class ="la la-eye"></i></button>
                                <button data-id="${result.id}" type="button" data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class ="la la-trash"></i></button>
                        </div>`;
                }
            }
        ]
    };

    var datatableitem = {
        items: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                scrollX: true,
                url: "/catalogo-items/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.type = $("#typeReq").val();
                    data.searchCode = $("#search-item-goal-code").val().toUpperCase();
                    data.searchName = $("#search-item-goal-name").val().toUpperCase();
                },
                pageLength: 10,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: "description"
                    },
                    {
                        title: "Unidad de Medida",
                        data: "unitMeasurement"
                    },
                    {
                        title: "Precio U.",
                        data: null,
                        render: function (data, type, row) {
                            return `<input type="number" class="form-control m-input value-it" min="1" value="1">`
                        }
                    },
                    {
                        title: "Cantidad",
                        data: null,
                        render: function (data, type, row) {
                            return `<input type="number" class="form-control m-input quantity-it" min="1" value="1">`
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, full, meta) {
                            return '<button data-id="' + data.id + '" type="button" data-row="' + meta.row + '" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only plus" title="Plus"><i class="la la-plus"></i></button>';


                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#tbl-items").DataTable(this.options);

                $('#tbl-items').on('click', '.plus', function (e) {
                    var id = $(this).data("id");
                    var idx = $(this).data("row");

                    form.plus.show(id, idx);

                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        itemsRequirement: {
            init: function () {
                private.objects["lst-items"] = [];

                private.objects["tbl-items-requeriment"] = $("#tbl-items-requeriment").DataTable(options);
                this.events();
            },
            clear: function () {
                filesAdded = private.objects["lst-items"];
                private.objects["tbl-items-requeriment"].clear();
                private.objects["tbl-items-requeriment"].rows.add(private.objects["lst-items"]);
                private.objects["tbl-items-requeriment"].draw();
            },
            events: function () {

                private.objects["tbl-items-requeriment"].on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    let isdatabase = $(this).data("isdatabase");
                    let name = $(this).data("name");
                    if (isdatabase)
                        deletedFiles.push({ Id: id, name: name });

                    var index = -1;
                    for (var i = 0; i < private.objects["lst-items"].length; i += 1) {
                        if (private.objects["lst-items"][i]["id"] === id) {
                            index = i;
                            break;
                        }
                    }

                    if (index > -1) {
                        private.objects["lst-items"].splice(index, 1);
                        datatableitem.itemsRequirement.clear();
                    }
                });

                private.objects["tbl-items-requeriment"].on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    let idGoal = $(this).data("idgoal");
                    var idx = $(this).data("row");
                    select.program.init(idGoal);

                    form.plusdetail.show(idx);
                })

                private.objects["tbl-items-requeriment"].on("click", ".btn-comment", function () {
                    var id = $(this).data("id");
                    var idx = $(this).data("row");
                    form.comment.show(idx);
                })

                private.objects["tbl-items-requeriment"].on("click", ".btn-compress", function () {
                    var id = $(this).data("id");
                    var idx = $(this).data("row");
                    form.compress.show(idx);
                })
            },
        }
    };
    var commentsItem = [];
    var form = {
        items: {
            show: function () {
                $("#upload_modal_goals").modal("show");
                $("#upload_modal_goals").one("hidden.bs.modal",
                    function () {
                        form.items.reset();
                    });
            },
            reset: function () {
                $("#upload-alert").addClass("m--hide").hide();
                datatableitem.items.object.ajax.reload();
            }
        },
        plus: {
            show: function (id, idx) {
                $("#btnGoalToItem").show();
                $("#upload_modal_goals_to_item").modal("show");
                form.plus.load(id, idx);
                $("#upload_modal_goals_to_item").one("hidden.bs.modal",
                    function () {
                        form.plus.reset();
                    });
            },
            load: function (id, idx) {
                mApp.blockPage();
                $.ajax({
                    url: `/catalogo-items/${id}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        var formElements = $("#addGoalToItemForm").get(0).elements;
                        formElements["idItem"].value = result.id;
                        formElements["code"].value = result.code;
                        formElements["descriptionItem"].value = result.description;
                        formElements["codeUnitMeasurement"].value = result.codeUnitMeasurement;
                        formElements["unitMeasurement"].value = result.unitMeasurement;
                        formElements["type"].value = result.type;
                        var value = parseFloat(datatableitem.items.object.cell(idx, 3).nodes().to$().find('input').val());
                        formElements["value"].value = value.toFixed(2);
                        formElements["quantity"].value = datatableitem.items.object.cell(idx, 4).nodes().to$().find('input').val();
                        var total = parseFloat(datatableitem.items.object.cell(idx, 3).nodes().to$().find('input').val()).toFixed(2) * parseFloat(datatableitem.items.object.cell(idx, 4).nodes().to$().find('input').val()).toFixed(2);
                        formElements["total"].value = total.toFixed(2);

                        //formElements["classifierSelect"].value = private.objects["lst-items"][idx].classifiersec;
                        //formElements["activitySelect"].value = private.objects["lst-items"][idx].activitysec;
                        //formElements["index"].value = idx;
                        //$("#classifierSelect").val(private.objects["lst-items"][idx].classifiersec).trigger("change");
                        //$("#activitySelect").val(private.objects["lst-items"][idx].activitysec).trigger("change");
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
            submit: function (formElement) {

                var formdata = $(formElement).serializeArray();
                var data = {};
                $(formdata).each(function (index, obj) {
                    data[obj.name] = obj.value;
                });

                $("#addGoalToItemForm").find(".btn-submit").addLoader();
                $("#addGoalToItemForm").attr("disabled", true);
                private.objects["lst-items"].push({
                    id: data.idItem,
                    code: data.code,
                    descriptionItem: data.descriptionItem,
                    codeUnitMeasurement: data.codeUnitMeasurement,
                    unitMeasurement: data.unitMeasurement,
                    type: data.type,
                    idGoal: data.secFunction,
                    item: data,
                    isdatabase: false,
                    value: data.value,
                    quantity: data.quantity,
                    total: data.total,
                    comment: "",
                    classifiersec: data.classifierSelect,
                    activitysec: data.activitySelect
                });
                datatableitem.itemsRequirement.clear();

                $("#upload_modal_goals_to_item").modal("hide");
                $("#upload_modal_goals").modal("hide");
                $("#addGoalToItemForm").find(".btn-submit").removeLoader();

            },
            reset: function () {
                createForm.resetForm();
                $("#createAlert").addClass("m--hide").hide();
                $('#secFunction').prop('disabled', false);
                select.init();
            }
        },

        plusdetail: {
            show: function (idx) {
                $("#edit_modal_goals_to_item").modal("show");
                form.plusdetail.load(idx);
                $("#edit_modal_goals_to_item").one("hidden.bs.modal",
                    function () {
                        form.plusdetail.reset();
                    });
            },
            load: function (idx) {
                var formElements = $("#editGoalToItemForm").get(0).elements;
                formElements["edit_idItem"].value = private.objects["lst-items"][idx].id;
                formElements["edit_secFunction"].value = private.objects["lst-items"][idx].idGoal;
                formElements["edit_classifierSelect"].value = private.objects["lst-items"][idx].classifiersec;
                formElements["edit_activitySelect"].value = private.objects["lst-items"][idx].activitysec;
                formElements["edit_index"].value = idx;
                $("#edit_secFunction").val(private.objects["lst-items"][idx].idGoal).trigger("change");
                $("#edit_classifierSelect").val(private.objects["lst-items"][idx].classifiersec).trigger("change");
                $("#edit_activitySelect").val(private.objects["lst-items"][idx].activitysec).trigger("change");
            },
            submit: function (formElement) {

                var formdata = $(formElement).serializeArray();
                var data = {};
                $(formdata).each(function (index, obj) {
                    data[obj.name] = obj.value;
                });

                $("#editGoalToItemForm").find(".btn-submit").addLoader();
                $("#editGoalToItemForm").attr("disabled", true);

                private.objects["lst-items"][data.edit_index].idGoal = data.edit_secFunction;
                private.objects["lst-items"][data.edit_index].classifiersec = data.edit_classifierSelect;
                private.objects["lst-items"][data.edit_index].activitysec = data.edit_activitySelect;

                datatableitem.itemsRequirement.clear();

                $("#edit_modal_goals_to_item").modal("hide");
                $("#editGoalToItemForm").find(".btn-submit").removeLoader();

            },
            reset: function () {
                $("#edit-alert").addClass("m--hide").hide();
            }
        },

        comment: {
            show: function (idx) {
                $("#comment_item_modal").modal("show");
                form.comment.load(idx);
                $("#comment_item_modal").one("hidden.bs.modal",
                    function () {
                        form.comment.reset();
                    });
            },
            load: function (idx) {
                var formElements = $("#comment_form").get(0).elements;
                formElements["idItem"].value = private.objects["lst-items"][idx].id;
                formElements["comment_item"].value = private.objects["lst-items"][idx].comment;
                formElements["index"].value = idx;

            },
            submit: function (formElement) {

                var formdata = $(formElement).serializeArray();
                var data = {};
                $(formdata).each(function (index, obj) {
                    data[obj.name] = obj.value;
                });

                $("#comment_form").find(".btn-submit").addLoader();
                $("#comment_form").attr("disabled", true);

                private.objects["lst-items"][data.index].comment = data.comment_item;

                datatableitem.itemsRequirement.clear();

                $("#comment_item_modal").modal("hide");
                $("#comment_form").find(".btn-submit").removeLoader();

            },
            reset: function () {
                $("#comment_item").val("");
            }
        },

        compress: {
            show: function (idx) {
                $("#compress_item_modal").modal("show");
                form.compress.load(idx);
                $("#compress_item_modal").one("hidden.bs.modal",
                    function () {
                        form.compress.reset();
                    });
            },
            load: function (idx) {
                var formElements = $("#compress_form").get(0).elements;
                formElements["idItem"].value = private.objects["lst-items"][idx].id;
                formElements["classifierSelect"].value = private.objects["lst-items"][idx].classifiersec;
                formElements["activitySelect"].value = private.objects["lst-items"][idx].activitysec;
                formElements["index"].value = idx;
                $("#classifierSelect").val(private.objects["lst-items"][idx].classifiersec).trigger("change");
                $("#activitySelect").val(private.objects["lst-items"][idx].activitysec).trigger("change");

            },
            submit: function (formElement) {

                var formdata = $(formElement).serializeArray();
                var data = {};
                $(formdata).each(function (index, obj) {
                    data[obj.name] = obj.value;
                });

                $("#compress_form").find(".btn-submit").addLoader();
                $("#compress_form").attr("disabled", true);

                private.objects["lst-items"][data.index].classifiersec = data.classifierSelect;
                private.objects["lst-items"][data.index].activitysec = data.activitySelect;

                datatableitem.itemsRequirement.clear();

                $("#compress_item_modal").modal("hide");
                $("#compress_form").find(".btn-submit").removeLoader();

            },
            reset: function () {
                $("#classifierSelect").prop("selectedIndex", 0).trigger("change");
                $("#activitySelect").prop("selectedIndex", 0).trigger("change");
            }
        }
    };

    var validate = {
        init: function () {

            createForm = $("#addGoalToItemForm").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.plus.submit(formElement);
                }
            });

            commentForm = $("#comment_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.comment.submit(formElement);
                }
            });

            compressForm = $("#compress_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.compress.submit(formElement);
                }
            });

            editForm = $("#editGoalToItemForm").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.plusdetail.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#btnAddGoal").on("click",
                function () {
                    form.plus.reset();
                    form.plus.show();
                });
            $("#btnAddItem").on("click",
                function () {
                    form.items.show();
                });
        }
    };

    var search = {
        init: function () {
            $("#search-item-goal-code").doneTyping(function () {
                datatableitem.items.object.ajax.reload();
            });

            $("#search-item-goal-name").doneTyping(function () {
                datatableitem.items.object.ajax.reload();
            });
        }


    };

    return {
        init: function () {
            search.init();
            validate.init();
            datatableitem.items.init();
            datatableitem.itemsRequirement.init();
            events.init();
            select.init();
        },
        arrayData: function () {
            return private.objects["lst-items"];
        }
    };
}();

var filesTable = function () {

    var private = {
        objects: {}
    };

    var getFormattedFileSize = function (bytes) {
        if (bytes == 0) {
            return '0 Bytes';
        }

        var sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
        var i = parseInt(Math.floor(Math.log(bytes) / Math.log(1024)));
        var fileSize = Math.round(bytes / Math.pow(1024, i), 2) + ' ' + sizes[i];

        return fileSize;
    }

    var options = {
        serverSide: false,
        processing: false,
        lengthChange: false,
        lengthMenu: [5],
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        data: private.objects["lst-files"],
        columns: [
            { data: "name" },
            {
                data: null,
                render: function (result) {
                    var bytes = result.size;
                    return getFormattedFileSize(bytes);
                }
            },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
								<button data-id="${result.id}"  data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class ="la la-trash"></i></button>
							</div>`;
                }
            }
        ]
    };



    var dataTable = {
        init: function () {
            private.objects["lst-files"] = [];

            private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
            this.events();
        },
        clear: function () {
            filesAdded = private.objects["lst-files"];
            private.objects["tbl-files"].clear();
            private.objects["tbl-files"].rows.add(private.objects["lst-files"]);
            private.objects["tbl-files"].draw();
        },
        events: function () {
            private.objects["tbl-files"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                let isdatabase = $(this).data("isdatabase");
                let name = $(this).data("name");
                if (isdatabase)
                    deletedFiles.push({ Id: id, name: name });

                var index = -1;
                for (var i = 0; i < private.objects["lst-files"].length; i += 1) {
                    if (private.objects["lst-files"][i]["id"] === id) {
                        index = i;
                        break;
                    }
                }

                if (index > -1) {
                    private.objects["lst-files"].splice(index, 1);
                    dataTable.clear();

                    if (private.objects["lst-files"].length < 1) {
                        $("#DocumentFiles").val("");
                        $("#DocumentFiles").next().html("Seleccione los documentos");
                    }
                }
            });
        },
        //searchData: function () {
        //    var id = $("#InternalProcedureId").val();
        //    $.ajax({
        //        url: (`/dependencia/tramites/internos/documentos2/${id}/get`).proto().parseURL()
        //    }).done(function (data) {
        //        if (data.items) {
        //            for (var i = 0; i < data.items.length; i++) {
        //                private.objects["lst-files"].push({
        //                    id: data.items[i].id,
        //                    name: data.items[i].fileName,
        //                    size: data.items[i].size,
        //                    file: data.items[i].path,
        //                    isdatabase: true
        //                });
        //            }
        //            dataTable.clear();

        //        }
        //    });
        //}
    };

    var fileInput = {
        init: function () {
            $("#DocumentFiles").on("change", function (e) {
                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;
                // FileReader support
                if (FileReader && files && files.length) {
                    var arrayOfFiles = [];
                    $.each(files, function (index, item) {
                        //  arrayOfFiles.push({
                        private.objects["lst-files"].push({
                            id: index,
                            name: item.name,
                            size: item.size,
                            file: item,
                            isdatabase: false
                        });
                    });
                    //private.objects["lst-files"] = arrayOfFiles;
                    //filesAdded = private.objects["lst-files"];
                    dataTable.clear();
                    $("#DocumentFiles").next().html("Documentos seleccionados correctamente");
                } else {
                    // private.objects["lst-files"] = [];
                    //   filesAdded = [];
                    dataTable.clear();
                    $("#DocumentFiles").next().html("Seleccione los documentos");
                }
            });
        }
    };


    return {
        init: function () {
            fileInput.init();
            dataTable.init();
            //dataTable.searchData();
        },
        arrayData: function () {
            return private.objects["lst-files"];
        }

    };
}();
$(function () {
    RequirementAdd.init();
    filesTable.init();
    catalogTable.init();
});