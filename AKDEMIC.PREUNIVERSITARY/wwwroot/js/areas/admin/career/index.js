var CareerManagement = function () {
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
            url: `/admin/carreras/obtener-carreras`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "code" },
            { data: "name" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-toggle="modal" data-target="#EditCareerModal" data-id="${data.id}" class="btn btn-info edit"> Editar </button>
                            <button type="button" data-id="${data.id}" class="btn btn-danger delete"> Eliminar </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#add-career-form").validate({
                rules: {
                    'Description': {
                        pattern: /^[a-zA-Z0-9]*$/
                    }
                },
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/carreras/guardar-carreras`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#AddCareerModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                    $("#add-career-form input[id='Description']").val('');
                }
            });

        },
        edit: function () {
            $("#edit-career-form").validate({
                rules: {
                    'Description': {
                        pattern: /^[a-zA-Z0-9]*$/
                    }
                },
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/carreras/editar-carrera`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#EditCareerModal").modal('hide');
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
                        text: "La carrera será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/carreras/eliminar-carrera/${aid}`.proto().parseURL(),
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
                        url: `/admin/carreras/obtener-carrera/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-career-form input[id='Description']").val(data.description);
                            $("#edit-career-form input[name='Id']").val(data.id);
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
    CareerManagement.init();
});