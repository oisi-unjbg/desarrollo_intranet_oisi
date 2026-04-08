var newDocument = function () {
    var form = {
        object: $("#new-act"),
        validate: function () {
            form.object.validate({
                rules: {
                    Number: {
                        required: true,
                        isResolutiveAct: true,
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

            if (dataTable.localData.length <= 0) {
                swal({
                    type: "error",
                    title: "Error!",
                    text: "Es necesario adjuntar por lo menos un archivo.",
                    confirmButtonText: "Aceptar"
                }).then(function (isConfirm) {
                    if (isConfirm) {
                        mApp.unblock("#new__portlet");
                    }
                });
                return;
            }

            var formData = new FormData($(formElement)[0]);

            for (var i = 0; i < dataTable.localData.length; i++) {
                formData.append(`Files[${i}].Name`, dataTable.localData[i].name);
                formData.append(`Files[${i}].File.FileWrapper`, dataTable.localData[i].file);
            }
            $.ajax({
                url: "/actos-resolutivos/nuevo",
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
                            location.href = '/actos-resolutivos';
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
                            location.href = '/actos-resolutivos';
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

    var inputMask = {
        init: function () {
            $("#Number").inputmask("mask", {
                "mask": "*****-20**-SEGE-UN/JBG"
            });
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
                endDate: "+0d",
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });

            $("#ShippingDate").datepicker({
                startDate: "+0d",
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
                    url: `/actos-resolutivos/dependencias`.proto().parseURL()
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
        init: function () {
            this.depdendency.init();
            this.resolutioncategory.init();
            this.sorter.init();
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
            })
        },
        init: function () {
            this.validate();
            this.onModalHide();
        }
    }

    return {
        init: function () {
            inputMask.init();
            select2.init();
            datepickers.init();
            form.init();
            loadDataTable();
            dataTable.init();
            modalToAddFiles.init();
        }
    };
}();

$(function () {
    newDocument.init();
});

