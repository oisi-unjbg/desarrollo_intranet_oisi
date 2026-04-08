var companyTypeManagement = function () {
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
            url: `/admin/gestion-de-tipo-de-empresas/obtener-tipo-empresas`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "name" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-toggle="modal" data-target="#EditsectorModal" data-id="${data.id}" class="btn btn-sm btn-info edit"> <i class="fa fa-edit"></i> </button>
                            <button type="button" data-id="${data.id}" class="btn btn-sm btn-danger delete"> <i class="fa fa-trash"></i> </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#add-sector-form").validate({
                rules: {
                    Name: {
                        NotAcceptSpace: true,
                        required: true
                    }
                },
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-tipo-de-empresas/guardar-tipo-empresa`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#AddsectorModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                        }
                    });
                    $("#add-sector-form input[id='Name']").val('');
                }
            });

        },
        edit: function () {
            $("#edit-sector-form").validate({
                rules: {
                    Name: {
                        NotAcceptSpace: true,
                        required: true
                    }
                },
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-tipo-de-empresas/editar-tipo-empresa`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#EditsectorModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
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
                        text: "El registro será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/gestion-de-tipo-de-empresas/eliminar-tipo-empresa/${aid}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function (error) {
                                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });
            private.objects["tbl-data"].on("click", ".edit",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/gestion-de-tipo-de-empresas/obtener-tipo-empresa/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-sector-form input[id='Name']").val(data.name);
                            $("#edit-sector-form input[name='Id']").val(data.id);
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

    var modal = function () {
        $("#AddsectorModal").on('hidden.bs.modal', function () {
            $("#add-sector-form").validate().resetForm();
        });

        $("#EditsectorModal").on('hidden.bs.modal', function () {
            $("#edit-sector-form").validate().resetForm();
        });
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.add();
            validate.edit();
            modal();
        }
    };
}();

$(function () {
    companyTypeManagement.init();
});