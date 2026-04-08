var OrderDetail = function () {
    var RequirementId = $("#RequirementId").val();
    var Id = $("#Id").val();
    var private = {
        objects: {}
    };

    var events = function () {
        private.objects["tbl-files"].on("click", ".download", function () {
            var aid = $(this).data("id");
            $.fileDownload(`/admin/ordenes/descargar-archivo/${aid}`.proto().parseURL(), {
                httpMethod: 'GET', successCallback: function (url) {

                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }
            });
        });
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/ordenes/archivos-de-cambios/${Id}/list`.proto().parseURL()
        },
        columns: [

            { data: "fileName" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button type="button" class="btn btn-secondary btn-sm download" data-id="${data.id}" > <i class="flaticon-download"></i> </button>`;
                }
            }
        ]
    };
    var dataTable = {
        init: function () {
            private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
            events();
        }
    };

    var datatables = {
        expenses: {
            object: null,
            options: {
                ajax: {
                    type: "GET",
                    dataType: "JSON",
                    url: `/admin/ordenes/${Id}/gastos/get`.proto().parseURL()
                },
                columns: [
                    {
                        title: "Concepto",
                        data: "concept"
                    },
                    {
                        title: "Recibo",
                        data: "receipt"
                    },
                    {
                        title: "Monto",
                        data: "amount"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    }
                ]
            },
            init: function () {
                this.object = $("#expenses-table").DataTable(this.options);
            }
        }
    };

    return {
        init: function () {
            dataTable.init();
            datatables.expenses.init();
        }
    };
}();
$(function () {
    OrderDetail.init();
});