var SupplyPackageManagement = function () {
    var private = {
        objects: {}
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
            url: `/admin/gestion-de-paquetes/obtener-paquetes`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "name", title: "Nombre" },
            {
                data: null, title: "Opciones",
                render: function (data, type, row, meta) {
                    //return `<button data-toggle="modal" data-target="#EditAbilityModal" data-id="${data.id}" class="btn btn-info edit"> Editar </button>
                    //        <button type="button" data-id="${data.id}" class="btn btn-danger delete"> Eliminar </button>`;

                    return `<button data-toggle="modal" data-target="#EditAbilityModal" data-id="${data.id}" class="btn btn-sm btn-info edit" autocomplete="off"> <i class="fa fa-edit"></i> </button> 
                            <button type="button" data-id="${data.id}" class="btn btn-sm btn-danger delete" autocomplete="off"> <i class="fa fa-trash"></i> </button>`

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#add-supply-package-form").validate({
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-paquetes/guardar-paquete`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#addSupplyPackageModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                    $("#add-supply-package-form input[name='Name']").val('');
                }
            });

        },
        edit: function () {
            $("#edit-supply-package-form").validate({

                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-paquetes/editar-paquete`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#editSupplyPackageModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                }
            });
        }

    };


    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".delete",
                function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El paquete será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/gestion-de-paquetes/eliminar-paquete/${aid}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });
            private.objects["tbl-data"].on("click", ".edit",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/gestion-de-paquetes/obtener-paquete/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-supply-package-form input[name='Name']").val(data.name);                            
                        }
                    });

                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.add();
            validate.edit();
        }
    };
}();

$(function () {
    SupplyPackageManagement.init();
});