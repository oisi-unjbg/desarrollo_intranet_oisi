var InitApp = function () {

    var datatable = {
        orders: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                url: "/tesoreria/ordenes-compra/get".proto().parseURL(),
                data: function (data) {
                    data.dependencyId = $("#dependencySelect").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Orden de Compra",
                        data: "order"
                    },
                    {
                        title: "Dependencia",
                        data: "dependency"
                    },
                    {
                        title: "Fecha Inicio",
                        data: "startDate"
                    },
                    {
                        title: "Fecha Fin",
                        data: "endDate"
                    },
                    {
                        title: "Estado",
                        data: "status"
                    },
                    //{
                    //    title: "Opciones",
                    //    data: null,
                    //    render: function (data) {
                    //        var detailUrl = `/tesoreria/ordenes-compra/${data.id}/detalle`.proto().parseURL();

                    //        var template = "";
                    //        //Detail
                    //        template += `<a href="${detailUrl}"  `;
                    //        template += "class='btn btn-secondary ";
                    //        template += "m-btn btn-sm m-btn--icon btn-detail' ";
                    //        template += " data-id='" + data.id + "'>";
                    //        template += "<span><i class='flaticon-eye'></i></span></a> ";

                    //        return template;
                    //    }
                    //}
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/v2/get".proto().parseURL()
                }).done(function (data) {

                    $("#dependencySelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.dependencies.events();

                    datatable.orders.init();
                });
            },
            events: function () {
                $("#dependencySelect").on("change", function () {
                    datatable.orders.reload();
                });
            }
        },
        init: function () {
            this.dependencies.init();
        }
    };

    return {
        init: function () {
            select.dependencies.init();
            //datatable.orders.init();
        }
    };
}();

$(function () {
    InitApp.init();
});