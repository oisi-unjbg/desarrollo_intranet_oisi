var ReportTable = function () {
    var datatable;
    var select2 = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/reportes/obtener-proveedores`.proto().parseURL()
        }).done(function (dataServer) {
            $("#provider_select").select2({
                data: dataServer,
                placeholder: "Seleccionar",
                allowClear: true
            });
            $("#provider_select").on('change', function () {
                if (datatable == undefined)
                    datatable = $(".report-datatable").DataTable(options);
                else
                    datatable.ajax.reload();
            });
        });
    };

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/reportes/get".proto().parseURL(),
            data: function (d) {
                d.search = $("#search").val();
                //d.startdate = $("#StartDate").val();
                //d.enddate = $("#EndDate").val();
                d.providerId = $("#provider_select").val();
            }
        },
        columns: [
            { title: "agrupación", data: "supplyName" },
            { title: "Código", data: "supplyOrderGeneratedId" },
            { title: "Nombre Insumo", data: "supplyName" },
            { title: "UND", data: "ummc" },
            { title: "Cantidad", data: "quantity_solicited" },
            { title: "Precio Unit.", data: "unitprice" },
            { title: "Total", data: "total" },
        ],
        order: [[0, 'asc']],
        columnDefs: [
            {
                visible: false,
                targets: [0, 2]
            },
        ],
        drawCallback: function (settings) {
            var api = this.api();
            var rows = api.rows({ page: 'all' }).nodes();
            var last = null;

            total = [];
            totalAmmount = [];
            api.column(0, { page: 'all' }).data().each(function (group, i) {
                group_assoc = group.replace(/\s/g, "_");
                ummc = api.column(3).data()[i];

                if (typeof total[group_assoc] != 'undefined') {
                    total[group_assoc] = parseFloat(total[group_assoc]) + parseFloat(api.column(4).data()[i]);
                    totalAmmount[group_assoc] = parseFloat(totalAmmount[group_assoc]) + parseFloat(api.column(6).data()[i]);
                } else {
                    total[group_assoc] = parseFloat(api.column(4).data()[i]);
                    totalAmmount[group_assoc] = parseFloat(api.column(6).data()[i]);
                }
                if (last !== group) {
                    //var txt=  (i!=0)?('<tr class="group group-last"><td colspan="1">TOTAL:</td>'):'' ;
                    $(rows).eq(i).before(
                        //txt+
                        '<tr class="group">' +
                        '<td colspan="1">' + group + '</td>' +//codigo
                        '<td colspan="1">' + ummc + '</td>' +//nombre
                        //'<td colspan="1" class="' + ummc + '"></td>' +//unidad de medida
                        '<td colspan="1" class="' + group_assoc + '"></td>' +//total
                        '<td></td>' +
                        '<td colspan="1" class="qty-' + group_assoc + '"></td>' +//precio unitario
                        '</tr>'
                    );
                    last = group;
                }
            });
            for (var key in total) {
                $("." + key).html(parseFloat(total[key]).toFixed(2));
                $(".qty-" + key).html("S/. " + parseFloat(totalAmmount[key]).toFixed(2));
            }
        },
    };

    return {
        init: function () {
            select2();
            datatable = $(".report-datatable").DataTable(options);
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
            $(".excel-file").on("click", function () {
                if ($("#provider_select").val() == undefined || $("#provider_select").val() == "" || $("#provider_select").val() == null || $("#provider_select").val() == _app.constants.guid.empty) {
                    toastr.error("Seleccion un proveedor", _app.constants.toastr.title.error);
                } else
                    window.open('/admin/reportes/reporte-insumos/excel?providerId=' + $("#provider_select").val(), "_blank");
            });
            $(".pdf-file").on("click", function () {
                if ($("#provider_select").val() == undefined || $("#provider_select").val() == "" || $("#provider_select").val() == null || $("#provider_select").val() == _app.constants.guid.empty) {
                    toastr.error("Seleccion un proveedor", _app.constants.toastr.title.error);
                } else
                    window.open('/admin/reportes/reporte-insumos/pdf?providerId=' + $("#provider_select").val(), "_blank");
            });
        }
    };
}();

$(function () {
    ReportTable.init();
});