var MedicalDiagnosticManagement = function () {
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
            url: `/topico/diagnosticos-medicos/obtener-diagnosticos-medicos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { data: "code" },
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
                submitHandler: function (form) {
                    var btn = $(form).find(":submit");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/topico/diagnosticos-medicos/guardar-diagnostico-medicos`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#AddAbilityModal").modal('hide');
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

        },
        edit: function () {
            $("#edit-ability-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find(":submit");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/topico/diagnosticos-medicos/editar-diagnostico-medico`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#EditAbilityModal").modal('hide');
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
                        text: "El diagnóstico médico será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/topico/diagnosticos-medicos/eliminar-diagnostico-medico/${aid}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function (error) {
                                    console.log(error);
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
                        url: `/topico/diagnosticos-medicos/obtener-diagnostico-medico/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-ability-form input[name='Code']").val(data.code);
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

    var form = {
        uploadFormat: {
            object:
                $("#uploadForm").validate({
                    submitHandler: function (e) {
                        mApp.block("#upload_modal .modal-content", {})

                        var formData = new FormData(e);

                        $.ajax({
                            url: "/topico/diagnosticos-medicos/cargar-formato",
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function (data) {
                            private.objects["tbl-data"].draw();

                            $(".modal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#upload_modal .modal-content", {})
                            $("#fileLabel").html("Buscar archivo...");
                            $("#uploadForm").resetForm();
                        });
                        return false;
                    }
                })
        }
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
    MedicalDiagnosticManagement.init();
});