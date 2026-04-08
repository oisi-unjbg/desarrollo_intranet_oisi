
var resolutionTypes = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/resolucion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

    var events = {
        init: function() {
            private.objects["tbl-resolutions"].on("click",
                ".btn-detail",
                function() {
                    var id = $(this).data("id");
                    location.href = `${baseUrl}/experiencia-laboral/tipos/${id}/detalle`.proto().parseURL();
                });
        }
    };

    var datatable = {
        init: function() {
            private.objects["tbl-resolutions"] = $("#tbl-resolutions").DataTable(getStaticDataTableConfiguration({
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
    resolutionTypes.init();
});
