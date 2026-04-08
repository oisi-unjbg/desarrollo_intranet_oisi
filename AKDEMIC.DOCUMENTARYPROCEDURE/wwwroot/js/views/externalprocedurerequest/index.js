var index = function () {

    var SearchedUser = false;

    var form = {
        main: {
            object: $("#main_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();

                    if (!SearchedUser) {
                        toastr.warning("Debe buscar el documento ingresado..");
                        return;
                    }

                    var formData = new FormData(formElement);

                    for (var i = 0; i < datatable.documents.data.length; i++) {
                        formData.append(`Files[${i}].Name`, datatable.documents.data[i].name);
                        formData.append(`Files[${i}].File`, datatable.documents.data[i].file);
                    }

                    mApp.block("#main_form", {
                        message: "Enviando formulario..."
                    });

                    $.ajax({
                        url: `/solicitud-tramite-externo/enviar`,
                        type: "post",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {

                            $.fileDownload(`/solicitud-tramite-externo/get-pdf/${e}`, {
                                httpMethod: 'GET', successCallback: function () {

                                },
                                failCallback: function (responseHtml, url) {
                                    responseHtml = responseHtml.replace(`<pre style="word-wrap: break-word; white-space: pre-wrap;">`, "");
                                    responseHtml = responseHtml.replace(`</pre>`, "");
                                    toastr.error(responseHtml, "Error");
                                }
                            });

                            setTimeout(() => {
                                mApp.unblock("#main_form");

                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Solicitud enviada con éxito.",
                                    confirmButtonText: "Aceptar",
                                    allowOutsideClick: false
                                }).then((result) => {
                                    window.location.href = "/tramites/usuarios/buscar"
                                })
                            }, 1000);
                        })
                        .fail(function (e) {
                            mApp.unblock("#main_form");

                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        })
                }
            })
        }
    }

    var datatable = {
        documents: {
            object: null,
            number: 1,
            data: [],
            options: {
                lengthMenu: [10, 25, 50],
                orderMulti: false,
                pagingType: "full_numbers",
                processing: true,
                responsive: true,
                serverSide: false,
                columns: [
                    { title: "Nombre" },
                    { title: "Tamaño" },
                    { title: "Opciones" }
                ]
            },
            events: {
                onAdd: function () {
                    $("#document_attach").on("change", function (e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;

                        // FileReader support
                        if (FileReader && files && files.length) {

                            $.each(files, function (index, item) {

                                if (item.size > MaxFileSizeBytes) {
                                    toastr.error(`El archivo no debe superar los ${MaxFileSizeMB}MB.`, "Error!");
                                    return;
                                }

                                var document = {
                                    id: datatable.documents.number,
                                    name: item.name,
                                    size: item.size,
                                    file: item
                                }

                                datatable.documents.number += 1;

                                datatable.documents.data.push(document);

                                datatable.documents.object.row.add([
                                    document.name,
                                    _app.modules.file.getFormattedFileSize(document.size),
                                    `<button type="button" data-id="${document.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`
                                ]).draw(false);
                            });

                            $("#document_attach").val(null);
                            $("#document_attach").next().html("Seleccione los documentos");
                        }
                    })
                },
                onDelete: function () {
                    $("#tbl-files").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        var trParent = $(this).parent().parent();
                        var document = datatable.documents.data.filter((v) => v.id === id)[0];
                        var indexOf = datatable.documents.data.indexOf(document);
                        datatable.documents.data.splice(indexOf, 1);

                        datatable.documents.object.row(trParent).remove().draw(false);
                    });
                },
                init: function () {
                    this.onAdd();
                    this.onDelete();
                }
            },
            init: function () {
                datatable.documents.object = $("#tbl-files").DataTable(datatable.documents.options);
                datatable.documents.events.init();
            }
        },
        init: function () {
            datatable.documents.init();
        }
    }

    var select = {
        externalProcedures: {
            load: function () {
                $.ajax({
                    url: `/get-tramites-externos-select`
                })
                    .done(function (e) {
                        $("#ExternalProcedureId").select2({
                            data: e,
                            placeholder: "Seleccionar trámite"
                        }).val(null).trigger("change");
                    })
            },
            init: function () {
                select.externalProcedures.load();
            }
        },
        recordSubjectTypes: {
            load: function () {
                $.ajax({
                    url: `/tipos-documento-select`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#DocumentTypeId").select2({
                            data: e,
                            placeholder: "Seleccionar tipo de documento..."
                        }).val(null).trigger("change");
                    })
            },
            init: function () {
                select.recordSubjectTypes.load();
            }
        },
        recordDocumentTypes: {
            load: function () {
                $.ajax({
                    url: `tipos-asunto-select`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#RecordSubjectTypeId").select2({
                            data: e,
                            placeholder: "Seleccionar asunto..."
                        }).val(null).trigger("change");
                    })
            },
            init: function () {
                select.recordDocumentTypes.load();
            }
        },
        documentType: {
            load: function () {
                $("#ExternalUser_DocumentType").select2();
            },
            events: {
                onChange: function () {
                    $("#ExternalUser_DocumentType").on("change", function () {
                        var value = $(this).val();

                        $("#ExternalUser_Document").val(null).trigger("change");

                        if (value == "2") {
                            $("#ExternalUser_Document").attr("maxlength", 8);
                            $("#row-dni").removeClass("d-none");
                            $("#row-ruc").addClass("d-none");

                            $("#row-ruc").find(":input").prop('required', false);
                            $("#row-dni").find(":input").prop('required', true);
                        }
                        else {
                            $("#ExternalUser_Document").attr("maxlength", 11);
                            $("#row-dni").addClass("d-none");
                            $("#row-ruc").removeClass("d-none");

                            $("#row-ruc").find(":input").prop('required', true);
                            $("#row-dni").find(":input").prop('required', false);
                        }
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            select.externalProcedures.init();
            select.recordSubjectTypes.init();
            select.recordDocumentTypes.init();
            select.documentType.init();
        }
    }

    var events = {
        onSearchExternalUser: function () {
            $("#btn_search_external_user").on("click", function () {
                var $btn = $(this);
                var document = $("#ExternalUser_Document").val();
                var documentType = $("#ExternalUser_DocumentType").val();

                if (document == null || document == undefined || document.length < 5) {
                    toastr.warning("Ingresar un número de documento válido.", "Información");
                    return;
                }

                $btn.addLoader();

                $.ajax({
                    url: `/get-usuario-externo`,
                    data: {
                        document: document,
                        documentType: documentType
                    }
                })
                    .done(function (data) {

                        $("#ExternalUser_ExternalUserId").val(null);

                        if (data == null) {
                            toastr.info("No se encontró el número de documento.", "Información");

                            $("#ExternalUser_DocumentType").val(documentType).trigger("change").attr("disabled", false);
                            $("#ExternalUser_Name").val(null).attr("disabled", false);
                            $("#ExternalUser_PaternalSurname").val(null).attr("disabled", false);
                            $("#ExternalUser_MaternalSurname").val(null).attr("disabled", false);
                            $("#ExternalUser_PhoneNumber").val(null).attr("disabled", false);
                            $("#ExternalUser_Email").val(null).attr("disabled", false);
                            $("#ExternalUser_Address").val(null).attr("disabled", false);
                            $("#ExternalUser_BusinessName").val(null).attr("disabled", false);

                        } else {
                            console.log(data);
                            $("#ExternalUser_ExternalUserId").val(data.id);

                            $("#ExternalUser_DocumentType").val(data.documentType).trigger("change").attr("disabled", true);
                            $("#ExternalUser_Name").val(data.name).attr("disabled", true);
                            $("#ExternalUser_PaternalSurname").val(data.paternalSurname).attr("disabled", true);
                            $("#ExternalUser_MaternalSurname").val(data.maternalSurname).attr("disabled", true);
                            $("#ExternalUser_PhoneNumber").val(data.phoneNumber).attr("disabled", true);
                            $("#ExternalUser_Email").val(data.email).attr("disabled", true);
                            $("#ExternalUser_Address").val(data.phoneNumber).attr("disabled", true);
                            $("#ExternalUser_BusinessName").val(data.businessName).attr("disabled", true);
                            $("#ExternalUser_Document").val(data.documentNumber).attr("disabled", true);

                        }

                        SearchedUser = true;
                    })
                    .always(function () {
                        $btn.removeLoader();
                    })
            })
        },
        init: function () {
            this.onSearchExternalUser();
        }
    }

    return {
        init: function () {
            events.init();
            select.init();
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});