var indexDocument = function () {
    var dataTable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/actos-resolutivos/get`.proto().parseURL(),
            data: function (data) {
                data.numberOfAct = $("#number").val();
                data.matter = $("#matter").val();
                data.dependencyId = $("#dependencyId").val();
                data.date = $("#date").val();
            },
            pageLength: 10,
            order: [[2, "desc"]],
            orderable: [],
            columns: [
                {
                    data: "number",
                    title: "Número"
                },
                {
                    data: "matter",
                    title: "Asunto"
                },
                {
                    data: "sorter.name",
                    title: "Clasificador"
                },
                {
                    data: "resolutionFormattedDate",
                    title: "Fec. Resolución"
                },
                {
                    data: "dependency.name",
                    title: "Dependencia"
                },
                {
                    targets: -1,
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (row) {
                        var tmp = "";
                        tmp += '<div class="dropdown ml-1"><a href="#" class="btn m-btn m-btn--hover-accent m-btn--icon m-btn--icon-only m-btn--pill" data-toggle="dropdown"><i class="la la-ellipsis-h"></i></a><div class="dropdown-menu dropdown-menu-right">';
                        tmp += `<a data-id=${row.id} class="dropdown-item btn-view" data-toggle='modal' data-target='#modal-datatable-file' href="javascript:;"><i class="la la-folder"></i>Archivos Adjuntos</a>`;
                        tmp += `<a data-id=${row.id} class="dropdown-item btn-delete" href="javascript:;"><i class="la la-trash"></i>Eliminar</a>`;
                        tmp += '</div>';
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-secondary btn-sm m-btn--icon btn-edit'><i class='la la-edit'></i></button>";
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-print'><i class='la la-print'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        reloadTable: function () {
            dataTable.object.ajax.reload();
        },
        searchForm: {
            object: $("#form_search"),
            events: {
                number: {
                    onChange: function () {
                        dataTable.searchForm.object.find("[name='number']").doneTyping(function () {
                            dataTable.reloadTable();
                        });
                    }
                },
                matter: {
                    onChange: function () {
                        dataTable.searchForm.object.find("[name='matter']").doneTyping(function () {
                            dataTable.reloadTable();
                        });
                    }
                },
                dependency: {
                    onChange: function () {
                        dataTable.searchForm.object.find("[name='dependencyId']").on("change", function () {
                            dataTable.reloadTable();
                        });
                    }
                },
                date: {
                    onChange: function () {
                        dataTable.searchForm.object.find("[name='date']").on("change", function () {
                            dataTable.reloadTable();
                        });
                    }
                }
            },
            init: function () {
                this.events.number.onChange();
                this.events.matter.onChange();
                this.events.dependency.onChange();
                this.events.date.onChange();
            }
        },
        events: {
            onDelete: function () {
                $(".main_acts_portlet").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará el registro seleccionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                    }).then(function (isConfirm) {
                        if (isConfirm.value) {
                            mApp.block(".main_acts_portlet");
                            $.ajax({
                                url: `/actos-resolutivos/${id}/eliminar`,
                                type: "get"
                            }).done(function () {
                                dataTable.reloadTable();
                                swal({
                                    type: "success",
                                    title: "Hecho!",
                                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: "El registro fue eliminado satisfactoriamente."
                                });
                            }).fail(function (jqXHR) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            }).always(function () {
                                mApp.unblock(".main_acts_portlet");
                            });
                        }
                    });
                });
            },
            onEdit: function () {
                $(".main_acts_portlet").on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    window.location.href = `/actos-resolutivos/${id}/editar`;
                });
            },
            onView: function () {
                $(".main_acts_portlet").on("click", ".btn-view", function () {
                    var id = $(this).data("id");
                    $("#documentId").val(id);
                    filesModal.dataTable.reloadTable();
                });
            },
            onPrint: function () {
                $(".main_acts_portlet").on("click", ".btn-print", function () {
                    var id = $(this).data("id");
                    var url = `/actos-resolutivos/${id}/imprimir`;
                    window.open(url, '_blank');
                });
            },
            init: function () {
                this.onDelete();
                this.onEdit();
                this.onView();
                this.onPrint();
            }
        },
        init: function () {
            dataTable.options.order = [[5, "DESC"]];
            dataTable.object = $("#documents-datatable").DataTable(dataTable.options);
            dataTable.events.init();
            this.searchForm.init();
        }
    };

    var filesModal = {
        object: $("#modal-datatable-file"),
        dataTable: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/actos-resolutivos/get-files`.proto().parseURL(),
                data: function (data) {
                    data.id = $("#documentId").val();
                },
                pageLength: 10,
                orderable: [],
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "uploadFormattedDate",
                        title: "Fec. Subida"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tmp = "";
                            tmp += "<button type='button' data-id='" + row.id + "' class='btn btn-secondary btn-sm m-btn m-btn--icon btn-download'><span><i class='la la-angle-double-down'></i><span>Descargar</span></span></button> ";
                            return tmp;
                        }
                    }
                ]
            }),
            reloadTable: function () {
                filesModal.dataTable.object.ajax.reload();
            },
            events: {
                onDowload: function () {
                    filesModal.object.on("click", ".btn-download", function () {
                        var id = $(this).data("id");
                        var url = `/descargar/actos-resolutivos/archivo/${id}`;
                        window.open(url, '_blank');
                    });
                },
                onHide: function () {
                    filesModal.object.on("hide.bs.modal", function (e) {
                        $("#documentId").val('');
                        filesModal.dataTable.reloadTable();
                    });
                },
                init: function () {
                    this.onDowload();
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();
                filesModal.dataTable.object = $("#files-datatable").DataTable(filesModal.dataTable.options);
            }
        },
        init: function () {
            this.dataTable.init();
        }
    };

    var select2 = {
        init: function () {
            $.ajax({
                url: `/actos-resolutivos/dependencias`.proto().parseURL()
            }).done(function (data) {
                dataTable.searchForm.object.find("[name='dependencyId']").select2({
                    placeholder: "Seleccione dependencia",
                    minimumResultsForSearch: 1,
                    allowClear: true,
                    data: data
                });
            });
        }
    };

    var datepickers = {
        init: function () {
            dataTable.searchForm.object.find("[name='date']").datepicker({
                endDate: '+0d',
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    return {
        init: function () {
            select2.init();
            datepickers.init();
            dataTable.init();
            filesModal.init();
        }
    };
}();

$(function () {
    indexDocument.init();
});