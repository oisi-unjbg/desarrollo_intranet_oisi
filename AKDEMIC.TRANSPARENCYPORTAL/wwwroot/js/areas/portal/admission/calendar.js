//``
var calendarTable = function () {
    var baseUrl = "/admision";
    var private = {
        objects: {}
    };
    var options = getDataTableConfigurationPortal({
        url: `${baseUrl}/lista/calendario`,
        columns: [
            {
            data: "name",
            title: "Descripción"
            },
            {
            data: "date",
            title: "Fechas"
        }]
    });
    var datatable = {
        init: function () {
            private.objects["tbl-data"] = $("#dtcalendar").DataTable(options);
        }
    }
    return {
        init: function () {
            datatable.init();
        }
    }
}();
$(function () {
    calendarTable.init();
});