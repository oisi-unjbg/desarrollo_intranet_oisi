var RequirementAdd = function () {    
    var validate = {
        add: function () {
            $("#edit-form").validate({
                rules: {
                    'Folio': {
                        number: true
                    }
                },
                submitHandler: function (form) {

                    var filesAdded = [];
                    var insertFiles = [];
                    var deletedFiles = filesTable.arrayDataDeleted(); //serverside
                    $(form).find('button[type=submit]').addLoader();
                    mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
                    var formData = new FormData($(form).get(0));

                    filesAdded = filesTable.arrayData();
                    
                    

                    for (var j = 0; j < filesAdded.length; j++) {
                        if (filesAdded[j].isdatabase == false) {
                            insertFiles.push({ file: filesAdded[j].file, name: filesAdded[j].name });                      
                        }                        
                    }
                    for (var i = 0; i < insertFiles.length; i++) {
                        formData.append("DocumentFiles", insertFiles[i].file);
                    }

                    for (var i = 0; i < deletedFiles.length; i++) {                        
                        formData.append("LstDeleteds", deletedFiles[i].Id);
                    }

                    formData.append("Value", $("#valuetb").val());
                    formData.append("Quantit", $("#quantitytb").val());

                    $.ajax({
                        type: "POST",
                        url: `/listado-de-requerimientos-de-usuario/editar-requerimiento`.proto().parseURL(),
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
                            $(form).find('button[type=submit]').removeLoader();
                            mApp.unblock(".m-portlet", { type: "loader", message: "Cargando..." });    
                        }
                    });

                }
            });

        }

    };
    var unitProgramValidate = function () {
        $("#edit-unit-program-form").validate({
            submitHandler: function (form) {
                $(form).find('button[type=submit]').addLoader();
                var filesAdded = [];
                var insertFiles = [];
                var deletedFiles = filesTable.arrayDataDeleted(); //serverside
                $(form).find('button[type=submit]').addLoader();
                mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
                var formData = new FormData($(form).get(0));
                filesAdded = filesTable.arrayData();



                for (var j = 0; j < filesAdded.length; j++) {
                    if (filesAdded[j].isdatabase == false) {
                        insertFiles.push({ file: filesAdded[j].file, name: filesAdded[j].name });
                    }
                }
                for (var i = 0; i < insertFiles.length; i++) {
                    formData.append("DocumentFiles", insertFiles[i].file);
                }

                for (var i = 0; i < deletedFiles.length; i++) {
                    formData.append("LstDeleteds", deletedFiles[i].Id);
                }

                $.ajax({
                    type: "POST",
                    url: `/listado-de-requerimientos-de-usuario/editar-unidad-programacion`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function () {                        
                        window.location.href = `/listado-de-requerimientos-de-usuario`.proto().parseURL();                        
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
            }


        })
    };
    var isForeCastCondition = function () {
        $("#upSubStatusInt").on('change', function () {
            console.log('entro');
            var currentValue = $(this).val();
            if (currentValue === "8") {
                $("#select-forecast").css('display', 'block');
            } else {
                $("#select-forecast").css('display', 'none');
            }
        });
    }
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
            unitProgramValidate();
            isForeCastCondition();
            selectUserDependencies();

        }
    };
}();

var catalogTable = function () {
    var Id = $("#Id").val();

    var itemId = null;
    var private = {
        objects: {}
    };

    var select = {
        init: function () {
            this.secFunction.init();
            this.activity.init();
            this.classifier.init();
        },
        secFunction: {
            init: function () {
                $.ajax({
                    url: "/listado-de-requerimientos-de-usuario/meta/sec-function".proto().parseURL()
                }).done(function (result) {
                    $("#secFunction").select2({
                        data: result
                    });
                    $("#secFunction").on("change", function () {
                        let id = $(this).attr("id");
                        select.program.init(this.value);
                    }).trigger("change");
                });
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
        classifier: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: "/listado-de-requerimientos-de-usuario/clasificador/get".proto().parseURL()
                }).done(function (result) {
                    $("#classifierSelect").select2({
                        data: result.items,
                        dropdownParent: $(".select2-classifier").closest(".modal-body")
                    });
                    $("#classifierSelect").on("change", function () {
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
                        dropdownParent: $(".select2-activity").closest(".modal-body")
                    });
                    $("#activitySelect").on("change", function () {
                    }).trigger("change");
                });
            }
        }
    }

    var options = {
        serverSide: true,
        processing: false,
        lengthChange: false,
        lengthMenu: [5],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/listado-de-requerimientos-de-usuario/listar-items/${Id}`.proto().parseURL()
        },
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        data: private.objects["lst-items"],
        columns: [
            {
                data: "code"
            },
             {
                 data: "description"
             },
             {
                 data: "codeUnitMeasurement"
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
               data: null,
               render: function (data) {
                   return data.value.toFixed(2);
               }
           },
            {
                data: "quantity"
            },
            {
                data: null,
                render: function (data) {
                    return data.total.toFixed(2);
                }

            },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
								<button data-id="${result.id}" data-classifier="${result.classifier}" data-activity="${result.activity}" type="button" class ="btn btn-info btn-sm m-btn m-btn--icon btn-compress" title="Compress"><i class ="la la-compress"></i></button>
                                <button data-id="${result.id}"  data-comment="${result.comment}"  type="button" class ="btn btn-info btn-sm m-btn m-btn--icon btn-comment" title="Comment"><i class ="la la-comment"></i></button>
                                <button data-id="${result.id}" type="button" data-idGoal="${result.idGoal}" data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><i class ="la la-eye"></i></button>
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
                    data.search = $("#search-item-goal").val().toUpperCase();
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
                        title: "Tipo",
                        data: "type"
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

                private.objects["tbl-items-requeriment"].on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    let idGoal = $(this).data("idgoal");
                    select.programDetail.init(idGoal);
                    $('#secFunction').prop('disabled', 'disabled');
                    $("#upload_modal_goals_to_item").modal("show");
                    $("#upload_modal_goals_to_item").one("hidden.bs.modal",
                        function () {
                            form.plus.reset();
                        });
                })


                private.objects["tbl-items-requeriment"].on("click", ".btn-comment", function () {
                    var comment = $(this).data("comment");
                    form.comment.show(comment);
                })

                private.objects["tbl-items-requeriment"].on("click", ".btn-compress", function () {
                    var classifier = $(this).data("classifier");
                    var activity = $(this).data("activity");
                    form.compress.show(classifier, activity);
                })
            },
        }
    };

    var form = {
        plus: {
            show: function (id, idx) {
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
                        formElements["value"].value = datatableitem.items.object.cell(idx, 4).nodes().to$().find('input').val();
                        formElements["quantity"].value = datatableitem.items.object.cell(idx, 5).nodes().to$().find('input').val();

                        formElements["total"].value = parseFloat(datatableitem.items.object.cell(idx, 4).nodes().to$().find('input').val()) * parseFloat(datatableitem.items.object.cell(idx, 5).nodes().to$().find('input').val());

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
                    total: data.total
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
        comment: {
            show: function (comment) {
                $("#comment_item_modal").modal("show");
                form.comment.load(comment);
                $("#comment_item_modal").one("hidden.bs.modal",
                    function () {

                    });
            },
            load: function (comment) {
                var formElements = $("#comment_form").get(0).elements;
                formElements["comment_item"].value = comment;
            }
        },
        compress: {
            show: function (classifier, activity) {
                $("#compress_item_modal").modal("show");
                form.compress.load(classifier, activity);
                $("#compress_item_modal").one("hidden.bs.modal",
                    function () {
                    });
            },
            load: function (classifier, activity) {
                var formElements = $("#compress_form").get(0).elements;
                $("#classifierSelect").val(classifier).trigger("change");
                $("#activitySelect").val(activity).trigger("change");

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

        }
    };

    var events = {
        init: function () {
            $("#btnAddGoal").on("click",
                function () {
                    form.plus.reset();
                    form.plus.show();
                });

        }
    };

    var search = {
        init: function () {
            $("#search-item-goal").doneTyping(function () {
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

    var Id = $("#Id").val();
    var deletedFiles = [];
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
            $.ajax({
                type: 'GET',
                url: `/listado-de-requerimientos-de-usuario/listar-archivos-editar/${Id}`.proto().parseURL()
            }).done(function (data) {
                options.data = data;
                private.objects["lst-files"] = data;
                private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
                dataTable.events();
            });
            
            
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
                    deletedFiles.push({ Id: id });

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
                console.log(private.objects["lst-files"]);
                console.log(private.objects["lst-files"]);
    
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
        },
        arrayDataDeleted: function () {
            return deletedFiles;
        }

    };
}();
$(function () {
    RequirementAdd.init();
    filesTable.init();
    catalogTable.init();
});