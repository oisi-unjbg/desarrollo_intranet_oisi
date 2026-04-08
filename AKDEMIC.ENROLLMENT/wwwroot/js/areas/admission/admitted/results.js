var InitApp = function () {
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: null
                }
            }
        },
        columns: [
            {
                field: "order",
                title: "#",
                width: 50,
                template: function (row, index) {
                    return index + 1;
                }
            },
            {
                field: "dni",
                title: "DNI"
            },
            {
                field: "name",
                title: "Postulante"
            },
            {
                field: "career",
                title: "Escuela Profesional"
            },
            {
                field: "score",
                title: "Puntaje"
            },
            {
                field: "meritOrder",
                title: "Mérito"
            },
            {
                field: "condition",
                title: "Estado",
                //template: function (row) {
                //    if (row.accepted) return '<span class="m-badge m-badge--success m-badge--wide">Admitido</span>';
                //    else return '<span class="m-badge m-badge--danger m-badge--wide">No admitido</span>';
                //}
            }
        ]
    }

    var select = {
        //init: function () {
        //    select.career.init();
        //},
        career: {
            init: function () {
                return $.ajax({
                    url: "/admision/no-regular/carreras/get".proto().parseURL()
                }).done(function (data) {
                    $("#career_list").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    }).on("change", function () {
                        datatable.load();
                    });
                });
            }
        }
    }

    var datatable = {
        object: null,
        init: function () {
            $.when(select.career.init()).done(function () {
                console.log("entro");
                datatable.load();
            });
        },
        //reload: function () {
        //    datatable.object.reload();
        //},
        load: function () {
            options.data.source.read.url = `/resultados-admision/get/${$("#career_list").val()}`.proto().parseURL();
            if (datatable.object !== null && datatable.object !== undefined) datatable.object.destroy();
            datatable.object = $(".m-datatable").mDatatable(options);
        }
    }

    return {
        init: function () {
            //select.init();
            datatable.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});
