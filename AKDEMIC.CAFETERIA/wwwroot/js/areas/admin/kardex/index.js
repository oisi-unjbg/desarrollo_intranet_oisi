var KardexTable = function () {
    var datatable;
    var select2 = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/kardex/obtener-proveedores`.proto().parseURL()
        }).done(function (dataServer) {
            $("#provider_select").select2({
                data: dataServer,
                placeholder: "Seleccionar",
                allowClear: true
            });
            $("#provider_select").on('change', function () {
                datatable.ajax.reload();
            });
        });
    };

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/kardex/get".proto().parseURL(),
            data: function (d) {
                d.search = $("#search").val();
                d.startdate = $("#StartDate").val();
                d.enddate = $("#EndDate").val();
                d.type = $("#Type").val();
                d.providerId = $("#provider_select").val();
            }
        },
        columns: [
            { title: "Cod. Clasificador", data: "classifierCode" },
            { title: "Nombre Insumo", data: "supplyName" },
            {
                title: "Movimiento", data: null, render: function (data) {
                    if (data.type === 1) {
                        return `<span class="m-badge m-badge--success m-badge--wide">${data.formmatedType}</span>`;
                    } else {
                        return `<span class="m-badge m-badge--danger m-badge--wide">${data.formmatedType}</span>`;
                    }
                }
            },
            { title: "Unidad Medida", data: "unitMeasurement" },
            { title: "Fecha", data: "createdAt" }, 
            { title: "Cantidad", data: "quantity" }, 
           
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: "Excel",
                action: function () {
                    var startdate = $("#StartDate").val();
                    var enddate = $("#EndDate").val();
                    var type = $("#Type").val();
                    var providerId = $("#provider_select").val();

                    var url = `/admin/kardex/excel?startdate=${startdate}&enddate=${enddate}&type=${type}&providerId=${providerId}`;

                    window.open(url, "_blank");
                }
            },
        ]
    };

    return {
        init: function () {
            select2();
            datatable = $(".kardex-datatable").DataTable(options);
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
            $("#StartDate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            }).on("change", function () {
                datatable.ajax.reload();
            });
            $("#EndDate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            }).on("change", function () {
                datatable.ajax.reload();
            });
            $.ajax({
                url: (`/admin/kardex/tipos/get`).proto().parseURL()
            }).done(function (data) {
                $("#Type").select2({
                    placeholder: "Seleccione un tipo",
                    data: data.items
                }).on("change", function () {
                    datatable.ajax.reload();
                });
            });
        }
    };
}();

$(function () {
    
    KardexTable.init();   
});