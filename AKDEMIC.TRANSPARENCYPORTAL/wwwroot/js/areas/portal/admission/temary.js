var itemsTable = function () {
    var baseUrl = "/admision";

    var private = {
        objects: {}
    };

    var options = getDataTableConfigurationPortal({
        url: "",
        columns: [
            {
                data: "nameCourse",
                name: "nameCourse",
                title: "Curso"
            },
            {
                data: "nameTemary",
                name: "nameTemary",
                title: "Tema"
            },
            {
                data: "quantityQuestions",
                name: "quantityQuestions",
                title: "Preguntas"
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

    var optionsfaculties = getDataTableConfigurationPortal({
        url: "",
        columns: [
            {
                data: "name",
                name: "name",
                title: "Facultades"
            }
        ]
    });

    var events = {
        init: function() {
            $(".active_table").one("click",function() {
                var vl = $(this).data("item");
                var vlsub = $(this).data("subitem");

                options.ajax.url = `${baseUrl}/lista/temario/${vl}`;
                optionsfaculties.ajax.url = `${baseUrl}/lista/facultades/${vlsub}`;
                $(`#dt_${vl}`).DataTable(options);
                $(`#dtf_${vl}_${vlsub}`).DataTable(optionsfaculties);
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