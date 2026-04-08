
var vacation = function () {

    var baseUrl = "/reportes/informes";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/vacaciones`,
        data: function (data) {
            data.search = $("#search-vacation").val();
        },
        orderable: [],
        columns: [
            { data: "resolutionNumber" },
            { data: "user.fullName" },
            { data: "expeditionFormattedDate" },
            {
                data: null,
                render: function (data) {
                    return `<div class="table-options-section">
                    <a href="/documentos/${data.resolutionDocument}" class ="btn btn-sm m-btn m-btn--icon" title="${_app.sharedLocalizer.general.download}" download><img src="${_app.constants.imagesPath.pdf}" class ="custom--document-image" /></a>
                </div>`;
                }
            }
        ]
    });

    var events = {
        init: function () {
            $("#btn-download-vacation").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/informes/vacaciones/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-vacation").val()
                    },
                    successCallback: function () {
                        $btn.removeLoader();
                        showToastrSuccess();
                    },
                    failCallback: function () {
                        showToastrFail();
                    }
                });
            });
        }
    };

    var inputs = {
        init: function () {
            $("#search-vacation").doneTyping(function () {
                private.objects["tbl-vacation"].draw();
            });
        }
    };

    var datatable = {
        init: function () {
            private.objects["tbl-vacation"] = $("#tbl-vacation").DataTable(options);
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
            inputs.init();
        }
    };

}();

$(function () {
    vacation.init();
});
