var InitApp = function () {
    var SupplyTable = {
        datatable: null,
        dataTableId: "#supply-datatable",
        options: getSimpleDataTableConfiguration({
            url: `/admin/menu/insumos/${$("#Id").val()}/listar`.proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "supply.name",
                    title: "Nombre",
                },
                {
                    data: "quantity",
                    title: "Cantidad",
                },
                {
                    data: "supply.unitMeasurement.description",
                    title: "Unidad de medida",
                },
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        return `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    }
                },
            ]
        }),
        reload: function () {
            SupplyTable.datatable.ajax.reload();
        },
        loadTable: function () {
            SupplyTable.datatable = $(SupplyTable.dataTableId).DataTable(SupplyTable.options);
        },
        events: {
            onDelete: function () {
                $(SupplyTable.dataTableId).on("click", '.btn-delete', function () {
                    var id = $(this).data("id");
                    //window.location.href = `/admin/menu/insumos/${$("#Id").val()}/eliminar/${id}`.proto().parseURL();
                    swal({
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    })
                        .then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    url: `/admin/menu/insumos/${$("#Id").val()}/eliminar/${id}`.proto().parseURL(),
                                    type: "POST",
                                    contentType: false,
                                    processData: false
                                })
                                    .always(function (data, textStatus, jqXHR) {
                                        swal.close();
                                    })
                                    .done(function (data) {
                                        SupplyTable.reload();
                                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    })
                                    .fail(function (e) {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    });
                            }
                        });

                });
            },
            init: function () {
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
                initSelect2: function () {
                    $.ajax({
                        url: (`/admin/menu/insumos/obtener`).proto().parseURL()
                    }).done(function (data) {
                        modal.add.object.find("input[name='Supply']").select2({
                            dropdownParent: modal.add.object,
                            placeholder: "Seleccione un Insumo",
                            data: data.results
                        });
                    });
                },
                validate: function () {
                    $("#add_supply_form").validate({
                        rules: {
                            Supply: {
                                required: true,
                            },
                            Quantity: {
                                required: true,
                            },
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
                        url: `/admin/menu/insumos/${$("#Id").val()}/agregar`,
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            //window.location.href = `/admin/menu/insumos/${data.id}`.proto().parseURL();
                            SupplyTable.reload();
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
                            $('#add_supply_modal').modal('toggle');
                            modal.add.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                onHide: function () {
                    $('#add_supply_modal').on('hidden.bs.modal', function (e) {
                        $("#add_supply_form").trigger("reset");
                    });
                },
                onShow: function () {
                    $('#add_supply_modal').on('shown.bs.modal', function (e) {
                        modal.add.events.initSelect2();
                    })
                },
                init: function () {
                    this.validate();
                    this.onHide();
                    this.onShow();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
        }
    };
    return {
        init: function () {
            SupplyTable.init();
            modal.init();
        }
    }
}();


$(function () {
    InitApp.init();
});