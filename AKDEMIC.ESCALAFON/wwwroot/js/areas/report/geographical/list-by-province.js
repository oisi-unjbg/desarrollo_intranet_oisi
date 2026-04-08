
var provinces = function () {

    var baseUrl = "/reportes/geograficos";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/provincias`,
        data: function (data) {
            data.search = $("#search-provinces").val();
        },
        orderable: [],
        columns: [
            { data: "department" },
            { data: "province" },
            { data: "quantity" }
        ]
    });

    var inputs = {
        init: function () {
            $("#search-provinces").doneTyping(function () {
                private.objects["tbl-provinces"].draw();
            });
        }
    };

    var events = {
        init: function () {
            $("#btn-download-provinces").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/geograficos/provincias/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-provinces").val()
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
            private.objects["tbl-provinces"] = $("#tbl-provinces").DataTable(options);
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
    provinces.init();
});
