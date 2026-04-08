var UniversityAuthorityManagement  = function () {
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
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/gestion-de-autoridades/obtener-autoridades`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "name", title: "Nombres Completos" },
            { data: "type", title: "Tipo" },
            {
                data: null, title: "Opciones",
                render: function (data, type, row, meta) {
                    return `<button data-toggle="modal" data-target="#EditAuthorityModal" data-id="${data.id}" class="btn btn-sm btn-info edit"> <i class= "fa fa-edit"></i> </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {
            $("#add-university-authority-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find('button[type="submit"]');
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-autoridades/guardar-autoridad`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#AddAuthorityModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#add-university-authority-form")[0].reset();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                        }
                    });
                    $("#dd-university-authority-form input[name='Name']").val('');
                }
            });

        },
        edit: function () {
            $("#edit-university-authority-form").validate({

                submitHandler: function (form) {
                    var btn = $(form).find('button[type="submit"]');
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/gestion-de-autoridades/editar-autoridad`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#EditAuthorityModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#edit-university-authority-form")[0].reset();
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

    };


    var events = {
        datatable_init: function () {
           
            private.objects["tbl-data"].on("click", ".edit",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/gestion-de-autoridades/obtener-autoridad/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-university-authority-form input[name='Name']").val(data.name);
                            $("#edit-university-authority-form select[name='Type']").val(data.type).trigger('change');
                            $("#edit-university-authority-form input[name='Id']").val(data.id);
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
    UniversityAuthorityManagement.init();
});