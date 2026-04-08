var UnitMeasurementManagement = function () {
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
            url: `/admin/unidades-de-medida/obtener-unidades-de-medida`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "description" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-toggle="modal" data-target="#edit_unit_measure_modal" data-id="${data.id}" class="btn btn-sm btn-info edit"> <i class="fa fa-edit"></i> </button>
                            <button type="button" data-id="${data.id}" class="btn btn-sm btn-danger delete"> <i class="fa fa-trash"></i> </button>`;

                }
            }
        ]
    };

    var validate = {
        onHide:function(){
            $("#add_unit_measure_modal").on('hidden.bs.modal', function (e) {
                $("#add_unit_measure_modal").find("[name='Description']").val("");
            });
        },
        add: function () {
            $("#add_unit_measure_form").validate({
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/unidades-de-medida/guardar-unidad-de-medida`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#add_unit_measure_modal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                    $("#add_unit_measure_form input[id='Description']").val('');
                }
            });

        },
        edit: function () {
            $("#edit_unit_measure_form").validate({

                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/unidades-de-medida/editar-unidad-de-medida`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#edit_unit_measure_modal").modal('hide');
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
                        text: "La unidad de medida será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/unidades-de-medida/eliminar-unidad-de-medida/${aid}`.proto().parseURL(),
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
                        url: `/admin/unidades-de-medida/obtener-unidad-de-medida/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit_unit_measure_form input[id='Description']").val(data.description);
                            $("#edit_unit_measure_form input[name='Id']").val(data.id);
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
            validate.onHide();
            validate.add();
            validate.edit();
        }
    };
}();

$(function () {
    UnitMeasurementManagement.init();
});