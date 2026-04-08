
var record = function () {

    var private = {
        objects: {}
    };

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
                    return _app.modules.file.getFormattedFileSize(bytes);
                }
            },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
                                <button data-id="${result.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>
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
            private.objects["tbl-files"].clear();
            private.objects["tbl-files"].rows.add(private.objects["lst-files"]);
            private.objects["tbl-files"].draw();
        },
        events: function () {
            private.objects["tbl-files"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");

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
                        $("#RecordFiles").val("");
                        $("#RecordFiles").next().html("Seleccione los documentos");
                    }
                }
            });
        }
    };

    var fileInput = {
        init: function () {
            $("#RecordFiles").on("change", function (e) {
                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;
                // FileReader support
                if (FileReader && files && files.length) {
                    var arrayOfFiles = [];
                    $.each(files, function (index, item) {
                        arrayOfFiles.push({
                            id: index,
                            name: item.name,
                            size: item.size,
                            file: item
                        });
                    });
                    
                    private.objects["lst-files"] = arrayOfFiles;
                    dataTable.clear();
                    $("#RecordFiles").next().html("Documentos seleccionados correctamente");
                } else {
                    private.objects["lst-files"] = [];
                    dataTable.clear();
                    $("#RecordFiles").next().html("Seleccione los documentos");
                }
            });
        }
    };

    var requirementsDataTable = {
        init: function () {
            private.objects["lst-requirements"] = [];
            private.objects["tbl-requirements"] = $("#tbl-requirements").DataTable(this.options());
            this.events();
        },
        clear: function () {
            private.objects["tbl-requirements"].clear();
            private.objects["tbl-requirements"].rows.add(private.objects["lst-requirements"]);
            private.objects["tbl-requirements"].draw();
        },
        events: function () {
            private.objects["tbl-requirements"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                
            });
        },
        ajax: function (userProcedureId) {
            $.ajax({
                type: "GET",
                url: (`/mesa-partes/expedientes/tramites-tupa-usuarios/${userProcedureId}/requisitos/listar`).proto().parseURL()
            }).done(function (result) {
                private.objects["lst-requirements"] = result;
                requirementsDataTable.clear();
                $("#div-tbl-requirements").show();
            });
        },
        options: function () {
            return {
                serverSide: false,
                processing: false,
                lengthChange: false,
                lengthMenu: [5],
                columnDefs: [
                    { "orderable": false, "targets": [3] }
                ],
                data: private.objects["lst-requirements"],
                columns: [
                    { data: "code" },
                    { data: "name" },
                    {
                        data: null,
                        render: function (result) {
                            var template = "S/. ";
                            template += result.cost.toFixed(2);
                            return template;
                        }
                    },
                    {
                        data: null,
                        render: function (result) {
                            return `<span class="m-switch m-switch--outline m-switch--icon m-switch--primary">
                                        <label>
                                            <input type="checkbox" data-id="${result.id}" id="chk-requirements" name="chk-requirements" />
                                            <span></span>
                                        </label>
                                    </span>`;
                        }
                    }
                ]
            };
        }
    };
    
    var select2 = {
        init: function () {
            this.documentaryRecordTypes.init();
            this.recordDocumentTypes.init();
            this.recordSubjectTypes.init();
            this.internalUsers.init();
            this.externalUsers.init();
            this.userProcedures.init();
            this.static.init("#UserTypeId");
            this.userTypes.onChange();
        },
        documentaryRecordTypes: {
            init: function () {
                $("#DocumentaryRecordTypeId").select2({
                    placeholder: "Seleccione una opción"
                });

                $("#DocumentaryRecordTypeId").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/mesa-partes/tipos-expedientes/todos").proto().parseURL()
                }).done(function (result) {
                    $("#DocumentaryRecordTypeId").select2({
                        allowClear: true,
                        placeholder: "Seleccione una opción",
                        data: result
                    });

                    $("#DocumentaryRecordTypeId").prop("disabled", false);
                });
            }
        },
        recordDocumentTypes: {
            init: function () {
                $("#RecordDocumentTypeId").select2({
                    placeholder: "Seleccione una opción"
                });

                $("#RecordDocumentTypeId").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/mesa-partes/tipos-documentos/todos").proto().parseURL()
                }).done(function (result) {
                    $("#RecordDocumentTypeId").select2({
                        allowClear: true,
                        placeholder: "Seleccione una opción",
                        data: result
                    });

                    $("#RecordDocumentTypeId").prop("disabled", false);
                });
            }
        },
        recordSubjectTypes: {
            init: function () {
                $("#RecordSubjectTypeId").select2({
                    placeholder: "Seleccione una opción"
                });

                $("#RecordSubjectTypeId").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/mesa-partes/tipos-asuntos/todos").proto().parseURL()
                }).done(function (result) {
                    $("#RecordSubjectTypeId").select2({
                        allowClear: true,
                        placeholder: "Seleccione una opción",
                        data: result
                    });

                    $("#RecordSubjectTypeId").prop("disabled", false);
                });
            }
        },
        internalUsers: {
            init: function () {
                this.ajax();
                this.onChange();
            },
            ajax: function() {
                $("#InternalUserId").select2({
                    allowClear: true,
                    placeholder: "Seleccione una opción",
                    ajax: {
                        url: ("/mesa-partes/expedientes/usuarios-internos/buscar").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term
                            };
                        },
                        processResults: function (result) {
                            return {
                                results: $.map(result, function (item) {
                                    return {
                                        text: item.text,
                                        id: item.id
                                    }
                                })
                            };
                        }
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            },
            onChange: function () {
                $("#InternalUserId").change(function () {
                    if ($("#InternalUserId").val()) {
                        select2.userProcedures.ajax();
                    } else {
                        $("#UserProcedureId").html("");
                        private.objects["lst-requirements"] = [];
                        requirementsDataTable.clear();
                        $("#div-tbl-requirements").hide();
                    }
                });
            }
        },
        externalUsers: {
            init: function () {
                $("#ExternalUserId").select2({
                    allowClear: true,
                    placeholder: "Seleccione una opción",
                    ajax: {
                        url: ("/mesa-partes/expedientes/usuarios-externos/buscar").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term
                            };
                        },
                        processResults: function (result) {
                            return {
                                results: $.map(result, function (item) {
                                    return {
                                        text: item.text,
                                        id: item.id
                                    }
                                })
                            };
                        }
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        },
        userProcedures: {
            init: function() {
                $("#UserProcedureId").select2({
                    placeholder: "Seleccione un trámite de usuario"
                });
                this.onChange();
            },
            ajax: function() {
                $("#UserProcedureId").prop("disabled", true);

                var userId = $("#InternalUserId").val();

                $.ajax({
                    type: "GET",
                    url: (`/mesa-partes/expedientes/usuarios-internos/${userId}/tramites/listar`).proto().parseURL()
                }).done(function (result) {
                    $("#UserProcedureId").select2({
                        allowClear: true,
                        placeholder: "Seleccione un trámite de usuario",
                        data: result
                    });
                    $("#UserProcedureId").val(null).trigger("change");
                    $("#UserProcedureId").prop("disabled", false);
                });
            },
            onChange: function () {
                $("#UserProcedureId").change(function () {
                    var userProcedureId = $("#UserProcedureId").val();
                    if (userProcedureId) {
                        requirementsDataTable.ajax(userProcedureId);
                    } else {
                        private.objects["lst-requirements"] = [];
                        requirementsDataTable.clear();
                        $("#div-tbl-requirements").hide();
                    }
                });
            }
        },
        userTypes: {
            onChange: function () {
                $("#UserTypeId").change(function () {
                    if ($("#UserTypeId").val() == userTypeIndices["INTERNAL"]) {
                        $("#div-external-users").hide();
                        $("#div-internal-users, #div-user-procedures").show();
                        if ($("#UserProcedureId").val()) {
                            $("#div-tbl-requirements").show();
                        }
                    } else {
                        $("#div-external-users").show();
                        $("#div-internal-users, #div-user-procedures").hide();
                        $("#div-tbl-requirements").hide();
                    }
                });
            }
        },
        static: {
            init: function (element) {
                $(element).select2({
                    placeholder: "Seleccione una opción"
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            this.dates.init();
        },
        dates: {
            init: function () {
                $("#EntryDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker,
                    endDate: "now"
                });
            }
        }
    };

    var form = {
        submit: function (formElement) {
            mApp.block(".m-content", { type: "loader", message: "Cargando" });
            $("#RecordFiles").attr("disabled", true);
            
            var formElements = formElement.elements;
            var requirements = [];

            var numberOfRequirements = $("#add-record input:checkbox").length;
            if (numberOfRequirements > 1) {
                $.each(formElements["chk-requirements"], function (index, item) {
                    requirements.push({
                        RequirementId: item.getAttribute("data-id"),
                        IsChecked: item.checked
                    });
                });
            } else if (numberOfRequirements === 1) {
                requirements.push({
                    RequirementId: formElements["chk-requirements"].getAttribute("data-id"),
                    IsChecked: formElements["chk-requirements"].checked
                });
            }

            var formData = new FormData($(formElement).get(0));
            
            for (var i = 0; i < requirements.length; i++) {
                formData.append("Requirements[" + i + "].RequirementId", requirements[i].RequirementId);
                formData.append("Requirements[" + i + "].IsChecked", requirements[i].IsChecked);
            }

            for (var j = 0; j < private.objects["lst-files"].length; j++) {
                formData.append("RecordFiles", private.objects["lst-files"][j].file);
            }
            
            $("#add-record input, select, textarea, .btn-submit").attr("disabled", true);

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (result) {
                    location.href = "/mesa-partes/expedientes/inicio".proto().parseURL();
                })
                .fail(function (jqXHR, textStatus, errorThrown) {
                    var responseText = jqXHR.responseText;

                    if (responseText != "" && jqXHR.status == 400) {
                        toastr.error(responseText, _app.constants.toastr.title.error);
                    } else {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }

                    $("#add-record input, select, textarea, .btn-submit").attr("disabled", false);
                    mApp.unblock(".m-content");
                });
        }
    };

    var validate = {
        init: function () {
            $("#add-record").validate({
                rules: {
                    Pages: {
                        required: true,
                        min: 1
                    },
                    InternalUserId: {
                        required: function () {
                            return $("#UserTypeId").val() == userTypeIndices["INTERNAL"];
                        }
                    },
                    ExternalUserId: {
                        required: function () {
                            return $("#UserTypeId").val() == userTypeIndices["EXTERNAL"];
                        }
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };
    
    return {
        init: function () {
            select2.init();
            datepicker.init();
            validate.init();
            fileInput.init();
            dataTable.init();
            requirementsDataTable.init();
        }
    };

}();

$(function () {
    record.init();
});
