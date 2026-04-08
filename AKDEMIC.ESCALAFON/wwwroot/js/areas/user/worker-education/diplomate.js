
var diplomate = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/user/educacion/usuarios`;

    var private = {
        objects: {}
    };

    var options = getSimpleDataTableConfiguration({
        url: `${baseUrl}/diplomados/listar`,
        data: function (data) {
            data.search = "";
        },
        orderable: [3, 4],
        columns: [
            { data: "specialty" },
            { data: "institution" },
            { data: "expeditionFormattedDate" },
            {
                data: null,
                render: function (data) {
                    return `<div class="table-options-section">
                                <a href="/documentos/${data.studyDocument}" class ="btn btn-sm m-btn m-btn--icon" title="${_app.sharedLocalizer.general.download}" download><img src="${_app.constants.imagesPath.pdf}" class ="custom--document-image" /></a>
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

            private.objects["tbl-diplomate"].on("click", ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/diplomados/${id}/detalle`.proto().parseURL();
                });          
        }
    }

    var datatable = {
        init: function () {
            private.objects["tbl-diplomate"] = $("#tbl-diplomate").DataTable(options);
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
    diplomate.init();
});
