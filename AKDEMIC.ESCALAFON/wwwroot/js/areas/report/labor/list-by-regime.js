
var laborRegimes = function () {
    
    var baseUrl = "/reportes/laborales";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/regimenes`,
        data: function (data) {
            data.search = $("#search-labor-regimes").val();
        },
        orderable: [],
        columns: [
            { data: "name" },
            { data: "quantity" }
        ]
    });

    var inputs = {
        init: function () {
            $("#search-labor-regimes").doneTyping(function () {
                private.objects["tbl-labor-regimes"].draw();
            });
        }
    };

    var events = {
        init: function() {
            $("#btn-download-labor-regimes").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/laborales/regimenes/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-labor-regimes").val()
                    },
                    successCallback: function() {
                        $btn.removeLoader();
                        showToastrSuccess();
                    },
                    failCallback: function() {
                        showToastrFail();
                    }
                });
            });
        }
    };
    
    var datatable = {
        init: function () {
            private.objects["tbl-labor-regimes"] = $("#tbl-labor-regimes").DataTable(options);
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
    laborRegimes.init();
});
