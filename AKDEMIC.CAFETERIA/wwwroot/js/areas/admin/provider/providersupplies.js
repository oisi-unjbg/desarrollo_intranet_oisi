var ProvidersTable = function () {
    var datatable;
    var ProviderId = $("#ProviderId").val();
    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: ("/admin/proveedores/insumos/" + ProviderId + "/get").proto().parseURL(),
            data: function (d) {
                d.search = $("#search").val();
            }
        },
        columns: [
            { data: "supply.supplyPackage.name" },
            { title: "Nombre", data: "supply.name" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    return `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>`;
                }
            }
        ],
        order: [[0, 'asc']],
        rowGroup: {
            dataSrc: "supply.supplyPackage.name"
        },
        columnDefs: [
            {
                visible: false,
                targets: 0
            }
        ],
    };

    var events = {
        init: function () {
            datatable.on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El insumo será eliminado para este proveedor",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: ("/admin/proveedores/insumos/delete/" + id).proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El insumo ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: errormessage.status === 502 ? "No hay respuesta del servidor" : errormessage.responseText
                                    });
                                }
                            });
                        })
                    }
                });
            });
        }
    };
    var modal = {
        add: {
            object: $("#new_supply"),
            form: $("#form_new_supply"),
            events: {
                onHidden: function () {
                    modal.add.object.on('hidden.bs.modal', function (e) {
                        modal.add.form.find("[name='SupplyId']").val("").trigger("change");
                    });
                },
                onShow: function () {
                    modal.add.object.on('shown.bs.modal', function (e) {
                        $.ajax({
                            url: (`/admin/proveedores/insumos/getall`).proto().parseURL()
                        }).done(function (data) {
                            $("#select-supply").select2({
                                dropdownParent: modal.add.object,
                                data: data.results,
                                minimumResultsForSearch: -1,
                                placeholder: "Seleccione un insumo"
                            });
                        });
                    });
                },
                validate: function () {
                    modal.add.form.validate({
                        rules: {
                            Description: {
                                required: true,
                                maxlength: 100
                            },
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData(formElement);
                    modal.add.form.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    $.ajax({
                        url: "/admin/proveedores/insumos/" + ProviderId + "/agregar/" + modal.add.form.find("[name='SupplyId']").val(),
                        type: "POST",
                        //data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modal.add.object.modal("hide");
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Insumo agregado satisfactoriamente.",
                                confirmButtonText: "Aceptar"
                            }).then(function (isConfirm) {
                                if (isConfirm.value) {
                                    datatable.ajax.reload();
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
                        })
                        .always(function () {
                            modal.add.form.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                },
                init: function () {
                    this.validate();
                    this.onHidden();
                    this.onShow();
                }
            },
            init: function () {
                this.events.init();
            }
        },
    };

    return {
        init: function () {
            datatable = $(".providers-datatable").DataTable(options);
            events.init();
            modal.add.init();
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
        }
    }
}();

$(function () {
    ProvidersTable.init();
});