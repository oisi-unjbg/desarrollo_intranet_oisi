
var resolutions = function () {

    var userId = $("#UserId").val();
    var resolutionTypeId = $("#ResolutionTypeId").val();
    var baseUrl = `/user/resolucion/usuarios`;

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/investigaciones/tipos/${resolutionTypeId}/resoluciones/listar`,
        data: function (data) {
            data.search = $("#search").val();
        },
        orderable: [2, 3],
        columns: [
            { data: "resolutionNumber" },
            { data: "expeditionFormattedDate" },
            {
                data: null,
                render: function (data) {
                    return `<div class="table-options-section">
                                <a href="/documentos/${data.resolutionDocument}" class ="btn btn-sm m-btn m-btn--icon" title="${_app.sharedLocalizer.general.download}" download><img src="${_app.constants.imagesPath.pdf}" class ="custom--document-image" /></a>
                            </div>`;
                }
            },
            { data: "investigationParticipationType" },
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

    var inputs = {
        init: function() {
            $("#search").doneTyping(function() {
                private.objects["tbl-resolutions"].draw();
            });
        }
    };

    var events = {
        init: function () {

            private.objects["tbl-resolutions"].on("click", ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/investigaciones/tipos/${resolutionTypeId}/resoluciones/${id}/detalle`.proto().parseURL();
                });

            
        }
    };

    var datatable = {
        init: function() {
            private.objects["tbl-resolutions"] = $("#tbl-resolutions").DataTable(options);
            events.init();
        }
    };

    return {
        init: function () {
            inputs.init();
            datatable.init();
        }
    };

}();

$(function () {
    resolutions.init();
});
