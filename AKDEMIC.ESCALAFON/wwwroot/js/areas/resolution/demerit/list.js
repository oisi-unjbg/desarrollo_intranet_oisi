
var demeritAnnexes = function () {

    var userId = $("#UserId").val();
    var sectionId = $("#DemeritSectionId").val();
    var baseUrl = `/resolucion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

    var options = getSimpleDataTableConfiguration({
        url: `${baseUrl}/secciones/${sectionId}/anexos/listar`,
        data: function (data) {
            data.search = "";
        },
        orderable: [2, 3],
        columns: [
            { data: "name" },
            { data: "expeditionFormattedDate" },
            {
                data: null,
                render: function (data) {
                    return `<div class="table-options-section">
                                <a href="/documentos/${data.annexDocument}" class ="btn btn-sm m-btn m-btn--icon" title="${_app.sharedLocalizer.general.download}" download><img src="${_app.constants.imagesPath.pdf}" class ="custom--document-image" /></a>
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

            private.objects["tbl-demerits-annexes"].on("click",
                ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/secciones/${sectionId}/anexos/${id}/detalle`.proto().parseURL();
                });

            private.objects["tbl-demerits-annexes"].on("click",
                ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/secciones/${sectionId}/anexos/${id}/editar`.proto().parseURL();
                });

            private.objects["tbl-demerits-annexes"].on("click",
                ".btn-delete",
                function () {
                    var id = $(this).data("id");
                    showConfirmSwal({
                        text: _app.localizer.deleteMessage.deleteConfirmMessage,
                        promise: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    type: "POST",
                                    url: `/resolucion/usuarios/anexos/${id}/eliminar`.proto().parseURL()
                                })
                                .always(function () {
                                    private.objects["tbl-demerits-annexes"].draw();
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
    };

    var datatable = {
        init: function() {
            private.objects["tbl-demerits-annexes"] = $("#tbl-demerits-annexes").DataTable(options);
            events.init();
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    };

}();

$(function () {
    demeritAnnexes.init();
});
