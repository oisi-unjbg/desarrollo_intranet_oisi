
var demeritsResolutionTypes = function () {

    var userId = $("#UserId").val();
    var baseUrl = `/resolucion/usuarios/${userId}`;

    var private = {
        objects: {}
    };

    var events = {
        init: function() {
            private.objects["tbl-demerits"].on("click", ".btn-detail", function() {
                var id = $(this).data("id");
                location.href = `${baseUrl}/demeritos/tipos/${id}/detalle`.proto().parseURL();
            });
        }
    };

    var datatable = {
        init: function() {
            private.objects["tbl-demerits"] = $("#tbl-demerits").DataTable(getStaticDataTableConfiguration({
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
    demeritsResolutionTypes.init();
});
