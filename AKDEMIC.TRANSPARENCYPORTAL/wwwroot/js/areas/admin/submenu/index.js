var index = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/administrador/sub-menu/get",
                type: "GET"
            },
            columns: [
                {
                    title: "Menu Padre",
                    data: "menu"
                },
                {
                    title: "Nombre",
                    data :"name"
                },
                {
                    title: "Opciones",
                    data: null,
                    render: function (row) {
                        var template = "";
                        template += `<a href='/administrador/sub-menu/editar/${row.id}' class='btn btn-primary btn-sm m-btn m-btn--icon' title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></a>`;
                        return template;
                    }
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});

