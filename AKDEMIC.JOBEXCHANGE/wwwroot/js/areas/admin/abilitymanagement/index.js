var AbilityManagement = function () {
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
            url: `/admin/gestion-de-habilidades/obtener-habilidades`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.status = 0;
            }
        },
        columns: [

            { data: "description" },            
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-sm btn-info edit"> <i class="fa fa-edit"></i> </button>
                            <button type="button" data-id="${data.id}" class="btn btn-sm btn-danger delete"> <i class="fa fa-trash"></i> </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#add-ability-form").validate({         
                rules: {
                    Description: {
                        NotAcceptSpace: true
                    }
                },
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-habilidades/guardar-habilidades`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#AddAbilityModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                    $("#add-ability-form input[id='Description']").val('');
                }
            });
            
        },
        edit: function () {
            $("#edit-ability-form").validate({
                rules: {
                    Description: {
                        NotAcceptSpace: true
                    }
                },
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-habilidades/editar-habilidad`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#EditAbilityModal").modal('hide');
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
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/gestion-de-habilidades/eliminar-habilidad/${aid}`.proto().parseURL(),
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
                         url: `/admin/gestion-de-habilidades/obtener-habilidad/${aid}`.proto().parseURL(),
                         type: "GET",
                         success: function (data) {
                             $("#edit-ability-form input[name='Description']").val(data.description);
                             $("#edit-ability-form input[name='Id']").val(data.id);
                             $("#EditAbilityModal").modal('show');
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
        $("#AddAbilityModal").on('hidden.bs.modal', function () {
            $("#add-ability-form").validate().resetForm();
        });

        $("#EditAbilityModal").on('hidden.bs.modal', function () {
            $("#edit-ability-form").validate().resetForm();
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
    AbilityManagement.init();
});