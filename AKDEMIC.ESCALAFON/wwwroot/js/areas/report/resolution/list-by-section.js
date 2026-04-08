
var scaleSections = function () {
    
    var baseUrl = "/reportes/resoluciones";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/secciones`,
        data: function (data) {
            data.search = $("#search-resolution-sections").val();
        },
        orderable: [],
        columns: [
            { data: "name" },
            { data: "quantity" }
        ]
    });

    var inputs = {
        init: function () {
            $("#search-resolution-sections").doneTyping(function () {
                private.objects["tbl-resolution-sections"].draw();
            });
        }
    };

    var events = {
        init: function() {
            $("#btn-download-resolution-sections").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/resoluciones/secciones/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-resolution-sections").val()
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
            private.objects["tbl-resolution-sections"] = $("#tbl-resolution-sections").DataTable(options);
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
    scaleSections.init();
});
