
var userTable = function () {

    var baseUrl = "/user/usuarios";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/listar`,
        data: function (data) {
            data.search = $("#search").val();
        },
        orderable: [5],
        columns: [
            { data: "userName" },
            { data: "paternalSurname" },
            { data: "maternalSurname" },
            { data: "name" },
            { data: "dni" },
            //{ data: "roles" },
            {
                data: null,
                render: function (data) {
                    return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="${_app.sharedLocalizer.general.detail}"><i class="la la-eye"></i></button> 
                                <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-double-margin" title="${_app.sharedLocalizer.general.edit}"><i class="la la-edit"></i></button> 
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="${_app.sharedLocalizer.general.delete}"><i class="la la-trash"></i></button>
                            </div>`;
                }
            }
        ]
    });

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    }
    
    var events = {
        init: function () {
            private.objects["tbl-data"].on("click", ".btn-detail",
                function() {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/${id}/detalle`.proto().parseURL();
                });

            private.objects["tbl-data"].on("click", ".btn-edit",
                function() {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/${id}/editar`.proto().parseURL();
                });

            private.objects["tbl-data"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                showConfirmSwal({
                    text: _app.localizer.deleteUserMessage.userDeleteConfirmMessage,
                    promise: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                type: "POST",
                                url: `${baseUrl}/${id}/eliminar`.proto().parseURL()
                            })
                            .always(function () {
                                private.objects["tbl-data"].draw();
                            })
                            .done(function (result) {
                                showSuccessSwal();
                            })
                            .fail(function(e) {
                                showErrorSwal(e.responseText);
                            });
                        });
                    }
                });
            });
        }
    }

    var datatable = {
        init: function() {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.init();
        }
    }

    return {
        init: function () {
            inputs.init();
            datatable.init();
        }
    }

}();

$(function() {
    userTable.init();
});
