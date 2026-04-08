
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
    
    var select2 = {
        init: function () {
            this.documentaryRecordTypes.init();
            this.recordDocumentTypes.init();
            this.recordSubjectTypes.init();
            this.internalUsers.init();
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
            },
            ajax: function() {
                $("#UserInternalProcedureId").select2({
                    allowClear: true,
                    placeholder: "Seleccione una opción",
                    ajax: {
                        url: ("/mesa-partes/expedientes-internos/tramites-internos/buscar").proto().parseURL(),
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
                    minimumInputLength: 0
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
            
            var formData = new FormData($(formElement).get(0));
            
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
                    location.href = (`/mesa-partes/expedientes-internos/${result.id}/detalle`).proto().parseURL();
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
        }
    };

}();

var internalProcedureRequest = function () {

    var private = {
        objects: {}
    };

    var form = {
        submit: {
            create: function (formElement) {
                $("#request-form input, select, textarea, .btn-submit").attr("disabled", true);
                mApp.block(".modal-content", { type: "loader", message: "Cargando" });

                var formElements = formElement.elements;
                var subject = formElements["Subject"].value;

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Subject: subject,
                        Reference: formElements["Reference"].value,
                        Code: formElements["Code"].value
                    }
                })
                    .always(function (result) {
                        $("#request-form input, select, textarea, .btn-submit").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        $("#UserInternalProcedureId").val(null).trigger("change");
                        $("#UserInternalProcedureId").html("");

                        $("#UserInternalProcedureId").append($("<option>", {
                            value: result.id,
                            text: (`N: ${result.generatedId} - ${subject}`)
                        })).trigger("change");
                    })
                    .done(function () {
                        $("#request-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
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
            create: function () {
                //var formElements = $("#request-form").get(0).elements;
                //formElements["UserId"].value = $("#ExternalUserId").val();
                //formElements["UserName"].value = $("#ExternalUserId").select2("data")[0].text;
                //$("#request-form #ExternalProcedureId").val(null).trigger("change");
                //$("#request-form #UserName").attr("disabled", true);

                $("#request-modal").modal("show");
                $("#request-modal").one("hidden.bs.modal", function () {
                    private.objects["request-form"].resetForm();
                });

            }
        }
    };

    var validate = {
        init: function () {
            this.create.init();
        },
        create: {
            init: function () {
                private.objects["request-form"] = $("#request-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.create(formElement);
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $(".btn-add-procedure").on("click",
                function () {
                    form.load.create();
                });
        }
    };

    return {
        init: function () {
            events.init();
            validate.init();
        }
    };

}();

$(function () {
    record.init();
    internalProcedureRequest.init();
});
