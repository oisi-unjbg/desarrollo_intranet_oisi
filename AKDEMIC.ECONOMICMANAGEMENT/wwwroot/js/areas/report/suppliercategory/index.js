var InitApp = function () {
    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/proveedores-por-rubro/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                        data.supplierCategoryId = $("#supplierCategoryId").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "RUC",
                        data: "ruc"
                    },
                    {
                        title: "Dirección",
                        data: "address"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Estado",
                        data: "state"
                    },
                    {
                        title: "Rubro",
                        data: "supplierCategory"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var select2 = {
        init: function () {
            this.supplierCategories.init();
        },
        supplierCategories: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/proveedor-rubros/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#supplierCategoryId").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#supplierCategoryId").on("change", function () {
                    datatable.report.reload();
                });
            }
        },

    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})