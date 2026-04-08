var InitApp = function () {
    var datatable = {
        computers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/computadoras/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.brand = $("#brand_input").val();
                        data.start_year = $("#start_year").val();
                        data.end_year = $("#end_year").val();
                        data.status = $("#select_status").val();
                        data.start_purchase = $("#start_purchase_date").val();
                        data.end_purchase = $("#end_purchase_date").val();
                        data.start_createdat = $("#start_createdat").val();
                        data.end_createdat = $("#end_createdat").val();
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ],
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código Patrimonial",
                        data: "code"
                    },
                    {
                        title: "Marca",
                        data: "brand"
                    },
                    {
                        title: "Modelo",
                        data: "model"
                    },
                    {
                        title: "Año del Modelo",
                        data: "yearModel"
                    },
                    {
                        title: "Vencimiento Garantía",
                        data: "warrantyExpirationDate"
                    },
                    {
                        title: "Fecha de Compra",
                        data: "purchaseDate"
                    },
                    {
                        title: "Estado",
                        data: "state"
                    },
                    {
                        title: "Proveedor",
                        data: "computerSupplier"
                    },
                    {
                        title: "Dependencia",
                        data: "dependency"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                            //Edit
                            template += "<button ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                            //Delete
                            template += "<button ";
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            //Hardware
                            template += "<button ";
                            template += "class='btn btn-secondary ";
                            template += "m-btn btn-sm m-btn--icon btn-hardware' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Hardware</span></span></button> ";
                            //Software
                            template += "<button ";
                            template += "class='btn btn-secondary ";
                            template += "m-btn btn-sm m-btn--icon btn-software' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Software</span></span></button> ";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    var url = `/admin/computadoras/editar?id=${id}`;
                    window.location.href = url;
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    modal.delete(id);
                });

                $("#data-table").on('click', '.btn-hardware', function () {
                    var id = $(this).data("id");
                    window.location.href = `${location.pathname}/${id}/hardware`;
                });

                $("#data-table").on('click', '.btn-software', function () {
                    var id = $(this).data("id");
                    window.location.href = `${location.pathname}/${id}/software`;
                });
            }
        },
        init: function () {
            this.computers.init();
        }
    };
    var modal = {
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El equipo informático será eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/computadoras/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El equipo informático ha sido eliminado con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.computers.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El equipo informático presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        init: function () {
        }
    };

    var select2 = {
        init: function () {
            this.dependencies.init();
            this.states.init();
            this.types.init();
            this.computerSuppliers.init();
        },
        dependencies: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/dependencias/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addDependency").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editDependency").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                    $("#select_dependency").select2({
                        data: result,
                        allowClear: true,
                        placeholder: "Seleccionar dependencia"
                    }).on("change", function () {
                        datatable.computers.reload();
                    });
                });
            }
        },
        states: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/estados-computadoras/get`.proto().parseURL()
                }).done(function (result) {

                    $("#select_status").select2({
                        data: result
                    }).on("change", function () {
                        datatable.computers.reload();
                    })

                    $("#addState").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editState").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        },
        types: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/computadoras/tipos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addType").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editType").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        },
        computerSuppliers: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/proveedores-computadoras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#addComputerSupplier").select2({
                        data: result,
                        dropdownParent: $("#addModal")
                    });
                    $("#editComputerSupplier").select2({
                        data: result,
                        dropdownParent: $("#editModal")
                    });
                })
            }
        }

    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.computers.reload();
            });

            $("#brand_input").doneTyping(function () {
                datatable.computers.reload();
            })
        }
    };
    var events = {
        init: function () {
            $("#addComputer").on('click', function () {
                modal.create.show();
            });
        }
    };
    var datepicker = {
        init: function () {

            $("#start_year").doneTyping(function () {
                datatable.computers.reload();
            });

            $("#end_year").doneTyping(function () {
                datatable.computers.reload();
            });

            $("#PurchaseDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });
            $("#WarrantyExpirationDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });

            $("#start_purchase_date").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            })
                .on("change", function () {
                    datatable.computers.reload();
                })

            $("#end_purchase_date").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("change", function () {
                datatable.computers.reload();
            })


            $("#start_createdat").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("change", function () {
                datatable.computers.reload();
            })

            $("#end_createdat").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            })
                .on("change", function () {
                    datatable.computers.reload();
                })
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            modal.init();
            events.init();
            select2.init();
            datepicker.init();
        }
    }
}();

$(function () {
    InitApp.init();
})