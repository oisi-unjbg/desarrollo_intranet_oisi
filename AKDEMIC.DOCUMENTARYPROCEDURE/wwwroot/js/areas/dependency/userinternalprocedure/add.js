var newexternalProcedureRequest = [];
var dependencyClaimId = $("#dependencyClaimId").val();
var record = function () {

    var private = {
        objects: {},
        dependencyNames: {}
    };

    var codeRelative = {
        init: function () {
            this.internal.init()
        },
        internal: {
            init: function () {
                this.load();
            },
            load() {
                var dependencyId = $("#DependencyVId")
                    .val($("#DependencyVId option:first-child").val())
                    .trigger("change.select2").val();
                var documentTypeId = $("#DocumentTypeId")
                    .val($("#DocumentTypeId option:first-child").val())
                    .trigger("change.select2").val();

                $.ajax({
                    url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
                }).done(function (result) {
                    $("input[name*='code']").val(result.code);
                    $("#codep").text(result.code);
                });
            }
        }
    };

    $("#div-user-extrenal-procedure-select").hide();
    var select2 = {
        init: function () {
            this.dependencies.init();
            this.dependencies2.init();
            this.externalUsers.init();
            this.userExternalProcedures.init();
            this.externalProcedures.init();
            this.procedureType();
            this.documentTypes.init();
            this.priority.init();
            this.externalpriority.init();
        },
        externalpriority: {
            init: function () {
                this.load();
            },
            load: function () {
                $("#ExternalPriority").select2({
                    placeholder: "Seleccione una opción"
                });

                $("#ExternalPriority").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/mesa-partes/tipos-asuntos/todos").proto().parseURL()
                }).done(function (result) {
                    $("#ExternalPriority").select2({
                        allowClear: true,
                        placeholder: "Seleccione una opción",
                        data: result
                    });

                    if ($("#ExternalPriority option").length > 1) {
                        $("#ExternalPriority").val($("#ExternalPriority option")[1].value).trigger("change.select2");
                    }
                    $("#ExternalPriority").prop("disabled", false);

                });
            },
        },
        priority: {
            init: function () {
                this.load();
            },
            load: function () {
                $(".priority-select2").select2({});
            }
        },
        dependencies2: {
            init: function () {
                $.ajax({
                    type: "GET",
                    url: "/get3-dependencias".proto().parseURL()
                }).done(function (result) {
                    $("#DependencyId").select2({
                        data: result.items
                    });
                    $("#DependencyId").val(dependencyClaimId).trigger("change");

                });
            }
        },
        dependencies: {
            init: function () {

                $.ajax({
                    type: "GET",
                    url: "/get2-dependencias".proto().parseURL()
                }).done(function (result) {
                    $("#DependencyVId").select2({
                        data: result.items
                    });
                    //.on("change", function () {
                    //    var form = $(this).closest("form");
                    //    var formElements = $(form).get(0).elements;
                    //    $(form).blockLoader()
                    //    $.ajax({
                    //        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${this.value}&documentTypeId=${formElements["DocumentTypeId"].value}`.proto().parseURL()
                    //    }).always(function () {
                    //        $(form).unblock();
                    //    }).done(function (result) {
                    //        $("input[name*='code']").val(result);
                    //    });
                    //});
                });
            }
        },
        externalProcedures: {
            init: function () {
                this.ajax();
            },
            ajax: function () {
                $("#ExternalProcedureId").select2({
                    allowClear: true,
                    placeholder: "Buscar por Código o Nombre de Trámite",
                    ajax: {
                        url: ("/mesa-partes/expedientes-externos/tramites-externos/buscar").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term
                            };
                        },
                        processResults: function (result) {
                            private.dependencyNames = {};

                            return {
                                results: $.map(result,
                                    function (item) {
                                        private.dependencyNames[item.id] = item.dependencyName;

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

                $("#ExternalProcedureId").on("select2:select", function (event) {
                    var data = $(this).select2('data')[0];
                    var suggestedDependence = private.dependencyNames[data.id];

                    $("#DependencyId").removeFormHelp();
                    $("#DependencyId").addFormHelp("Dependencia sugerida: " + suggestedDependence);

                });

            }
        },
        userExternalProcedures: {
            init: function () {
                this.ajax();
            },
            ajax: function () {
                $("#div-user-external-procedure").hide();
                $("#UserExternalProcedureId").select2({

                });
            }
        },
        externalUsers: {
            init: function () {
                this.ajax();
                this.onChange();
            },
            ajax: function () {
                $("#ExternalUserId").select2({
                    allowClear: true,
                    placeholder: "Buscar por Apellidos o DNI de Usuario",
                    ajax: {
                        url: ("/dependencia/usuarios/externos2/get").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                term: params.term,
                                type: $("input[type=radio][name=type]:checked").val()
                            };
                        },
                        processResults: function (result) {
                            return {
                                results: $.map(result.results, function (item) {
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
            },
            onChange: function () {
                $("#ExternalUserId").on("change", function (e) {

                    if ($("#ExternalUserId").val()) {
                        $("#div-user-external-procedure").show();
                    } else {
                        $("#div-user-external-procedure").hide();
                    }
                    $("#UserExternalProcedureId").val(null).trigger("change");
                });
            }
        },
        procedureType: function () {

            if ($("#ProcedureType").val() == 50) {
                $("#ExternalUserId").prop('required', false);
                $("#UserExternalProcedureId").prop('required', false);
                $(".externo").hide();
                $(".interno").show();
            }
            if ($("#ProcedureType").val() == 51) {
                $("#ExternalUserId").prop('required', true);
                $("#UserExternalProcedureId").prop('required', true);
                $(".externo").show();
                $(".interno").hide();

                var btn = $('#btnSave').text();
                var ofBtn = btn.replace("Guardar como Borrador", "Enviar");
                $('#btnSave').text(ofBtn);
            }

            $("#ProcedureType").each(function (i, e) {
                $(e).select2({
                });
            }).on("change", function () {

                if ($("#ProcedureType").val() == 50) {
                    $("#ExternalUserId").prop('required', false);
                    $("#UserExternalProcedureId").prop('required', false);
                    $(".externo").hide();
                    $(".interno").show();
                    var str = $("input[name*='code']").val();
                    var code = str.replace("EXTE", "INTE");
                    $("input[name*='code']").val(code);

                    var btn = $('#btnSave').text();
                    var ofBtn = btn.replace("Enviar", "Guardar como Borrador");
                    $('#btnSave').text(ofBtn);

                } else {
                    $("#ExternalUserId").prop('required', true);
                    $("#UserExternalProcedureId").prop('required', true);
                    $(".externo").show();
                    $(".interno").hide();
                    var str = $("input[name*='code']").val();
                    var code = str.replace("INTE", "EXTE");
                    $("input[name*='code']").val(code);
                    $("#codep").text(code);

                    var btn = $('#btnSave').text();
                    var ofBtn = btn.replace("Guardar como Borrador", "Enviar");
                    $('#btnSave').text(ofBtn);
                }
            });
        },
        documentTypes: {
            init: function () {
                $("#DocumentTypeId").select2({
                    placeholder: "Seleccione una opción"
                });

                $("#DocumentTypeId").prop("disabled", true);

                $.ajax({
                    type: "GET",
                    url: ("/mesa-partes/tipos-documentos/todos").proto().parseURL()
                }).done(function (result) {
                    $("#DocumentTypeId").select2({
                        allowClear: true,
                        placeholder: "Seleccione una opción",
                        data: result
                    }).on("change", function () {
                        var form = $(this).closest("form");
                        var formElements = $(form).get(0).elements;
                        $(form).blockLoader()
                        $.ajax({
                            url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${formElements["DependencyVId"].value}&documentTypeId=${this.value}`.proto().parseURL()
                        }).always(function () {
                            $(form).unblock();
                        }).done(function (result) {
                            $("input[name*='code']").val(result.code);
                            $("#codep").text(result.code);
                        });
                    });
                    $("#DocumentTypeId").prop("disabled", false);
                    codeRelative.init();
                });
            }
        },
    };

    var event = {
        init: function () {

            $('input[type=radio][name=type]').change(function () {
                $("#ExternalUserId").empty();
            });
        }
    }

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
                var today = new Date();
                var dd = today.getDate();

                var mm = today.getMonth() + 1;
                var yyyy = today.getFullYear();
                if (dd < 10) {
                    dd = '0' + dd;
                }
                if (mm < 10) {
                    mm = '0' + mm;
                }
                today = dd + '/' + mm + '/' + yyyy;
                $("#EntryDate").val(today);
            }
        }
    };

    var form = {
        submit: function (formElement) {
            mApp.block(".m-content", { type: "loader", message: "Cargando" });

            var formData = new FormData($(formElement).get(0));

            $("#add-procedure input, select, textarea, .btn-submit").attr("disabled", true);
            if ($.isNumeric($("#UserExternalProcedureId").val())) {
                var indexproc = parseInt($("#UserExternalProcedureId").val());

                formData.append("UserExternalProcedureRequestViewModel.UserId", newexternalProcedureRequest[indexproc].UserId);
                formData.append("UserExternalProcedureRequestViewModel.DependencyId", newexternalProcedureRequest[indexproc].DependencyId);
                formData.append("UserExternalProcedureRequestViewModel.ExternalProcedureId", newexternalProcedureRequest[indexproc].ExternalProcedureId);

            }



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

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (result) {
                    window.location.href = `/dependencia/tramites/internos/usuarios`.proto().parseURL();
                })
                .fail(function (jqXHR, textStatus, errorThrown) {
                    var responseText = jqXHR.responseText;

                    if (responseText != "" && jqXHR.status == 400) {
                        toastr.error(responseText, _app.constants.toastr.title.error);
                    } else {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }

                    $("#add-procedure input, select, textarea, .btn-submit").attr("disabled", false);
                    mApp.unblock(".m-content");
                });
        }
    };

    var validate = {
        init: function () {
            $("#add-procedure").validate({
                rules: {
                    Pages: {
                        required: true,
                        min: 1
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    console.log("entro");

                    if (filesAdded.length == 0) {
                        swal({
                            title: "¿Está seguro?",
                            text: "No ha adjuntado ningún archivo. ¿Desea continuar?",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Guardar",
                            //confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    form.submit(formElement);
                                });
                            }
                        });
                    }
                    else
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
            event.init();
        }
    };

}();

var externalUser = function () {

    var private = {
        objects: {}
    };

    var datepicker = {
        init: function (element) {
            $(element).datepicker({
                //parentEl: "#create-modal .modal-body",
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker,
                endDate: "now"
            }).one("show", function () {
                if ($(element).val() === "") {
                    $(this).val("01/01/1990").datepicker("update").trigger("change");
                } else {
                    $(this).val($(element).val()).datepicker("update").trigger("change");
                }
            });
        }
    };

    var form = {
        submit: {
            create: function (formElement) {
                mApp.block(".modal-content", { type: "loader", message: "Cargando" });
                var formData = new FormData(formElement);

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .always(function (result) {
                        mApp.unblock(".modal-content");
                        $("#ExternalUserId").val(null).trigger("change");
                        $("#ExternalUserId").html("");
                        $("#ExternalUserId").append($("<option>", {
                            value: result.id,
                            text: result.fullName
                        })).trigger("change");
                    })
                    .done(function () {
                        $("#create-user-modal").modal("hide");
                        $('input[type=radio][name=type][value=1]').prop('checked', true);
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
                $("#create-user-modal").modal("show");
                $("#create-user-modal").one("hidden.bs.modal", function () {
                    private.objects["create-user-form"].resetForm();
                    document.getElementById('sImg').setAttribute('src', '');
                });
                datepicker.init("#create-user-form .birth-date-picker");
            }
        }
    };

    var validateRules = {
        PhoneNumber: {
            digits: true
        }
    };

    var validate = {
        init: function () {
            this.create.init();
        },
        create: {
            init: function () {
                private.objects["create-user-form"] = $("#create-user-form").validate({
                    rules: validateRules,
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
            $(".btn-add-external-user").on("click",
                function () {
                    form.load.create();
                });
        }
    };

    var select = {
        init: function () {
            this.documenttype.init();
        },
        documenttype: {
            init: function () {
                $(".document-type-select2")
                    .select2({});

                $(".document-type-select2").on("change", function (e) {

                    $("#create-user-modal").find("[name='DocumentNumber']").val("");

                    if ($("#DocumentType").val() == 1) {
                        $("#create-user-modal").find("[name='DocumentNumber']").attr("maxlength", 8);
                    }

                    if ($("#DocumentType").val() == 10) {
                        $("#lbName").empty();
                        $("#lbName").append("Razón Social");
                        $(".div_external_user_to_hide").addClass("d-none");

                        $("#create-user-modal").find("[name='PaternalSurname']").attr("disabled", true);
                        $("#create-user-modal").find("[name='MaternalSurname']").attr("disabled", true);
                        $("#create-user-modal").find("[name='BirthDate']").attr("disabled", true);
                        $("#create-user-modal").find("[name='PhoneNumber']").attr("disabled", true);
                        $("#create-user-modal").find("[name='WorkPosition']").attr("disabled", true);

                        $("#create-user-modal").find("[name='DocumentNumber']").attr("maxlength", 11);
                    } else {
                        $("#lbName").empty();
                        $("#lbName").append("Nombres");
                        $(".div_external_user_to_hide").removeClass("d-none");

                        $("#create-user-modal").find("[name='PaternalSurname']").attr("disabled", false);
                        $("#create-user-modal").find("[name='MaternalSurname']").attr("disabled", false);
                        $("#create-user-modal").find("[name='BirthDate']").attr("disabled", false);
                        $("#create-user-modal").find("[name='PhoneNumber']").attr("disabled", false);
                        $("#create-user-modal").find("[name='WorkPosition']").attr("disabled", false);

                        $("#create-user-modal").find("[name='DocumentNumber']").attr("maxlength", 15);
                    }
                });
            }
        },
    }
    return {
        init: function () {
            events.init();
            validate.init();
            select.init();
        }
    };

}();

var externalProcedureRequest = function () {

    var private = {
        objects: {}
    };

    var form = {
        submit: {
            create: function (formElement) {
                $("#request-form input, select, textarea, .btn-add-external-procedure").attr("disabled", true);
                mApp.block(".modal-content", { type: "loader", message: "Cargando" });

                var formElements = formElement.elements;
                newexternalProcedureRequest.push({
                    DependencyId: formElements["DependencyId"].value, UserId: formElements["UserId"].value, ExternalProcedureId: formElements["ExternalProcedureId"].value
                });
                var arrId = newexternalProcedureRequest.length > 0 ? newexternalProcedureRequest.length - 1 : newexternalProcedureRequest.length;

                //return;
                $.ajax({
                    type: 'GET',
                    url: ("/mesa-partes/expedientes-externos/generatedid/get").proto().parseURL(),

                })
                    .always(function (result) {
                        $("#request-form input, select, textarea, .btn-add-external-procedure").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        var procedureName = $("#ExternalProcedureId").select2("data")[0].text;
                        var dependency = $("#DependencyId").select2("data")[0].text;
                        var generatedid = 0;
                        if (result.items != null)
                            generatedid = result.items.generatedid;
                        $("#UserExternalProcedureId").val(null).trigger("change.select2").append($("<option>", {
                            value: arrId,
                            text: (`N: ${generatedid} - ${procedureName} - ${dependency}`)
                        })).trigger("change.select2");
                    })
                    .done(function () {
                        $("#request-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        $("#div-user-extrenal-procedure-select").show();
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
                var formElements = $("#request-form").get(0).elements;
                formElements["UserId"].value = $("#ExternalUserId").val();
                formElements["UserName"].value = $("#ExternalUserId").select2("data")[0].text;
                //  $("#request-form #ExternalProcedureId").val(null).trigger("change");
                $("#request-form #UserName").attr("disabled", true);

                $("#request-modal").modal("show");
                $("#request-modal").one("hidden.bs.modal", function () {
                    // private.objects["request-form"].resetForm();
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
            $(".btn-add-external-procedure").on("click",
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



//internal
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

                    var html = "";

                    if (result.showPreview) {
                        html += `<button title='Visualizar' type='button' data-path='${result.filePath}' class="document-preview btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-eye"></i></button> `;
                    }

                    html += ` <button data-id="${result.id}"  data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-delete" title="Eliminar"><i class ="la la-trash"></i></button>`;

                    return `<div class="table-options-section">${html}</div>`;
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

            private.objects["tbl-files"].on("click", ".document-preview", function () {
                var file = $(this).data("path");
                PDFObject.embed(file, "#pdf-viewer2");
                $("#preview-file-modal").modal("show");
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
                            isdatabase: true,
                            filePath: `/pdf/${data.items[i].path}`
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
                            isdatabase: false,
                            filePath: URL.createObjectURL(item),
                            showPreview: item.type == 'application/pdf'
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
                var filePath = $(this).data("path");

                private.objects["lst-files"].push({
                    id: signedDocumentId,
                    name,
                    isdatabase: false,
                    signedDocumentId,
                    filePath: filePath,
                    //showPreview: true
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

var userInternalProcedure = (function () {
    var private = {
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
                        }                    }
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
                            let id = $("#DependencyId").val(dependencyClaimId);
                            let text = $("#DependencyName").val();
                            var data = { id: id, text: text };
                            callback(data);
                        },
                        dropdownParent: dropdownParent
                    });
                });

                $(".dependency-select2-multiple").each(function (index, element) {
                    var jQueryElement = $(element);
                    var jQueryElementModalParent = jQueryElement.parents(".modal");
                    var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                    jQueryElement.select2({
                        ajax: {
                            data: function (params) {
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
                        dropdownParent: dropdownParent
                    });
                });

                $(".dependency-select2-multiple").val(null).trigger("change");
				/*$.ajax({
					url: (`/dependencia/dependencias/get`).proto().parseURL()
				}).done(function (data) {
					$(".dependency-select2").select2({
						placeholder: "Seleccione una Dependencia",
						minimumResultsForSearch: 0,
						data: data.items,
						initSelection: function (element, callback) {
							let id = $("#DependencyId").val();
							let text = $("#DependencyName").val();
							var data = { id: id, text: text };
							callback(data);
						}
					});
				});*/
                $(".user-select2").select2({ placeholder: "Seleccione un usuario" });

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
            }
        }
    };
    return {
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

                    for (var j = 0; j < insertFiles.length; j++) {
                        formData.append("DocumentFiles", insertFiles[j].file);
                    }

                    for (var j = 0; j < insertFiles.length; j++) {
                        formData.append(`SignedDocuments[${j}]`, insertFiles[j].signedDocumentId);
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
                    formData.append("Type", $("input[type=radio][name=type]:checked").val());
                    var url = document.activeElement.id === 'Send' ? element.action : element.action.replace('enviar', 'editar');
                    console.log("elemento");
                    console.log(element);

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
                }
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
                template += "<button class='btn btn-danger btn-sm m-btn--icon btn-delete' onclick='testingDeleteUserInternalProcedure(" + index + ")'><i class='la la-trash'></i></button>";
                return template;
            }
        }
    ]
}

var testDatatable = null;
var testDestinataries = [];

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
    if (index == 0) {
        var btn = $('#btnSave').text();
        var ofBtn = btn.replace("Enviar", "Guardar como Borrador");
        $('#btnSave').text(ofBtn);
    }
}

function testingMultipleCreate(element, event) {

    event.preventDefault();

    var formElements = element.elements;
    $("#user-internal-procedure-modal-create").modal("hide");

    var value = $("#user-internal-procedure-modal-create").find("input[name='addressee_cbk']:checked").val();

    var repeated = false;

    if (value == "1") {
        var dependencyId = formElements["DependencyId"].value != null ? formElements["DependencyId"].value : null;
        var userId = formElements["UserId"].value != null ? formElements["UserId"].value : null;

        for (var i = 0; i < testDestinataries.length; i++) {
            if (testDestinataries[i].DependencyId == dependencyId && testDestinataries[i].UserId == userId) {
                toastr.error("El destinatario ya existe", _app.constants.toastr.title.error);
                repeated = true;
                return;
            }
        }

        if (!repeated) {
            testDestinataries.push({
                DependencyId: dependencyId,
                DependencyName: $(formElements["DependencyId"]).select2('data').length != 0 ? $(formElements["DependencyId"]).select2('data')[0].text : "---",
                UserId: userId,
                UserName: $(formElements["UserId"]).select2('data').length != 0 ? $(formElements["UserId"]).select2('data')[0].text : "---"
            });
        }

       
    } else {
        var dependencies = $("#user-internal-procedure-modal-create").find("[name='DependenicesMultiple']").select2('data');

        for (var i = 0; i < testDestinataries.length; i++) {

            $.each(dependencies, function (index, value) {
                if (testDestinataries[i].DependencyId == value.id) {
                    toastr.error(`El destinatario ya existe`, _app.constants.toastr.title.error);
                    repeated = true;
                    return;
                }
            });
        }
        if (!repeated) {
            $.each(dependencies, function (index, value) {
                testDestinataries.push({
                    DependencyId: value.id,
                    DependencyName: value.text,
                    UserId: null,
                    UserName: "---"
                });
            });
        }
    }

    testingDatatable();

    var btn = $('#btnSave').text();
    var ofBtn = btn.replace("Guardar como Borrador", "Enviar");
    $('#btnSave').text(ofBtn);
}


var documentsSigned = {
    object: null,
    options: {
        ajax: {
            url: `/dependencia/tramites/internos/usuarios/documentos-firmados`,
            type: "GET"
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
                    template += `<button title='Agregar' type='button' data-name='${row.fileName}' data-id='${row.id}' data-path='/pdf/${row.filePath}' class="add-document-signed btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-plus"></i></button>`;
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
    console.log("uuidv4");
    return ([1e7] + -1e3 + -4e3 + -8e3 + -1e11).replace(/[018]/g, c =>
        (c ^ crypto.getRandomValues(new Uint8Array(1))[0] & 15 >> c / 4).toString(16)
    );
}

$(function () {
    record.init();
    externalUser.init();
    externalProcedureRequest.init();

    //internal
    referencesTable.init();
    filesTable.init();
    userInternalProcedure.init();
    testingDatatable();
    documentsSigned.init();

    $("#user-internal-procedure-modal-create").find("[name='addressee_cbk']").on("change", function () {
        var value = $("#user-internal-procedure-modal-create").find("input[name='addressee_cbk']:checked").val();

        if (value == "1") {
            $("#container_addressee_uniq").removeClass("d-none");
            $("#container_addressee_multiple").addClass("d-none");
        } else {
            $("#container_addressee_uniq").addClass("d-none");
            $("#container_addressee_multiple").removeClass("d-none");
        }

    })
});
