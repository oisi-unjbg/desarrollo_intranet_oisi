
var departments = function () {

    var baseUrl = "/reportes/geograficos";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/departamentos`,
        data: function (data) {
            data.search = $("#search-departments").val();
        },
        orderable: [],
        columns: [
            { data: "name" },
            { data: "quantity" }
        ]
    });

    var inputs = {
        init: function () {
            $("#search-departments").doneTyping(function () {
                private.objects["tbl-departments"].draw();
            });
        }
    };

    var events = {
        init: function () {
            $("#btn-download-departments").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/geograficos/departamentos/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-departments").val()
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

    var datatable = {
        init: function () {
            private.objects["tbl-departments"] = $("#tbl-departments").DataTable(options);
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
    departments.init();
});
