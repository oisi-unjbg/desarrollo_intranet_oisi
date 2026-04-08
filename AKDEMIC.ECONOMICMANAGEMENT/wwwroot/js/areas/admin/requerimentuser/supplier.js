var SupplierManagement = function () {

    var Id = $("#Id").val();
    var private = {
        objects: {}
    };

    var selectSuppliers = function () {
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-proveedores`.proto().parseURL()
        }).done(function (data) {
            $("#SupplierId").select2({
                data: data
            });
        });

    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/listado-de-requerimientos-de-usuario/obtener-proveedores-por-requerimiento/${Id}`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "name" },
            { data: "ruc" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button type="button" data-id="${data.id}" class="btn btn-danger btn-delete"> Eliminar </button>`;

                }
            }
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            //events.datatable_init();
            this.initEvents();
        },
        initEvents: function () {


            private.objects["tbl-data"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El Proveedor será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/listado-de-requerimientos-de-usuario/eliminar-proveedor`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    private.objects["tbl-data"].ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El Proveedor ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: errormessage.responseText
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };

    var validate = {
        add: function () {
            $("#add-supplier-form").validate({
                submitHandler: function (form) {
                    $(form).find('button[type=submit]').addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/listado-de-requerimientos-de-usuario/guardar-proveedor`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            private.objects["tbl-data"].draw();
                            $("#AddSupplierModal").modal('hide');
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (e) {
                            //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#createAlertText").html(e.responseText);
                            else $("#createAlertText").html(_app.constants.ajax.message.error);
                            $("#createAlert").removeClass("m--hide").show();
                        },
                        complete: function () {
                            $(form).find('button[type=submit]').removeLoader();
                        }
                    });
                }
            });

        }

    };

    return {
        init: function () {
            dataTable.init();
            selectSuppliers();
            inputs.init();
            validate.add();
            //validate.edit();
        }
    };
}();

$(function () {
    SupplierManagement.init();
});