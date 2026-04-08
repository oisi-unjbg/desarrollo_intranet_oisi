//``

var studentsTable = function () {
    var baseUrl = "/facultades";

    var private = {
        objects: {}
    };

    var arr = [];

    var options = getDataTableConfigurationPortal({
        url: `${baseUrl}/listado/curriculum`,
        data: function (data) {
            data.careerId = $("#career-select").val();
        },
        columns: [
            {
                data: "career",
                name: "career",
                title: "Carrera"
            },
            {
                data: "curriculum",
                name: "curriculum",
                title: "Plan de Estudio"
            },
            //{
            //    data: "academicProgram",
            //    name: "academicProgram",
            //    title: "Programa de Estudio"
            //},
            {
                data: "id",
                name: "id",
                title: "Opciones",
                sortable: false,
                filterable: false,
                render: function (data, row, type) {
                    var template = "-";

                    if (data.curricularDesignFile != null) {
                        template = "<a href='/documentos/" + data.curricularDesignFile +"' target='_blank' class='btn btn-primary m-btn btn-sm m-btn--icon btn-eye'><i class='la la-download'></i>Ver Malla</a>";
                    }

                    return template;
                }
            }
        ],
        draw: function () {
            var api = this.api();
            var rows = api.rows({ page: 'current' }).nodes();
            var last = null;
            api.column(0, { page: 'current' }).data().each(function (group, i) {
                if (last !== group) {
                    $(rows).eq(i).before(
                        '<tr class="group"><td colspan="4" style="text-align: left"><b> ESCUELA PROFESIONAL : ' + group + '</b></td></tr>'
                    );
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

    var select = {
        init: function () {
            $.ajax({
                type: "GET",
                url: "/carreras/get"
            })
                .done(function (e) {
                    $("#career-select").select2({
                        placeholder: "Seleccionar carrera",
                        data: e
                    });

                    $("#career-select").on("change", function () {
                        private.objects["tbl-data"].ajax.reload();
                    })
                })
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
        }
    }


}();

$(function () {
    studentsTable.init();
});