
var resolutionTypes = function () {
    
    var baseUrl = "/reportes/resoluciones";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/tipos`,
        data: function (data) {
            data.search = $("#search-resolution-types").val();
        },
        orderable: [],
        columns: [
            { data: "name" },
            { data: "quantity" }
        ]
    });

    var inputs = {
        init: function () {
            $("#search-resolution-types").doneTyping(function () {
                private.objects["tbl-resolution-types"].draw();
            });
        }
    };

    var events = {
        init: function() {
            $("#btn-download-resolution-type").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/resoluciones/tipos/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-resolution-types").val()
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
            private.objects["tbl-resolution-types"] = $("#tbl-resolution-types").DataTable(options);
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
    resolutionTypes.init();
});
