//``

var studentsTable = function () {
    var baseUrl = "/facultades";

    var private = {
        objects: {}
    };

    var options = getDataTableConfigurationPortal({
        url: `${baseUrl}/listado/alumnado`,
        columns: [
            {
                data: "faculty",
                name: "faculty",
                title: "Facultad"
            },
            {
                data: "career",
                name: "career",
                title: "Carrera"
            },
            {
                data: "curriculum",
                name: "curriculum",
                title: "Programa de Estudio"
            },
            {
                data: "quantityStudents",
                name: "quantityStudents",
                title: "Cantidad"
            }
        ],
        draw: function() {
            var api = this.api();
            var rows = api.rows({ page: 'current' }).nodes();
            var last = null;
            var c = 0;
            api.column(0, { page: 'current' }).data().each(function (group, i) {
                if (last !== group) {

                    $(rows).eq(i).before(
                        '<tr class="group"><td colspan="4" style="text-align: left"><b>' + group + ' | TOTAL: </b></td></tr>'
                    );
                    c++;
                    last = group;
                }

            });
        },
        columndefs: [
            {
                "targets": [0],
                "visible": false,
                "searchable": false
            }
        ]
    });


    var datatable = {
        init: function () {
            private.objects["tbl-data"] = $("#dtfaculties").DataTable(options);
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }


}();

$(function () {
    studentsTable.init();
});