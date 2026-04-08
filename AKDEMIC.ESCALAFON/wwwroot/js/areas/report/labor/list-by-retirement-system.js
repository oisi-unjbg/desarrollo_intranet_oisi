
var retirementSystems = function () {
    
    var private = {
        objects: {}
    };

    var events = {
        init: function () {
            $("#btn-download-retirement-system").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/laborales/sistema-pensionario/reporte".proto().parseURL(), {
                    httpMethod: "GET",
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
            private.objects["tbl-retirement-system"] = $("#tbl-retirement-system").DataTable(getStaticDataTableConfiguration({
                orderable: []
            }));
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    };

}();

$(function () {
    retirementSystems.init();
});
