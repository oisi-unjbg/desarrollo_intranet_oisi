var reportTable = function () {
    var datatable;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/reportes/get-consolidado".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.search = $("#search").val();
            },
            dataSrc: function (json) {
                return json.data;
            }
        },
        columns: [
            { title: "", data: "groupname" },
            { title: "Proveedor", data: "provider" },
            { title: "", data: "purchaseId" },
            // { title: "N°", data: "supplyOrderGeneratedId" },
            {
                title: "Nombre Insumo",
                data: null,
                render: function (data) {
                    return data.providerSupplyGeneratedId + " - " + data.supplyName;
                }
            },
            { title: "UND", data: "ummc", orderable: false },
            { title: "Precio en Orden", data: "totalprice", orderable: false },
            /***************************************************/
            { title: "Enero", data: "m1", orderable: false },
            { title: "Febrero", data: "m2", orderable: false },
            { title: "Marzo", data: "m3", orderable: false },
            { title: "Abril", data: "m4", orderable: false },
            { title: "Mayo", data: "m5", orderable: false },
            { title: "Junio", data: "m6", orderable: false },
            { title: "Julio", data: "m7", orderable: false },
            { title: "Agosto", data: "m8", orderable: false },
            { title: "Septiembre", data: "m9", orderable: false },
            { title: "Octubre", data: "m10", orderable: false },
            { title: "Noviembre", data: "m11", orderable: false },
            { title: "Diciembre", data: "m12", orderable: false },
            /***************************************************/
            { title: "Total", data: "total", orderable: false },
            { title: "Saldo", data: "balance", orderable: false },
            { title: "%", data: "progress", orderable: false },
        ],
        order: [[0, 'asc']],
        // rowGroup: {
        //     dataSrc: "provider"
        // },
        drawCallback: function (settings) {
            var api = this.api();
            var rows = api.rows({ page: 'current' }).nodes();
            var last = null;

            var CommentCol = -1;

            datatable.each(api.columns().header(), function (e, i) {
                if (e.innerHTML == "Comments") {
                    CommentCol = i;
                }
            })

            api.column(0, { page: 'current' }).data().each(function (group, i, $currTable) {
                if (last !== group) {
                    $(rows).eq(i).before(
                        '<tr class="group">' +
                        '<td class="nowrap" colspan="1">' + api.column(2).data()[i] +
                        '</td>' +
                        '<td colspan="17">' + api.column(1).data()[i] + '</td>' +
                        '</tr>'
                    );

                    last = group;
                }
            });
        },
        columnDefs: [
            {
                visible: false,
                targets: [0, 1, 2]
            }
        ],
    };

    return {
        init: function () {
            //select2();
            datatable = $(".report-datatable").DataTable(options);

            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });

            $(".excel-file").on("click", function () {
                window.open('/admin/reportes/reporte-proveedor/excel', "_blank");
            });
            $(".pdf-file").on("click", function () {
                window.open('/admin/reportes/reporte-proveedor/pdf', "_blank");
            });
        }
    };
}();

$(function () {
    reportTable.init();
});