var references = [];
var filesAdded = [];
var deletedReferences = [];
var deletedFiles = [];
var referencesTable = function () {
    var id = "#InternalProcedureReferenceViewModels";
    var table;
    var datatable;
    var options = {
        search: {
            input: $("#search")
        },

        data: {
            type: 'local',
            source: references
        },
        pagination: false,
        columns: [
            {
                field: "Reference",
                title: "Referencia",
                width: 220
            },
            {
                field: "options",
                title: "Opciones",
                textAlign: "center",
                width: 200,
                sortable: false, // disable sort for this column
                filterable: false, // disable or enable filtering
                template: function (row) {
                    var template = "";
                    template += "<button data-isdatabase='" + row.isdatabase + "' data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete' ><i class='la la-trash'></i></button>";
                    return template;
                }
            }
        ]
    }
    var events = {
        init: function () {
            $(".btn-delete").on("click",
                function (e) {
                    e.preventDefault();

                    var dataId = $(this).data("id");
                    var IsDatabase = $(this).data("isdatabase");
                    swal({
                        title: "¿Está seguro?",
                        text: "La referencia será eliminada",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                if (IsDatabase) {
                                    deletedReferences.push({ Id: dataId })
                                }
                                for (var i = 0; i < references.length; i++) {
                                    if (references[i].id == dataId) {
                                        references.splice(i, 1);
                                        break;
                                    }
                                }
                                loadDatatable();
                                datatable.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La categoría ha sido eliminado con éxito",
                                    confirmButtonText: "Excelente"
                                });
                            });
                        }
                    });
                });
        },
        searchData: function () {
            var id = $("#InternalProcedureId").val();
            $.ajax({
                url: (`/dependencia/tramites/internos/referencias2/${id}/get`).proto().parseURL()
            }).done(function (data) {
                if (data.items) {
                    //references = [];
                    for (var i = 0; i < data.items.length; i++) {
                        references.push({
                            // id: references.length, Reference: data.items[i].reference, isdatabase: true
                            id: data.items[i].id, Reference: data.items[i].reference, isdatabase: true
                        });
                    }
                    loadDatatable();

                }
            });
        }
    }
    var loadDatatable = function () {
        if (datatable !== undefined)
            datatable.destroy();
        options.data.source = references;
        datatable = $(id).mDatatable(options);
        $(datatable).on("m-datatable--on-layout-updated", function () {
            events.init();
        });
    };
    return {
        init: function () {
            loadDatatable();
            events.searchData();
        },
        reload: function () {
            loadDatatable();
            datatable.reload();
        }
    }
}();

var filesTable = function () {
    var private = {
        objects: {}
    };

    var options = {
        serverSide: false,
        processing: false,
        lengthChange: false,
        lengthMenu: [5],
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        data: private.objects["lst-files"],
        columns: [
            { data: "name" },
            //{
            //    data: null,
            //    render: function (result) {
            //        var bytes = result.size;
            //        return _app.modules.file.getFormattedFileSize(bytes);
            //    }
            //},
            {
                data: null,
                render: function (result) {
                    console.log(result);
                    var template = ``;
                    template += `<a target='_blank' href='/pdf/${result.file}' class ="btn btn-secondary btn-sm m-btn m-btn--icon ml-2" title="Descargar"><i class ="la la-download"></i></a>`;
                    template += ` <button type='button' data-id="${result.id}"  data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class ="la la-trash"></i></button>`;
                    return template;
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
        }, searchData: function () {
            var id = $("#InternalProcedureId").val();
            $.ajax({
                url: (`/dependencia/tramites/internos/documentos2/${id}/get`).proto().parseURL()
            }).done(function (data) {
                if (data.items) {
                    for (var i = 0; i < data.items.length; i++) {
                        private.objects["lst-files"].push({
                            id: data.items[i].id,
                            name: data.items[i].fileName,
                            size: data.items[i].size,
                            file: data.items[i].path,
                            isdatabase: true
                        });
                    }
                    dataTable.clear();

                }
            });
        }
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
                            //id: index,
                            id: uuidv4(),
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

            $("#table_signed_documents").on("click", ".add-document-signed", function () {
                var signedDocumentId = $(this).data("id");
                var name = $(this).data("name");

                private.objects["lst-files"].push({
                    id: signedDocumentId,
                    name,
                    isdatabase: false,
                    signedDocumentId
                });

                dataTable.clear();

                $("#modal_signed_documents").modal("hide");
            });
        }
    };

    return {
        init: function () {
            fileInput.init();
            dataTable.init();
            dataTable.searchData();
        }
    };
}();


var filesTable2 = function () {
    var private = {
        objects: {}
    };

    var Id = $("#InternalProcedureId").val();
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: (`/dependencia/tramites/internos/usuarios/${internalProcedureId}/documentos/listar`).proto().parseURL()
        },
        columns: [
            { data: "filename" },
            {
                data: null,
                render: function (result) {
                    var bytes = result.size;
                    return _app.modules.file.getFormattedFileSize(bytes);
                }
            },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
                                <a href="/pdf/${result.path}?name=${result.filename}" class="btn btn-primary btn-sm m-btn m-btn--icon " title="Descargar" download><i class="la la-download"></i></a>
                            </div>`;
                }
            }
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-files2"] = $("#tbl-files2").DataTable(options);
        },
    };

    return {
        init: function () {
            dataTable.init();
        }
    };
}();
var userInternalProcedure = (function () {
    var private = {
        dependencyNames: {},
        ajax: {
            objects: {}
        },
        other: {
            documentFiles: [],
            userInternalProcedureReferences: [],
            userInternalProcedureDependencies: []
        },
        modal: {
            objects: {}
        },
        validate: {
            load: {
                send: function () {
                    private.validate.objects["user-internal-procedure-edit-form"] = $("#user-internal-procedure-edit-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.ajax.load.send(form, event);
                        }
                    });
                }
            },
            objects: {}
        },
        summernote: {
            load: {
                content: function () {
                    private.summernote.objects["user-internal-procedure-form-content-summernote"] = $(".content-summernote").summernote({
                        disableResizeEditor: true,
                        height: 150,
                        toolbar: [
                            ["style", ["bold", "italic", "underline", "clear"]],
                            ["font", ["strikethrough", "superscript", "subscript"]],
                            ["fontsize", ["fontsize"]],
                            ["color", ["color"]],
                            ["para", ["ul", "ol", "paragraph"]],
                            ["height", ["height"]]
                        ]
                    });
                }
            },
            objects: {}
        },
        events: {
            init: function () {
                $("#btnAddReference").on("click",
                    function () {
                        try {
                            $("#btnAddReference").addLoader();

                            var reference = $('#Reference').val();
                            if (reference === undefined || reference === "") {
                                throw 'La referencia no puede estar vacía.';
                            }
                            references.push({ id: references.length, Reference: $('#Reference').val(), isdatabase: false });
                            referencesTable.reload();
                            $('#user-internal-procedure-modal-reference').modal('hide');
                            $('#Reference').val("");
                        }
                        catch (err) {
                            $("#add_form_msg_txt").html(err);
                            $("#add_reference_msg").removeClass("m--hide").show();
                        }
                        finally {
                            $("#btnAddReference").removeLoader();
                        }

                    });

                $("#Reference").on('keyup', function (e) {
                    if (e.key === 'Enter' || e.keyCode === 13) {
                        try {
                            $("#btnAddReference").addLoader();

                            var reference = $('#Reference').val();
                            if (reference === undefined || reference === "") {
                                throw 'La referencia no puede estar vacía.';
                            }
                            references.push({ id: references.length, Reference: $('#Reference').val(), isdatabase: false });
                            referencesTable.reload();
                            $('#user-internal-procedure-modal-reference').modal('hide');
                            $('#Reference').val("");
                        }
                        catch (err) {
                            $("#add_form_msg_txt").html(err);
                            $("#add_reference_msg").removeClass("m--hide").show();
                        }
                        finally {
                            $("#btnAddReference").removeLoader();
                        }
                    }
                });

            }
        },
        select2: {

            init: function () {
                var userid = $("#UserId").val();

                $(".dependency-select2").each(function (index, element) {
                    var jQueryElement = $(element);
                    var jQueryElementModalParent = jQueryElement.parents(".modal");
                    var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                    jQueryElement.select2({
                        ajax: {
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
                            delay: 1000,
                            url: "/dependencia/dependencias/select2/config/get".proto().parseURL()
                        },
                        allowClear: true,
                        initSelection: function (element, callback) {
                            let id = $("#UserDestinId").val();
                            let text = $("#UserDestin").val();
                            var data = { id: id, text: text };
                            callback(data);
                        },
                        dropdownParent: dropdownParent
                    });

                });
                $(".dependency-select2").on("select2:select", function (event) {
                    var data = $(this).select2('data')[0];

                    $("#UserDestinId").removeFormHelp();
                    $("#UserDestinId").addFormHelp("Dependencia sugerida: " + $("#UserDestin").val());

                });
            },
            events: function () {
                $(".dependency-select2").on("change",
                    function () {
                        var did = $(this).val();
                        $(".user-select2").empty().select2({ placeholder: "Seleccione un usuario" });
                        $.when(
                            $.ajax({
                                url: (`/usuarios/get/${did}`).proto().parseURL()
                            })).then(function (data1) {
                                $(".user-select2").select2({
                                    placeholder: "Seleccione un usuario",
                                    minimumResultsForSearch: 0,
                                    allowClear: true,
                                    data: data1.items
                                }).val("").trigger("change.select2");
                            });
                    });
            },
        }
    };
    return {
        select2: {
            userdependecy: function (did) {

                $.ajax({
                    url: `/usuarios/get/${did}`.proto().parseURL()
                }).done(function (result) {
                    $(".user2-select2").empty();
                    $(".user2-select2")
                        .select2({
                            data: result.items,
                            placeholder: "Seleccione un usuario",
                            dropdownParent: $(".user2-select2").closest(".modal-body")
                        });
                });

            },
        },
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                send: function (element, event) {
                    var formElements = element.elements;
                    var formData = new FormData(element);
                    var insertFiles = [];
                    for (var j = 0; j < filesAdded.length; j++) {
                        if (!filesAdded[j].isdatabase)
                            insertFiles.push({ file: filesAdded[j].file, name: filesAdded[j].name, signedDocumentId: filesAdded[j].signedDocumentId });
                    }

                    var files = insertFiles.filter((v) => v.file != null);
                    var signedDocuments = insertFiles.filter((v) => v.signedDocumentId != null);

                    for (var j = 0; j < files.length; j++) {
                        formData.append("DocumentFiles", files[j].file);
                    }

                    for (var j = 0; j < signedDocuments.length; j++) {
                        formData.append(`SignedDocuments[${j}]`, signedDocuments[j].signedDocumentId);
                    }

                    for (var j = 0; j < deletedFiles.length; j++) {
                        formData.append("DeleteInternalProcedureFileViewModels[" + j + "].Id", deletedFiles[j].Id);
                        formData.append("DeleteInternalProcedureFileViewModels[" + j + "].FileName", deletedFiles[j].name);
                    }
                    //Se limpian referencias ya existentes del agregado, se eliminan referencias de base de datos
                    var insertReference = [];
                    for (var j = 0; j < references.length; j++) {
                        if (!references[j].isdatabase)
                            insertReference.push({ Reference: references[j].Reference });
                    }
                    for (var j = 0; j < insertReference.length; j++) {
                        formData.append("CreateInternalProcedureReferenceViewModels[" + j + "].Reference", insertReference[j].Reference);
                    }
                    for (var j = 0; j < deletedReferences.length; j++) {
                        formData.append("DeleteInternalProcedureReferenceViewModels[" + j + "].Id", deletedReferences[j].Id);
                    }

                    for (var j = 0; j < testDestinataries.length; j++) {
                        formData.append("UserInternalProcedureViewModels[" + j + "].DependencyId", testDestinataries[j].DependencyId);
                        formData.append("UserInternalProcedureViewModels[" + j + "].UserId", testDestinataries[j].UserId);
                    }

                    var id = $("#Id").val();
                    formData.append("Id", $("#Id").val());
                    // formData.append("DependencyId", $("#InternalProcedureViewModel_DependencyId").val());
                    //formData.append("UserId", $("#InternalProcedureViewModel_UserId").val());
                    formData.append("Content", $("#InternalProcedureViewModel_Content").val());
                    formData.append("Pages", $("#InternalProcedureViewModel_Pages").val());
                    formData.append("Priority", $("#InternalProcedureViewModel_Priority").val());
                    formData.append("Subject", $("#InternalProcedureViewModel_Subject").val());
                    formData.append("Duration", $("#InternalProcedureViewModel_Duration").val());
                    formData.append("DocumentTypeId", $("#InternalProcedureViewModel_DocumentTypeId").val());
                    var url = document.activeElement.id === 'Send' ? element.action : element.action.replace('enviar', 'editar');

                    mApp.block(".m-portlet__body");
                    private.ajax.objects["user-internal-procedure-recieved-ajax-create"] = $.ajax({

                        data: formData,
                        type: element.method,
                        contentType: false,
                        processData: false,
                        url: url//element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".m-portlet__body");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            window.location.href = `/dependencia/tramites/internos/usuarios`.proto().parseURL();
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
                internalProcedureDocumentFiles: function (element, event, data) {
                    data = data.proto().decode();
                    var id = data.id;

                    mApp.block(`#internal-procedure-${id}-content-more`);

                    private.ajax.objects["user-internal-procedure-ajax-internal-procedure-document-files"] = $.ajax({
                        type: "GET",
                        url: `/dependencia/tramites/internos/archivos/${id}/get`.proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(`#internal-procedure-${id}-content-more`);
                        })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.length;
                            var internalProcedureDocumentFilesHtml = "";

                            if (dataLength > 0) {
                                internalProcedureDocumentFilesHtml += `
									<div class="m-portlet m-portlet--head-sm m-portlet--bordered m-portlet--unair m-portlet--info m-portlet--head-solid-bg" m-portlet="true">
										<div class="m-portlet__head">
											<div class="m-portlet__head-caption">
												<div class="m-portlet__head-title">
													<span class="m-portlet__head-icon">
														<i class="flaticon-attachment"></i>
													</span>
													<h3 class="m-portlet__head-text">
														${dataLength} archivo${dataLength != 1 ? "s" : ""} adjunto${dataLength != 1 ? "s" : ""}
													</h3>
												</div>			
											</div>
										</div>
										<div class="m-portlet__body">
											<div class="m-widget28">
												<div class="m-widget28__container">
													<div class="m-widget28__nav-items nav nav-pills nav-fill" style="display: initial; position: initial; margin: 0; transform: none;">
														<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="100" style="overflow-y: auto !important; height: 100px">
								`;

                                for (var i = 0; i < dataLength; i++) {
                                    var dataRow = data[i];
                                    internalProcedureDocumentFilesHtml += `
										<div class="m-widget28__nav-item nav-item btn-secondary" style="display: initial; float: left; margin: 5px;">
											<a href="javascript:void(0);" class="nav-link btn btn-secondary historic-file-link" data-url="/pdf/${dataRow.path}?name=${dataRow.fileName}" data-path="${dataRow.path}" data-name="${dataRow.fileName}" style="width: 100px; border: 1px solid #a4a6ae" ><span><i class="fa flaticon-file-1" style="color: #a4a6ae;"></i></span><span style="color: #a4a6ae;font-size: 9px;" title="${dataRow.fileName}">${dataRow.fileName.substring(0, 15) + '.....'}</span></a>
										</div>
									`;
                                }

                                internalProcedureDocumentFilesHtml += `
														</div>
													</div>
												</div>
											</div>
										</div>
									</div>
								`;
                            }

                            document.getElementById(`internal-procedure-${id}-content-document-files`).innerHTML = internalProcedureDocumentFilesHtml;

                            var internalProcedureContentMore = document.getElementById(`internal-procedure-${id}-content-more`);

                            if (internalProcedureContentMore != null) {
                                internalProcedureContentMore.remove();
                            }
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
                internalProcedureReferences: function (element, event, data) {
                    data = data.proto().decode();
                    var id = data.id;

                    mApp.block(`#internal-procedure-${id}-content-more`);

                    private.ajax.objects["user-internal-procedure-ajax-internal-procedure-references"] = $.ajax({
                        type: "GET",
                        url: `/dependencia/tramites/internos/referencias2/${id}/get`.proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(`#internal-procedure-${id}-content-more`);
                        })
                        .done(function (data, textStatus, jqXHR) {
                            var dataLength = data.items ? data.items.length : 0;
                            var internalProcedureReferencesHtml = "";

                            if (dataLength > 0) {
                                internalProcedureReferencesHtml += `
									<div class="m-portlet m-portlet--head-sm m-portlet--bordered m-portlet--unair m-portlet--info m-portlet--head-solid-bg" m-portlet="true">
										<div class="m-portlet__head">
											<div class="m-portlet__head-caption">
												<div class="m-portlet__head-title">
													<span class="m-portlet__head-icon">
														<i class="flaticon-notes"></i>
													</span>
													<h3 class="m-portlet__head-text">
														${dataLength} referencia${dataLength != 1 ? "s" : ""}
													</h3>
												</div>			
											</div>
										</div>
										<div class="m-portlet__body">
											<div class="m-scrollable m-scroller ps ps--active-y" data-scrollbar-shown="true" data-scrollable="true" data-height="100" style="overflow-y: auto !important; height: 100px;">
								`;

                                for (var i = 0; i < dataLength; i++) {
                                    if (i != 0) {
                                        internalProcedureReferencesHtml += `
											<div class="m-separator m-separator--space m-separator--dashed"></div>
										`;
                                    }

                                    internalProcedureReferencesHtml += `
										${data.items[i].reference}
									`;
                                }

                                internalProcedureReferencesHtml += `
											</div>
										</div>
									</div>
								`;
                            }

                            document.getElementById(`internal-procedure-${id}-content-references`).innerHTML = internalProcedureReferencesHtml;

                            var internalProcedureContentMore = document.getElementById(`internal-procedure-${id}-content-more`);

                            if (internalProcedureContentMore != null) {
                                internalProcedureContentMore.remove();
                            }
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                },
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            },
            reset: function (object, data) {
                object.clear();
                object.rows.add(data);
                object.draw();
            }
        },

        init: function () {
            private.validate.load.send();
            private.summernote.load.content();
            private.events.init();
            private.select2.init();
            private.select2.events();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    $("#add_reference_msg").addClass("m--hide").hide();

                    private.modal.objects["user-internal-procedure-modal-create"] = $("#user-internal-procedure-modal-reference").modal("show");
                }
            }
        },
        other: {
            getDocumentFiles: function () {
                return private.other.documentFiles;
            },
            getUserInternalProcedureDerivationReferences: function () {
                return private.other.userInternalProcedureReferences;
            },
            getUserInternalProcedureDerivationDependencies: function () {
                return private.other.userInternalProcedureDependencies;
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
}());


var testOptions = {
    data: {
        type: 'local',
        source: testDestinataries
    },
    pagination: false,
    columns: [
        {
            field: "DependencyName",
            title: "Dependencia",
            width: 220
        },
        {
            field: "UserName",
            title: "Usuario",
            width: 220
        },
        {
            field: "options",
            title: "Opciones",
            textAlign: "center",
            width: 200,
            sortable: false, // disable sort for this column
            filterable: false, // disable or enable filtering
            template: function (row, index) {
                var template = "";
                var dependecy = row.DependencyId;
                template += `<button type='button' class='btn btn-light btn-sm m-btn--icon btn-edit' onclick="testingEditUserInternalProcedure(this, event, '${index}', '${dependecy}')"><i class='la la-edit'></i></button>`;
                template += "<button type='button' class='btn btn-danger btn-sm m-btn--icon btn-delete' onclick='testingDeleteUserInternalProcedure(" + index + ")'><i class='la la-trash'></i></button>";
                return template;
            }
        }
    ]
}

var testDatatable = null;
var testDestinataries = [];

var userDependency = function () {

    var form = {
        create: {
            submit: function (formElement) {
                var data = $(formElement).serializeArray();
                var formData = new FormData($(formElement).get(0));
                $("#asign-userdependency-form").find(".btn-submit").addLoader();
                $("#asign-userdependency-form").attr("disabled", true);

                var index = $("#index").val();
                testDestinataries[index].UserId = data[1].value;
                var name = $("#asign-userdependency-form select option:selected").text();
                testDestinataries[index].UserName = name;
                testingDatatable();

                $("#user-internal-procedure-modal-dependency").modal("hide");
            },
            reset: function () {
                $("#createAlert").addClass("m--hide").hide();
            }
        },
    }

    var validate = {
        init: function () {
            createForm = $("#asign-userdependency-form").validate({
                submitHandler: function (element, e) {
                    e.preventDefault();
                    form.create.submit(element);
                }
            });
        }
    }

    return {
        init: function () {
            validate.init();
        }
    }
}();
function addDestinaty() {

    if ($("#UserDestinId").val() != "00000000-0000-0000-0000-000000000000" && $("#UserDestinId").val() != null) {
        if (testDatatable !== null && testDatatable !== undefined)
            testDatatable.destroy();

        testDestinataries.push({
            DependencyId: $("#UserDestinId").val(),
            DependencyName: $("#UserDestin").val(),
            UserId: null,
            UserName: "---"
        });
        testOptions.data.source = testDestinataries;
        testDatatable = $("#UserInternalProcedureViewModels").mDatatable(testOptions);
    }
}
function testingDatatable() {

    if (testDatatable !== null && testDatatable !== undefined)
        testDatatable.destroy();



    testOptions.data.source = testDestinataries;
    testDatatable = $("#UserInternalProcedureViewModels").mDatatable(testOptions);
}

function testingCreateModal(element, event) {

	/*_app.modules.form.reset({
		element: $("#user-internal-procedure-modal-create-form")[0]
	});*/

    $("#user-internal-procedure-modal-create").modal("show");
}

function testingDeleteUserInternalProcedure(index) {
    testDestinataries.splice(index, 1);
    testingDatatable();
}
function testingEditUserInternalProcedure(element, event, index, data) {

    $("#user-internal-procedure-modal-dependency").on('hidden.bs.modal', function () {
        $(this).data('bs.modal', null);
    });

    userInternalProcedure.select2.userdependecy(data);
    $("#index").val(index);

    $("#user-internal-procedure-modal-dependency").modal("show");


}

function testingMultipleCreate(element, event) {
    event.preventDefault();

    var formElements = element.elements;
    $("#user-internal-procedure-modal-create").modal("hide");

    var dependencyId = formElements["DependencyId"].value != null ? formElements["DependencyId"].value : null;
    var userId = formElements["UserId"].value != null ? formElements["UserId"].value : null;

    for (var i = 0; i < testDestinataries.length; i++) {
        if (testDestinataries[i].DependencyId == dependencyId && testDestinataries[i].UserId == userId) {
            toastr.error("El destinatario ya existe", _app.constants.toastr.title.error);
            return;
        }
    }

    testDestinataries.push({
        DependencyId: dependencyId,
        DependencyName: $(formElements["DependencyId"]).select2('data').length != 0 ? $(formElements["DependencyId"]).select2('data')[0].text : "---",
        UserId: userId,
        UserName: $(formElements["UserId"]).select2('data').length != 0 ? $(formElements["UserId"]).select2('data')[0].text : "---"
    });

    testingDatatable();
}

var documentsSigned = {
    object : null,
    options: {
        ajax: {
            url: `/dependencia/tramites/internos/usuarios/documentos-firmados`,
            type : "GET"
        },
        bInfo: false,
        lengthChange: false,
        ordering: false,
        columns: [
            {
                title: "Nombre",
                data: "fileName",
                orderable: false,
            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                width: "370px",
                render: function (row) {
                    var template = ``;
                    template += `<button title='Agregar' type='button' data-name='${row.fileName}' data-id='${row.id}' class="add-document-signed btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-plus"></i></button>`;
                    template += `<button title='Visualizar' type='button' data-path='/pdf/${row.filePath}' class="document-preview btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-eye"></i></button>`;
                    //template += ` <a title='Descargar' href='/pdf/${row.filePath}' target='_blank' class="btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></button>`;
                    return template;
                }
            }
        ]
    },
    reload: function () {
        documentsSigned.object.ajax.reload();
    },
    init: function () {
        documentsSigned.object = $("#table_signed_documents").DataTable(documentsSigned.options);

        $("#table_signed_documents").on("click", ".document-preview", function () {
            var file = $(this).data("path");
            PDFObject.embed(file, "#pdf-viewer");
        });

        $('#modal_signed_documents').on('show.bs.modal', function (e) {
            documentsSigned.reload();
        })
    }
}

function uuidv4() {
    return ([1e7] + -1e3 + -4e3 + -8e3 + -1e11).replace(/[018]/g, c =>
        (c ^ crypto.getRandomValues(new Uint8Array(1))[0] & 15 >> c / 4).toString(16)
    );
}

$(function () {
    referencesTable.init();
    filesTable.init();
    userInternalProcedure.init();
    testingDatatable();
    filesTable2.init();
    addDestinaty();
    userDependency.init();
    documentsSigned.init();
});

