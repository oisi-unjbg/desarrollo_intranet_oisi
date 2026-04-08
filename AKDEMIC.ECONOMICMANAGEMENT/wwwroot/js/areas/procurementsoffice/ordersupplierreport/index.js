var orderSupplierReport = (function () {
    var private = {
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        private.datatable.objects["order-supplier-report-datatable-get"].draw();
                    });

                    private.datatable.objects["order-supplier-report-datatable-get"] = $("#order-supplier-report-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                                data["userId"] = $("#order-supplier-report-header-form .user-select2").val();
                            },
                            url: "/oficinaadquisicion/proveedores/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Proveedor"
                            },
                            {
                                data: "ruc",
                                name: "ruc",
                                title: "RUC"
                            },
                            {
                                data: "user.fullName",
                                name: "user.fullName",
                                render: function (data, type, row, meta) {
                                    var render = "";
                                    if (row.user != null) {
                                        render += row.user.fullName;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                },
                                title: "Usuario"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <a class="btn btn-primary btn-sm m-btn m-btn--icon" href="${"/oficinaadquisicion/ordenes/reportes/proveedores/detalle/".proto().parseURL()}${row.id}"><span><i class="la la-eye"></i><span> Ver </span></span></a> 
                                    `;

                                    return render;
                                },
                                title: "Opciones"
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        modal: {
            objects: {}
        },
        select2: {
            load: {
                user: function () {
                    $("#order-supplier-report-header-form .user-select2").each(function (index, element) {
                        var jQueryElement = $(element);
                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var dropdownParent = jQueryElementModalParent.length > 0 ? jQueryElementModalParent : null;

                        private.select2.objects[`user-select2-${index}`] = jQueryElement.select2({
                            ajax: {
                                delay: 1000,
                                url: "/oficinaadquisicion/usuarios/select2/get".proto().parseURL()
                            },
                            allowClear: true,
                            dropdownParent: dropdownParent
                        });
                    });

                    $("#order-supplier-report-header-form .user-select2").on("change select2:select", function (e) {
                        private.datatable.objects["order-supplier-report-datatable-get"].draw();
                    });
                }
            },
            objects: {}
        },
        swal: {
            objects: {}
        }
    };

    return {
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            private.select2.load.user();
        }
    };
}());

$(function () {
    orderSupplierReport.init();
});
