var VocationalTestAnswerManagement = function () {
    var vocationalTestQuestionId = $("#VocationalTestQuestionIdGeneral").val();

    var select = function () {

        $.ajax({
            type: 'GET',
            url: `/admin/test-vocacional/obtener-carreras`.proto().parseURL()
        }).done(function (data) {
            $("#Careers").select2({
                placeholder: "Seleccione una Escuela Profesional",
                allowClear: true,           
                data: data                 
            });
            $("#Careers_2").select2({
                placeholder: "Seleccione una Escuela Profesional",
                allowClear: true,
                data: data
            });
        });

    };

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
            url: `/admin/test-vocacional/obtener-respuestas-test-vocacionales`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.vocationalTestQuestionId = vocationalTestQuestionId;
            }
        },
        columns: [

            { data: "description", title: "Descripción" },            
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = "";
                    tmp += `<button data-id="${data.id}" class="btn btn-info btn-sm edit"> <i class="fa fa-edit"></i> </button> 
                           `;
                     /*<button type="button" data-id="${data.id}" class="btn btn-danger btn-sm delete"> <i class="fa fa-trash"></i> </button>*/
                    return tmp;

                }
            }
            
        ],

    };

    var validate = {
        add: function () {
            $("#add-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/test-vocacional/agregar-respuesta`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#add-modal").modal('hide');
                            private.objects["tbl-data"].draw();                            
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                        }
                    });
                }
            });

        }
        ,
        edit: function () {
            $("#edit-form").validate({
                submitHandler: function (form) {
                    $.ajax({
                        type: "POST",
                        url: `/admin/test-vocacional/editar-respuesta`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#edit-modal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error("Existe data relacionada", _app.constants.toastr.title.error);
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
                        text: "Esta respuesta del test vocacional será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/test-vocacional/eliminar-respuesta/${aid}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error("Existe data relacionada", _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });
            private.objects["tbl-data"].on("click", ".edit",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/test-vocacional/obtener-respuesta/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-form input[name='Id']").val(data.id);
                            $("#edit-form input[name='Description']").val(data.description);
                            $("#edit-form input[name='Score']").val(data.score);
                            $("#edit-form select[name='Careers']").val(data.careers).trigger('change');
                            $("#edit-modal").modal('show');

                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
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
        $("#btn-add").on('click', function () {
            $("#add-modal").modal('show');
        });

        $("#add-modal").on('hidden.bs.modal', function () {
            $("#add-form").validate().resetForm();
            $("#Careers").select2({ placeholder: "Seleccione una Escuela Profesional", allowClear: true });
        });

        $("#edit-modal").on('hidden.bs.modal', function () {
            $("#edit-form").validate().resetForm();
        });
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.add();
            validate.edit();
            modal();
            select();
        }
    };
}();

$(function () {
    VocationalTestAnswerManagement.init();
});