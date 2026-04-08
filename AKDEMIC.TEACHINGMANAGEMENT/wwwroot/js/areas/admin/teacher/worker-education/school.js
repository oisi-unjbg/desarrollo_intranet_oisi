
var school = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/admin/docentes/${userId}`;

    var private = {
        objects: {}
    };

    var options = {
        ajax: {
            type: "GET",
            url: `${baseUrl}/primaria-secundaria/listar`,
            data: function (data) {
                data.search = "";
            },
        },
        orderable: [2, 3],
        columns: [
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
            private.objects["tbl-school"] = $("#tbl-school").DataTable(options);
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
