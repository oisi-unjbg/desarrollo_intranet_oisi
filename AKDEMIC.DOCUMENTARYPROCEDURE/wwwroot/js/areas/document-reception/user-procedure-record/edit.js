
var record = function () {

    var private = {
        objects: {}
    };

    var tblRequirements = {
        init: function () {
            private.objects["tbl-requirements"] = $("#tbl-requirements").DataTable(this.options());
        },
        options: function () {
            return {
                serverSide: false,
                processing: false,
                lengthChange: false,
                lengthMenu: [5],
                data: procedureRequirements,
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
                                            <input type="checkbox" data-id="${result.requirementId}" ${result.isChecked ? "checked" : ""} id="chk-requirements" name="chk-requirements" />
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

                    if ($("#DocumentaryRecordTypeIdDefaultValue").val() !== "") {
                        $("#DocumentaryRecordTypeId").val($("#DocumentaryRecordTypeIdDefaultValue").val()).trigger("change");
                    }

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

                    if ($("#RecordDocumentTypeIdDefaultValue").val() !== "") {
                        $("#RecordDocumentTypeId").val($("#RecordDocumentTypeIdDefaultValue").val()).trigger("change");
                    }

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

                    if ($("#RecordSubjectTypeIdDefaultValue").val() !== "") {
                        $("#RecordSubjectTypeId").val($("#RecordSubjectTypeIdDefaultValue").val()).trigger("change");
                    }

                    $("#RecordSubjectTypeId").prop("disabled", false);
                });
            }
        },
        internalUsers: {
            init: function () {
                this.ajax();
            },
            ajax: function () {
                $("#UserInternalProcedureId").select2({
                    allowClear: true,
                    placeholder: "Seleccione una opción",
                    ajax: {
                        url: ("/mesa-partes/expedientes/tramites-internos/buscar").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term
                            };
                        },
                        processResults: function (result) {
                            console.log(result);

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

            var formElements = formElement.elements;
            var requirements = [];

            var numberOfRequirements = $("#edit-record input:checkbox").length;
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
                formData.append("ProcedureRequirements[" + i + "].RequirementId", requirements[i].RequirementId);
                formData.append("ProcedureRequirements[" + i + "].IsChecked", requirements[i].IsChecked);
            }
            
            $("#edit-record input, select, textarea, .btn-submit").attr("disabled", true);

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (result) {
                    location.href = (`/mesa-partes/expedientes/${result.id}/detalle`).proto().parseURL();
                })
                .fail(function (jqXHR, textStatus, errorThrown) {
                    var responseText = jqXHR.responseText;

                    if (responseText != "" && jqXHR.status == 400) {
                        toastr.error(responseText, _app.constants.toastr.title.error);
                    } else {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }

                    $("#edit-record input, select, textarea, .btn-submit").attr("disabled", false);
                    mApp.unblock(".m-content");
                });
        }
    };

    var validate = {
        init: function () {
            $("#edit-record").validate({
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
            tblRequirements.init();
        }
    };

}();

$(function () {
    record.init();
});
