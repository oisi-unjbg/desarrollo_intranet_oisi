
var demeritAnnexes = function () {

    var userId = $("#UserId").val();
    var sectionId = $("#DemeritSectionId").val();
    var baseUrl = `/user/resolucion/usuarios`;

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
