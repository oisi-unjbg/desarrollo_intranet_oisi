var newexternalProcedureRequest = [];
var record = function () {

    var private = {
        objects: {},
        dependencyNames: {}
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
            $("#sDni").on("click",
                function () {

                    var doc = $("#Dni").val();

                    $.ajax({
                        type: "GET",
                        url: `/mesa-partes/usuarios-externos/reniec/${doc}`.proto().parseURL()
                        //url: `http://sistemas.unam.edu.pe:99/api/reniec/dni/get/` + doc
                    })
                        .always(function () {
                            mApp.unblock(".m-content");
                        })
                        .done(function (result) {
                            var formElements = $("#create-user-form").get(0).elements;

                            //formElements["Name"].value = result.datosPersona.prenombres;
                            //formElements["PaternalSurname"].value = result.datosPersona.apPrimer;
                            //formElements["MaternalSurname"].value = result.datosPersona.apSegundo;

                            formElements["Name"].value = result.name;
                            formElements["PaternalSurname"].value = result.paternalSurname;
                            formElements["MaternalSurname"].value = result.maternalSurname;

                            //document.getElementById('sImg').setAttribute('src', 'data:image/png;base64,' + result.datosPersona.foto);
                            document.getElementById('sImg').setAttribute('src', 'data:image/png;base64,' + result.picture);

                            //result.datosPersona.foto
                            datepicker.init("#create-form .birth-date-picker");
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                });

            $("#Dni").change(function () {
                if ($(this).val().length == 8) {
                    $("#sDni").attr("disabled", false)
                } else {
                    $("#sDni").attr("disabled", true)
                }
            });

            $("#Dni").keypress(function () {
                if ($(this).val().length == 7) {
                    $("#sDni").attr("disabled", false)
                }
            });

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
            this.dependencies.init();
            this.documentaryRecordTypes.init();
            this.recordDocumentTypes.init();
            this.recordSubjectTypes.init();
            this.externalUsers.init();
            this.userExternalProcedures.init();
            this.externalProcedures.init();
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
        dependencies: {
            init: function () {
                this.ajax();
            },
            ajax: function () {
                $("#DependencyId").select2({
                    allowClear: true,
                    placeholder: "Dependencia",
                    ajax: {
                        url: ("/mesa-partes/dependencias/select2/get").proto().parseURL(),
                        delay: 1000
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 0
                });
            }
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
                    });

                    $("#DocumentTypeId").prop("disabled", false);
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

                    if ($("#RecordSubjectTypeId option").length > 1) {
                        $("#RecordSubjectTypeId").val($("#RecordSubjectTypeId option")[1].value).trigger("change.select2");
                    }
                    $("#RecordSubjectTypeId").prop("disabled", false);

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
                $("#UserExternalProcedureId").select2({
                    allowClear: true,
                    placeholder: "Buscar por Número de Trámite",
                    ajax: {
                        url: ("/mesa-partes/expedientes-externos/tramites-externos/usuario/buscar").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                externalUserId: $("#ExternalUserId").val(),
                                searchValue: params.term
                            };
                        },
                        processResults: function (result) {
                            return {
                                results: $.map(result,
                                    function (item) {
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
            $("#RecordFiles").attr("disabled", true);
            var formData = new FormData($(formElement).get(0));

            for (var j = 0; j < private.objects["lst-files"].length; j++) {
                formData.append("RecordFiles", private.objects["lst-files"][j].file);
            }

            $("#add-record input, select, textarea, .btn-submit").attr("disabled", true);
            if ($.isNumeric($("#UserExternalProcedureId").val())) {
                var indexproc = parseInt($("#UserExternalProcedureId").val());

                formData.append("UserExternalProcedureRequestViewModel.UserId", newexternalProcedureRequest[indexproc].UserId);
                formData.append("UserExternalProcedureRequestViewModel.DependencyId", newexternalProcedureRequest[indexproc].DependencyId);
                formData.append("UserExternalProcedureRequestViewModel.ExternalProcedureId", newexternalProcedureRequest[indexproc].ExternalProcedureId);
            }

            formData.append("Type", $("input[type=radio][name=type]:checked").val());
            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (result) {
                    location.href = (`/mesa-partes/expedientes-externos/${result.id}/detalle`).proto().parseURL();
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

    return {
        init: function () {
            events.init();
            validate.init();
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
                        var dependency = $("#DependencyId").select2("data")[0].text;
                        var procedureName = $("#ExternalProcedureId").select2("data")[0].text;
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

$(function () {
    record.init();
    externalUser.init();
    externalProcedureRequest.init();
});
