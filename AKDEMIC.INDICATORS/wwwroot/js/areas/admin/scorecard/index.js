var Datatable = function () {
    var id = "#datatable";
    var datatable;

    var options = {
        pagination: false,
        search: {
            input: $("#search")
        },
        data: {
            source: {
                read: {
                    method: "GET"
                }
            }
        },
        columns: [
            {
                field: "balance",
                title: "Dimensión",
                width: 270
            },
            {
                field: "detail",
                title: "Nombre"
            },
            //{
            //    field: "type",
            //    title: "Tipo",
            //    width: 100,
            //    sortable: false,
            //    filterable: false,
            //    template: function (row, index) {
            //        var template = '';
            //        template += "<input id='Cards_" + index + "_Id' name='Cards[" + index + "].Id' type='hidden' value='" + row.id + "'/>";
            //        template += '<label class="m-checkbox m-checkbox--bold"><input id="Cards_' + index + '_Quantity" name="Cards[' + index + '].Quantity" type="checkbox" value="true" ' + (row.quantity == true ? "checked" : "") +'>Porcentaje<span></span></label>'
            //        return template;
            //    }
            //},
            {
                field: "status",
                title: "Meta",
                textAlign: "center",
                width: 100,
                sortable: false,
                filterable: false,
                template: function (row, index) {
                    var template = "";
                    template += "<input id='Cards_" + index + "_Id' name='Cards[" + index + "].Id' type='hidden' value='" + row.id + "'/>";
                    template += '<input id="Cards_' + index + '_Value" name="Cards[' + index + '].Value" class="form-control" value="' + row.value + '" required/>';
                    return template;
                }
            }
        ]
    };

    var events = {
        init: function () {
            $(".btn-result").on("click", function () {
                location.href = `/admin/gestion-calidad/resumen`.proto().parseURL();
            });
            $(".btn-dashboard").on("click", function () {
                location.href = `/admin/gestion-calidad/dashboard`.proto().parseURL();
            });
        }
    };
    var loadDatatable = function () {
        if (datatable !== undefined)
            datatable.destroy();
        options.data.source.read.url = ("/admin/gestion-calidad/get").proto().parseURL();
        datatable = $(id).mDatatable(options);
        $(datatable).on("m-datatable--on-layout-updated", function () {
            events.init();
        });
    };
    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

$(function () {
    Datatable.init();
});