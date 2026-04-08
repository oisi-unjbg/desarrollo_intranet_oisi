var editDocument = function () {
    var form = {
        object: $("#edit-act"),
        validate: function () {
            form.object.validate({
                rules: {
                    Number: {
                        required: true,
                        isResolutiveAct: true
                    },
                    ResolutionDate: {
                        required: true
                    },
                    SorterId: {
                        required: true
                    },
                    DependencyId: {
                        required: true
                    },
                    Matter: {
                        required: true,
                        maxlength: 100
                    },
                    Description: {
                        maxlength: 800
                    },
                    ResolutionCategoryId: {
                        required: true
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        },
        submit: function (formElement) {
            mApp.block("#edit__portlet");

            var formData = new FormData($(formElement)[0]);

            formData.delete("files");

            for (var i = 0; i < dataTable.localData.length; i++) {
                formData.append(`Files[${i}].Id`, dataTable.localData[i].Id);
                formData.append(`Files[${i}].Name`, dataTable.localData[i].name);
                formData.append(`Files[${i}].File.FileWrapper`, dataTable.localData[i].file);
                formData.append(`Files[${i}].ToDo`, dataTable.localData[i].ToDo);
            }

            $.ajax({
                url: "/admin/actos-resolutivos/editar",
                type: "post",
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (e) {
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "Acta actualizada satisfactoriamente.",
                        confirmButtonText: "Aceptar"
                    }).then(function (isConfirm) {
                        if (isConfirm) {
                            location.href = '/admin/actos-resolutivos';
                        }
                    });
                }).fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Aceptar",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                }).
                always(function () {
                    mApp.unblock("#edit__portlet");
                });
        },
        events: {
            init: function () {
                $("#btn-back").click(function () {
                    swal({
                        type: "error",
                        title: "Saldrá de la página.",
                        text: "¿Seguro que desea salir?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                    }).then(function (isConfirm) {
                        if (isConfirm.value) {
                            location.href = '/admin/actos-resolutivos';
                        }
                    });
                });
            }
        },
        init: function () {
            form.validate();
            form.events.init();
        }
    };

    var inputMask = {
        init: function () {
            //$("#Number").inputmask("mask", {
            //    "mask": "*****-20**-SEGE-UN/JBG"
            //});
        }
    };

    var dataTable = {
        objectDataTable: null,
        localData: [],
        events: {
            getData: function () {
                $.ajax({
                    url: `/admin/actos-resolutivos/${$("#Id").val()}/get-files`,
                    type: "get"
                })
                    .done(function (data) {
                        $.each(data, function (i, value) {
                            var data = {
                                Id: value.id,
                                name: value.name,
                                date: value.uploadDate,
                                file: value.urlFile,
                                ToDo: 0,
                                isNew: false
                            };
                            var rowButtons = "";
                            rowButtons += "<button title='Descargar' type='button' data-id='" + data.Id + "' class='mr-1 btn btn-info btn-sm m-btn m-btn--icon btn-download'><i class='la la-download'></i></button>";
                            rowButtons += "<button title='Eliminar' type='button' data-id='" + data.Id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";

                            dataTable.objectDataTable.row.add([
                                value.name,
                                value.uploadDate,
                                rowButtons
                            ]).draw(false);
                            dataTable.localData.push(data);
                        });
                        mApp.unblock($("#table_Files"));
                    });
            },
            onDownload: function () {
                form.object.on("click", ".btn-download", function () {
                    var id = $(this).data("id");
                    var url = "/descargar/actos-resolutivos/archivo/" + id;
                    window.open(url, '_blank');
                });
            },
            onDelete: function () {
                form.object.on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    var trParent = $(this).parent().parent();
                    swal({
                        type: "error",
                        title: "Elimnará el archivo.",
                        text: "¿Seguro que desea eliminar el archivo seleccionado?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                    }).then(function (isConfirm) {
                        if (isConfirm.value) {

                            var file = dataTable.localData.filter((v) => v.Id === id)[0];
                            if (file.isNew) {
                                var indexOf = dataTable.localData.indexOf(file);
                                dataTable.localData.splice(indexOf, 1);
                            } else {
                                file.ToDo = 3;
                            }

                            dataTable.objectDataTable
                                .row(trParent)
                                .remove()
                                .draw(false);
                        }
                    });
                })
            },
            loadDataTable: function () {
                var options = {
                    dom: "<'top'i>rt<'bottom'lp><'clear'>",
                    language: {
                        "sProcessing": "<div class='m-blockui' style='display: inline; background: none; box-shadow: none;'><span>Cargando...</span><span><div class='m-loader  m-loader--brand m-loader--lg'></div></span></div>",
                        "sLengthMenu": "Mostrar _MENU_ registros",
                        "sZeroRecords": "No se encontraron resultados",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
                        "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
                        "sInfoFiltered": "(filtrado de _MAX_ registros)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "<i class='la la-angle-double-left'></i>",
                            "sLast": "<i class='la la-angle-double-right'></i>",
                            "sNext": "<i class='la la-angle-right'></i>",
                            "sPrevious": "<i class='la la-angle-left'></i>"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    lengthMenu: [10, 25, 50],
                    orderMulti: false,
                    pagingType: "full_numbers",
                    processing: true,
                    responsive: true,
                    serverSide: false
                };
                dataTable.objectDataTable = $("#table_Files").DataTable(options);
                $("#table_Files_info").addClass("d-none");
                $("#table_Files_length").addClass("d-none");
                dataTable.events.getData();
            },
            init: function () {
                this.loadDataTable();
                this.onDelete();
                this.onDownload();
            }
        },
        init: function () {
            mApp.block("#table_Files", {
                message: "Cargando Archivos...",
                size: "lg"
            });
            this.events.init();
        }
    };

    var modalToAddFiles = {
        modalObject: $("#modal-add-file"),
        formObject: $("#form_add_file"),
        validate: function () {
            modalToAddFiles.formObject.validate({
                rules: {
                    name: {
                        required: true
                    },
                    file: {
                        required: true
                    }
                },
                submitHandler: function (f, e) {
                    e.preventDefault();
                    modalToAddFiles.uploadImage();
                }
            })
        },
        uploadImage: function () {
            var name = modalToAddFiles.modalObject.find("[name='name']").val();
            var file = modalToAddFiles.modalObject.find("[name='file']")[0].files[0];
            var today = new Date();
            var date = today.getDate() + "-" + (today.getMonth() + 1) + "-" + today.getFullYear();
            var data = {
                Id: dataTable.localData.length,
                name: name,
                date: date,
                file: file,
                ToDo: 1,
                isNew: true
            };
            dataTable.localData.push(data);
            dataTable.objectDataTable.row.add([
                name,
                date,
                "<button type='button' data-id='" + data.Id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>"
            ]).draw(false);

            toastr.success("Archivo Agregado", "Hecho!");
            //dataTable.objectDataTable.destroy();
            //dataTable.events.loadDataTable();
            modalToAddFiles.modalObject.modal('hide');
        },
        onModalHide: function () {
            modalToAddFiles.modalObject.on('hide.bs.modal', function (e) {
                $("#form_add_file")[0].reset();
                modalToAddFiles.modalObject.find(".custom-file-label").text("");
            })
        },
        init: function () {
            this.validate();
            this.onModalHide();
        }
    };

    var datepickers = {
        init: function () {
            $("#ResolutionDate").datepicker({
                endDate: '+0d',
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    var select2 = {
        depdendency: {
            init: function () {
                $.ajax({
                    url: `/get-dependencias-emisoras/select2`.proto().parseURL()
                }).done(function (data) {
                    data.filter((v) => v.id === $("#depenId").val())[0].selected = true;
                    $("#DependencyId").select2({
                        placeholder: "Seleccione dependencia",
                        minimumResultsForSearch: 1,
                        allowClear: true,
                        data: data
                    });
                });
            }
        },
        sorter: {
            init: function () {
                $.ajax({
                    url: `/get-clasificadores`.proto().parseURL()
                }).done(function (data) {
                    data.filter((v) => v.id === $("#sorterInputId").val())[0].selected = true;
                    $("#SorterId").select2({
                        placeholder: "Seleccione clasificador",
                        minimumResultsForSearch: 1,
                        allowClear: true,
                        data: data
                    });
                });
            }
        },
        resolutioncategory: {
            init: function () {
                $.ajax({
                    url: `/get-categorias-resolucion`.proto().parseURL()
                }).done(function (data) {
                    data.filter((v) => v.id === $("#categoryInputId").val())[0].selected = true;
                    $("#ResolutionCategoryId").select2({
                        placeholder: "Seleccione categoria de resolución",
                        minimumResultsForSearch: 1,
                        allowClear: true,
                        data: data
                    });
                });
            }
        },
        documentTemplate: {
            init: function () {
                $.ajax({
                    url: `/get-plantillas/select2`
                })
                    .done(function (e) {
                        documentTemplates = e;
                        $("#document_template_select").select2({
                            placeholder: "Seleccionar una plantilla",
                            allowClear: true,
                            data: e
                        });

                        $("#document_template_select").val(null).trigger("change");
                    })
            }
        },
        init: function () {
            this.depdendency.init();
            this.sorter.init();
            this.resolutioncategory.init();
            this.documentTemplate.init();
        }
    };

    var summernote = {
        act: {
            object: null,
            init: function () {
                summernote.act.object = $("#Html").summernote({
                    height: 1122.52,
                });

                //summernote.act.object.summernote('fontName', 'Arial');

                $('.note-frame').addClass('note-document');
                $('.note-editing-area').addClass('a4');
            }
        },
        init: function () {
            summernote.act.init();
        }
    }

    var events = {
        onLoadTemplate: function () {
            $("#load_template").on("click", function () {

                var templateId = $("#document_template_select").val();
                if (templateId == null || templateId == "") {
                    toastr.info("Es necesario seleccionar una plantilla.", "información!");
                    return;
                }

                var template = documentTemplates.filter((v) => v.id == templateId);

                if (template != null && template.length) {

                    summernote.act.object.summernote("code", template[0].html);
                }
                else {
                    toastr.info("No se encontró la plantilla seleccionada.", "información!");
                    return;
                }
            });
        
        },
        onEmmit: function () {
            $("#emmit_finished_btn").on("click", function () {
                var id = $("#Id").val();

                swal({
                    type: "warning",
                    title: "Emitirá el documento.",
                    text: "¿Seguro que desea emitirla?.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                }).then(function (isConfirm) {
                    if (isConfirm.value) {

                        mApp.block("#edit__portlet");

                        $.ajax({
                            url: `/admin/actos-resolutivos/${id}/finalizar`,
                            type: "POST"
                        })
                            .done(function () {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Acta emitida con éxito.",
                                    allowOutsideClick: false,
                                    confirmButtonText: "Aceptar"
                                }).then(function (isConfirm) {
                                    if (isConfirm) {
                                        window.location.reload();
                                    }
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                                mApp.unblock("#edit__portlet");
                            })
                    }
                });
            })
        },

        onAccept: function () {
            $("#accept_document").on("click", function () {
                var id = $("#Id").val();

                swal({
                    type: "warning",
                    title: "Aceptará el documento.",
                    text: "¿Seguro que desea aprobarlo?.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                }).then(function (isConfirm) {
                    if (isConfirm.value) {

                        mApp.block("#edit__portlet");

                        $.ajax({
                            url: `/admin/actos-resolutivos/${id}/aprobar`,
                            type: "POST"
                        })
                            .done(function () {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Acta aceptada con éxito.",
                                    allowOutsideClick: false,
                                    confirmButtonText: "Aceptar"
                                }).then(function (isConfirm) {
                                    if (isConfirm) {
                                        window.location.reload();
                                    }
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                                mApp.unblock("#edit__portlet");
                            })
                    }
                });
            });
        },
        onSendToDirector: function () {
            $("#send_director_btn").on("click", function () {
                var id = $("#Id").val();

                swal({
                    type: "warning",
                    title: "Enviará el documento.",
                    text: "¿Seguro que desea enviar el documento?.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                }).then(function (isConfirm) {
                    if (isConfirm.value) {

                        mApp.block("#edit__portlet");

                        $.ajax({
                            url: `/admin/actos-resolutivos/${id}/enviar-director`,
                            type: "POST"
                        })
                            .done(function () {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Acta enviada con éxito.",
                                    allowOutsideClick: false,
                                    confirmButtonText: "Aceptar"
                                }).then(function (isConfirm) {
                                    if (isConfirm) {
                                        window.location.reload();
                                    }
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                                mApp.unblock("#edit__portlet");
                            })
                    }
                });
            })
        },
        onDeny: function () {
            $("#deny_document").on("click", function () {
                var id = $("#Id").val();
                mApp.block("#edit__portlet");

                swal({
                    type: "warning",
                    title: "Denegará el documento.",
                    text: "¿Seguro que desea denegarlo?.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true,
                }).then(function (isConfirm) {
                    if (isConfirm.value) {

                        mApp.block("#edit__portlet");

                        $.ajax({
                            url: `/admin/actos-resolutivos/${id}/denegar`,
                            type: "POST"
                        })
                            .done(function () {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    allowOutsideClick: false,
                                    text: "Acta denegada con éxito.",
                                    confirmButtonText: "Aceptar"
                                }).then(function (isConfirm) {
                                    if (isConfirm) {
                                        window.location.reload();
                                    }
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                                mApp.unblock("#edit__portlet");
                            })
                    }
                });
            })
        },
        init: function () {
            this.onLoadTemplate();
            this.onAccept();
            this.onDeny();
            this.onEmmit();
            this.onSendToDirector();
        }
    }

    return {
        init: function () {
            inputMask.init();
            form.init();
            datepickers.init();
            select2.init();
            modalToAddFiles.init();
            dataTable.init();
            summernote.init();
            events.init();
        }
    };
}();

$(() => editDocument.init());