
var school = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/user/educacion/usuarios`;

    var private = {
        objects: {}
    };

    var options = getSimpleDataTableConfiguration({
        url: `${baseUrl}/primaria-secundaria/listar`,
        data: function (data) {
            data.search = "";
        },
        orderable: [2, 3],
        columns: [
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

            private.objects["tbl-school"].on("click", ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/primaria-secundaria/${id}/detalle`.proto().parseURL();
                });         
        }
    }

    var datatable = {
        init: function () {
            private.objects["tbl-school"] = $("#tbl-school").DataTable(options);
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
    school.init();
});
