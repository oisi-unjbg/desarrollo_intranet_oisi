
var demeritResolutionTypes = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/resolucion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

    var events = {
        init: function() {
            private.objects["tbl-merits"].on("click",
                ".btn-detail",
                function() {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/meritos/tipos/${id}/detalle`.proto().parseURL();
                });
        }
    };

    var datatable = {
        init: function() {
            private.objects["tbl-merits"] = $("#tbl-merits").DataTable(getStaticDataTableConfiguration({
                orderable: [2]
            }));
            events.init();
        }
    };

    return {
        init: function() {
            datatable.init();
        }
    };

}();

$(function () {
    demeritResolutionTypes.init();
});
