var EnterpriseRequest = function () {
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
            { "orderable": false, "targets": [2] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/solicitudes-externas/obtener-solicitudes-empresa`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "name" },
            { data: "ruc" },
            { data: "createdAt" },
            { data: "stateDescription" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = '';
                    if (data.state == 0 || data.state == "0") {
                        tmp += `<button type="button" data-id="${data.id}" class="btn btn-brand change-state"> <i class="fas fa-sync"></i> </button> 
                                <button type="button" data-id="${data.id}" class="btn btn-primary details"> <i class='fa fa-eye'></i> </button>
                                <button type="button" data-id="${data.id}" class="btn btn-success active_enterprise"> Activar empresa </button>`;
                    } else {
                        tmp += `<button type="button" data-id="${data.id}" class="btn btn-secondary view-observations"> <i class="fas fa-book"></i> </button> 
                                <button type="button" data-id="${data.id}" class="btn btn-primary details"> <i class='fa fa-eye'></i> </button>`;
                    }
                    return tmp;

                }
            }
        ]
    };

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".active_enterprise",
                function () {
                    var cid = $(this).data("id");
                    var btn = $(this);
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/solicitudes-externas/aceptar-solicitud/${cid}`.proto().parseURL(),
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            btn.removeLoader();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            btn.removeLoader();
                        }

                    });

                });

            private.objects["tbl-data"].on("click", ".details",
                function () {
                    var cid = $(this).data("id");
                    location.href = `/admin/solicitudes-externas/${cid}/detalle`.proto().parseURL();
                });

            private.objects["tbl-data"].on("click", ".change-state",
                function () {
                    var id = $(this).data("id");
                    $("#companyId").val(id);
                    $("#ChangeStateModal").modal('show');

                });

            private.objects["tbl-data"].on("click", ".view-observations",
                function () {
                    var id = $(this).data("id");
                    $.ajax({
                        type: 'GET',
                        url: `/admin/solicitudes-externas/obtener-observaciones/${id}`,
                        success: function (data) {
                            $("#ChangeStateDetailsModal").modal('show');
                            $("#Observations2").val(data);
                        }
                    })

                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    var validate = {
        change_state: function () {
            $("#change-state-form").validate({
                submitHandler: function (form) {
                    var btn = $("#change-state-form").find(".btn-submit");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/solicitudes-externas/cambiar-estado`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#ChangeStateModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                            $("#change-state-form").validate().resetForm();
                        }
                    });
                }
            });
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.change_state();
        }
    };
}();

$(function () {
    EnterpriseRequest.init();
});