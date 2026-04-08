var InitApp = function () {
    var SupplyTable = {
        datatable: null,
        dataTableId: "#supplies-datatable",
        options: getGroupedDataTableConfiguration({
            url: `/admin/insumos/get`.proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: "unitMeasurement.description",
                    title: "Unidad Medida"
                },
                {
                    data: "supplyPackage.name",
                    title: "Paquete"
                },
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        return `<button data-id="${
                            row.id
                            }" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button> <button data-id="${
                            row.id
                            }" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>`;
                    }
                },
            ],
            dataSrc: "supplyPackage.name",
            order: 2,
        }),
        reload: function () {
            SupplyTable.datatable.ajax.reload();
        },
        loadTable: function () {
            SupplyTable.datatable = $(SupplyTable.dataTableId).DataTable(SupplyTable.options);
        },
        events: {
            onEdit: function () {
                $(SupplyTable.dataTableId).on("click", '.btn-edit', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/insumos/editar-insumo/${id}`.proto().parseURL();
                });
            },
            onDelete: function () {
                $(SupplyTable.dataTableId).on("click", '.btn-delete', function () {
                    var id = $(this).data("id");

                    swal({
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    })
                        .then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/insumos/eliminar/${id}`.proto().parseURL()
                                })
                                    .always(function (data, textStatus, jqXHR) {
                                        swal.close();
                                    })
                                    .done(function (data, textStatus, jqXHR) {
                                        //reload table
                                        SupplyTable.reload();
                                        toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                    })
                                    .fail(function (jqXHR, textStatus, errorThrown) {
                                        toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                                    });
                            }
                        });
                });
            },
            init: function () {
                this.onEdit();
                this.onDelete();
            }
        },
        init: function () {
            this.loadTable();
            this.events.init();
            $("#search").doneTyping(function () {
                SupplyTable.reload();
            });
        }
    };
    var modal = {
        add: {
            object: $("#add_supply_modal"),
            events: {
                validate: function () {
                    $("#add_supply_form").validate({
                        rules: {
                            Name: {
                                required: true,
                                maxlength: 50
                            }
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.add.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: "/admin/insumos/registrar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            $('#add_supply_modal').modal('hide');
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Insumo creado satisfactoriamente.",
                                confirmButtonText: "Aceptar"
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
                        })
                        .always(function () {
                            SupplyTable.reload();
                            //dataTable.reloadTable();
                            modal.add.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });

                },
                onHide: function () {
                    $('#add_supply_modal').on('hidden.bs.modal', function (e) {
                        $("#add_supply_form").trigger("reset");
                    })
                },
                init: function () {
                    this.validate();
                    this.onHide();
                }
            },
            init: function () {
                this.events.init();

            }
        },
        edit: {
            object: $("#edit_supply_modal"),
            events: {
                validate: function () {
                    $("#edit_supply_form").validate({
                        rules: {
                            Name: {
                                required: true,
                                maxlength: 50
                            }
                        },
                        submitHandler: function (formElement, e) {
                            e.preventDefault();
                            modal.edit.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.edit.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    var id = modal.edit.object.find("[name='Id']").val();
                    $.ajax({
                        url: "/admin/insumos/editar/" + id,
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            $('#edit_supply_modal').modal('hide');
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Insumo editado satisfactoriamente.",
                                confirmButtonText: "Aceptar"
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
                        })
                        .always(function () {
                            SupplyTable.reload();
                            //dataTable.reloadTable();
                            modal.edit.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                show: function () {
                    modal.edit.object.modal('show');
                },
                getData: function (id) {
                    modal.edit.object.find("[name='Id']").val(id);
                    $.ajax({
                        type: "get",
                        url: "/admin/insumos/editar/" + id
                    }).done(function (data) {
                        modal.edit.object.find("input[name='Id']").val(data.id);
                        modal.edit.object.find("input[name='Name']").val(data.name);
                        modal.edit.object.find("select[name='UnitMeasurementId']").val(data.unitMeasurementId).trigger('change');
                    });
                },
                init: function () {
                    this.validate();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
            this.edit.init();
        }
    };
    var select = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/insumos/obtener-unidades-medida`.proto().parseURL()
        }).done(function (dataServer) {
            $(".select-custom").select2({
                minimumResultsForSearch: -1,
                data: dataServer
            });
        });

    };
    return {

        init: function () {
            SupplyTable.init();
            modal.init();
            select();
            $(".btn-open-modal").on('click', function () {
                $("#add_supply_modal").modal('show');
            });
        }
    };
}();


$(function () {
    InitApp.init();
});