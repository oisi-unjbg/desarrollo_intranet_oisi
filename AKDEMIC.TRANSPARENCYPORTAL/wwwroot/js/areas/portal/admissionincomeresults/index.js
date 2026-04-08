var itemsTable = function () {
    var baseUrl = "/resultados";

    var private = {
        objects: {}
    };

    var optionsoldyear = getDataTableConfigurationPortal({
        url: "",
        columns: [
            {
                data: "nameFaculty",
                name: "nameFaculty",
                title: "Facultad"
            },
            {
                data: "name",
                name: "name",
                title: "Carrera"
            },
            {
                data: "quantitytPostulants",
                name: "quantitytPostulants",
                title: "Postulantes"
            },
            {
                data: "quantitytAdmitted",
                name: "quantitytAdmitted",
                title: "Ingresantes"
            }
        ],
        draw: function () {
            var api = this.api();
            var rows = api.rows({ page: 'current' }).nodes();
            var last = null;
            api.column(0, { page: 'current' }).data().each(function (group, i) {
                if (last !== group) {
                    $(rows).eq(i).before(
                        '<tr class="group"><td colspan="3" style="text-align: left"><b>' + group + ' </b></td></tr>'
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

    var optionsyear = getDataTableConfigurationPortal({
        url: "",
        columns: [
            {
                data: "nameFaculty",
                name: "nameFaculty",
                title: "Facultad"
            },
            {
                data: "name",
                name: "name",
                title: "Carrera"
            },
            {
                data: "quantitytPostulants",
                name: "quantitytPostulants",
                title: "Postulantes"
            },
            {
                data: "quantitytAdmitted",
                name: "quantitytAdmitted",
                title: "Ingresantes"
            }
        ],
        draw: function () {
            var api = this.api();
            var rows = api.rows({ page: 'current' }).nodes();
            var last = null;
            api.column(0, { page: 'current' }).data().each(function (group, i) {
                if (last !== group) {
                    $(rows).eq(i).before(
                        '<tr class="group"><td colspan="3" style="text-align: left"><b>' + group + ' </b></td></tr>'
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

    var events = {
        init: function () {
            $(".active_table").one("click", function () {
                console.log("active table");
                var vl = $(this).data("item");
                var year = $(this).data("year");

                optionsyear.ajax.url = `${baseUrl}/lista/students/${vl}/${year}`;
                optionsoldyear.ajax.url = `${baseUrl}/lista/students/${vl}/${(year * 1) - 1}`;
                $(`#dt_${(year * 1) - 1}_${vl}`).DataTable(optionsoldyear);
                $(`#dt_${year}_${vl}`).DataTable(optionsyear);
            });
        }
    }

    return {
        init: function () {
            events.init();
        }
    }


}();

$(function () {
    itemsTable.init();
});