
var record = function () {

    var private = {
        objects: {}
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

            var formData = new FormData($(formElement).get(0));
            
            $("#edit-record input, select, textarea, .btn-submit").attr("disabled", true);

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
        }
    };

}();

$(function () {
    record.init();
});
