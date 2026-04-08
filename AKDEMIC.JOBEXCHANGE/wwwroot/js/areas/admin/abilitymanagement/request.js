var AbilityRequestManagement = function () {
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
                values.status = 1;
            }
        },
        columns: [

            { data: "description" },
            { data: "createdAt" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-sm btn-info aprove">Aprobar</button>`;

                }
            }
        ]
    };

    var events = {
        datatable_init: function () {
            
            private.objects["tbl-data"].on("click", ".aprove",
                function () {
                    var btn = $(this);
                    btn.addLoader();
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/gestion-de-habilidades/cambiar-estado`.proto().parseURL(),
                        type: "POST",
                        data: {
                           id : aid
                        },
                        success: function (data) {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        complete: function () {
                            btn.removeLoader();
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
        }
    };
}();

$(function () {
    AbilityRequestManagement.init();
});