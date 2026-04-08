var RequirementManagement = function () {
    var private = {
        objects: {}
    };
    var model = function () {
        $("#btn-add").on('click', function () {
            $("#add_modal").modal('show');
        });
    }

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
            url: `/oficina-de-adquisiciones/obtener-requerimientos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "code" },
            { data: "description" },
            { data: "need" },
            { data: "subject" },
            { data: "folio" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-toggle="modal" data-id="${data.id}" class="btn btn-info edit"> Editar </button>
                            <button type="button" data-id="${data.id}" class="btn btn-danger delete"> Eliminar </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#add-form").validate({        
                rules: {
                    'Folio': {
                        number: true
                    }
                },
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/oficina-de-adquisiciones/agregar-requerimiento`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#add_modal").modal('hide');
                            $(form)[0].reset();
                            private.objects["tbl-data"].draw();                            
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });                   
                }
            });

        },
        edit: function () {
            $("#edit-form").validate({
                rules: {
                    'Folio': {
                        number: true
                    }
                },
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/oficina-de-adquisiciones/editar-requerimiento`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#edit_modal").modal('hide');
                            $(form)[0].reset();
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
                        text: "La habilidad será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/oficina-de-adquisiciones/eliminar-requerimiento`.proto().parseURL(),
                                data: {
                                    id: aid
                                },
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
                    $("#edit_modal").modal('show');
                    var aid = $(this).data("id");
                    //$.ajax({
                    //    url: `/admin/gestion-de-habilidades/obtener-habilidad/${aid}`.proto().parseURL(),
                    //    type: "GET",
                    //    success: function (data) {
                    //        $("#edit-ability-form input[id='Description']").val(data.description);
                    //        $("#edit-ability-form input[name='Id']").val(data.id);
                    //    }
                    //});

                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#datatable").DataTable(options);
            events.datatable_init();
        }
    };

    return {
        init: function () {
            model();
            dataTable.init();
            inputs.init();
            validate.add();
            validate.edit();
        }
    };
}();

$(function () {
    RequirementManagement.init();
});