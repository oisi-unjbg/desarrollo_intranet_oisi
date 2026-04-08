//``

var procedureTable = function () {
    var baseUrl = "/servicios";

    var private = {
        objects: {}
    };

    var options = getDataTableConfigurationPortal({
        url: `${baseUrl}/lista`,
        columns: [
            {
                data: "title",
                name: "title",
                title: "Servicio prestado"
            },
            {
                data: "cost",
                name: "cost",
                title: "Costo total",
                sortable: false,
                filterable: false,
                render: function (data, type, row) {
                    return "S/. "+data;
                }
            }
        ]
    });


    var datatable = {
        init: function () {
            private.objects["tbl-data"] = $("#dtprocedure").DataTable(options);
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }


}();

$(function () {
    procedureTable.init();
});