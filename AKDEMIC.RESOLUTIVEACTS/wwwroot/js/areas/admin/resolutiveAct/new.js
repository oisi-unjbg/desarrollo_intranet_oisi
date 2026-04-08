var newDocument = function () {

    var documentTemplates;

    var form = {
        object: $("#new-act"),
        validate: function () {
            form.object.validate({
                rules: {
                    Number: {
                        required: true,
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
            mApp.block("#new__portlet");

            var formData = new FormData($(formElement)[0]);

            formData.delete("files");

            for (var i = 0; i < dataTable.localData.length; i++) {
                formData.append(`Files[${i}].Name`, dataTable.localData[i].name);
                formData.append(`Files[${i}].File.FileWrapper`, dataTable.localData[i].file);
            }

            $.ajax({
                url: "/admin/actos-resolutivos/nuevo",
                type: "post",
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (e) {
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "Acta guardada satisfactoriamente.",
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
                })
                .always(function () {
                    mApp.unblock("#new__portlet");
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
            var inputMaskPlaceholder = $("#InputMaskPlaceholder").val();
            $("#Number").inputmask("mask", {
                "mask": inputMaskPlaceholder
            });
        }
    };

    var dataTable = {
        filesDataTable: null,
        localData: [],
        events: {
            reload: function () {
                dataTable.filesDataTable.reload();
            },
            init: function () {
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
                            var indexOf = dataTable.localData.indexOf(file);
                            dataTable.localData.splice(indexOf, 1);
                            dataTable.filesDataTable.row(trParent).remove().draw(false);
                        }
                    });
                });
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var loadDataTable = function () {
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
        dataTable.filesDataTable = $("#table_Files").DataTable(options);
        $("#table_Files_info").addClass("d-none");
        $("#table_Files_length").addClass("d-none");
    };

    var datepickers = {
        init: function () {
            $("#ResolutionDate").datepicker({
                endDate: '+0d',
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });

            $("#ShippingDate").datepicker({
                startDate: '+0d',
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
        toRoleName: {
            init: function () {
                $("#ToRoleName").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        type: {
            init: function () {
                $("#Type").select2({
                    minimumResultsForSearch: -1
                })

                $("#Type").on("change", function () {
                    var value = $(this).val();
                    if (value == "1") {
                        $(".label_number").text("Número de Acta");
                        $(".label_resolutiondate").text("Fecha de Acta");
                        $("#ResolutionCategoryId").attr("disabled", true);
                    } else {
                        $(".label_number").text("Número de Resolución");
                        $(".label_resolutiondate").text("Fecha de Resolución");
                        $("#ResolutionCategoryId").attr("disabled", false);
                    }
                })
            }
        },
        init: function () {
            this.depdendency.init();
            this.documentTemplate.init();
            this.sorter.init();
            this.toRoleName.init();
            this.type.init();
            this.resolutioncategory.init();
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
            });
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
                file: file
            };
            dataTable.localData.push(data);
            dataTable.filesDataTable.row.add([
                name,
                date,
                "<button type='button' data-id='" + data.Id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>"
            ]).draw(false);
            toastr.success("Archivo Agregado", "Hecho!");
            modalToAddFiles.modalObject.modal('hide');
        },
        onModalHide: function () {
            modalToAddFiles.modalObject.on('hide.bs.modal', function (e) {
                $("#form_add_file")[0].reset();
                modalToAddFiles.modalObject.find(".custom-file-label").text("");
            });
        },
        init: function () {
            this.validate();
            this.onModalHide();
        }
    };

    var summernote = {
        act: {
            object: null,
            init: function () {
                summernote.act.object = $("#Html").summernote({
                    height: 1122.52,
                });

                summernote.act.object.summernote('fontName', 'Arial');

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
        init: function () {
            this.onLoadTemplate();
        }
    }

    return {
        init: function () {
            summernote.init();
            inputMask.init();
            select2.init();
            datepickers.init();
            form.init();
            loadDataTable();
            dataTable.init();
            modalToAddFiles.init();
            events.init();
        }
    };
}();

$(function () {
    newDocument.init();
});

