
var vacation = function () {

    var userId = $("#Id").val();
    var baseUrl = `/resolucion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/vacaciones/listar`,
        data: function (data) {
            data.search = "";
        },
        orderable: [3, 4],
        columns: [
            { data: "resolutionNumber" },
            { data: "reason" },
            { data: "expeditionFormattedDate" },
            {
                data: null,
                render: function (data) {
                    return `<div class="table-options-section">
                                <a href="/documentos/${data.resolutionDocument}" class ="btn btn-sm m-btn m-btn--icon" title="${_app.sharedLocalizer.general.download}" download><img src="${_app.constants.imagesPath.pdf}" class ="custom--document-image" /></a>
                            </div>`;
                }
            },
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

    var events = {
        init: function () {

            private.objects["tbl-vacation"].on("click", ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/vacaciones/${id}/detalle`.proto().parseURL();
                });

            private.objects["tbl-vacation"].on("click", ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/vacaciones/${id}/editar`.proto().parseURL();
                });

            private.objects["tbl-vacation"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                showConfirmSwal({
                    text: _app.localizer.deleteMessage.vacationDeleteConfirmMessage,
                    promise: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                type: "POST",
                                url: `/resolucion/usuarios/vacaciones/${id}/eliminar`.proto().parseURL()
                            })
                                .always(function () {
                                    private.objects["tbl-vacation"].draw();
                                })
                                .done(function (result) {
                                    showSuccessSwal();
                                })
                                .fail(function (e) {
                                    showErrorSwal(e.responseText);
                                });
                        });
                    }
                });
            });
        }
    }

    var datatable = {
        init: function () {
            private.objects["tbl-vacation"] = $("#tbl-vacation").DataTable(options);
            events.init();
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }

}();

$(function () {
    vacation.init();
});
