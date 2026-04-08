
var professionalTitle = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/admin/docentes/${userId}`;

    var private = {
        objects: {}
    };

    var options = {
        ajax: {
            type: "GET",
            url: `${baseUrl}/titulos-profesionales/listar`,
            data: function (data) {
                data.search = "";
            },
        },
        orderable: [3, 4],
        columns: [
            { data: "specialty" },
            { data: "institution" },
            { data: "expeditionFormattedDate" },
            {
                data: null,
                render: function (data) {
                    if (data.studyDocument === "" || data.studyDocument === null) {
                        return `<button disabled class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only">
                                <i class="la la-download"></i>
                            </button>`;
                    }
                    else {
                        return `<a href="/documentos/${data.studyDocument}" ${disabled} target="_blank" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only">
                                <i class="la la-download"></i>
                            </a>`;
                    }
                }
            },
        ]
    };

    var datatable = {
        init: function () {
            private.objects["tbl-professional-title"] = $("#tbl-professional-title").DataTable(options);
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }

}();

$(function () {
    professionalTitle.init();
});
