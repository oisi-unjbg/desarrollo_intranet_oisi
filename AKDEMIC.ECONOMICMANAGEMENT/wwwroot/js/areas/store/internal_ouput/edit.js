var edit = function () {

    var InternalOuputId = $("#Id").val();

    var datatable = {
        items: {
            object: null,
            options: {
                ajax: {
                    url: "/salida-almacen/get-salidas-detalle-items",
                    type: "GET",
                    data: function (data) {
                        data.internalOutputId = InternalOuputId;
                    }
                },
                columns: [
                    {
                        data: "code",
                        title : "Cod"
                    },
                    {
                        data: "description",
                        title : "Descripción"
                    },
                    {
                        data: "quantity",
                        title : "Cant. Enviada"
                    }
                ]
            },
            init: function () {
                datatable.items.object = $("#data-table").DataTable(datatable.items.options);
            }
        },
        init: function () {
            datatable.items.init();
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(() => {
    edit.init();
});