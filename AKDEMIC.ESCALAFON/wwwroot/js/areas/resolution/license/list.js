
var license = function () {

    var userId = $("#Id").val();
    var baseUrl = `/resolucion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/licencias/listar`,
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

            private.objects["tbl-license"].on("click", ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/licencias/${id}/detalle`.proto().parseURL();
                });

            private.objects["tbl-license"].on("click", ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/licencias/${id}/editar`.proto().parseURL();
                });

            private.objects["tbl-license"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                showConfirmSwal({
                    text: _app.localizer.deleteMessage.licenceDeleteConfirmMessage,
                    promise: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                type: "POST",
                                url: `/resolucion/usuarios/licencias/${id}/eliminar`.proto().parseURL()
                            })
                                .always(function () {
                                    private.objects["tbl-license"].draw();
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
            private.objects["tbl-license"] = $("#tbl-license").DataTable(options);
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
    license.init();
});
