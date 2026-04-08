var cashierHistory = function () {

    var UserId = $("#UserId").val();

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/cajeros/${UserId}/historial/get-cajas`,
                type: "GET",
                data: function (data) {

                }
            },
            columns: [
                {
                    data: "date",
                    title : "Fecha"
                },
                {
                    data: "invoices",
                    title : "Nº Recibos"
                },
                {
                    data: "annulled",
                    title :"Anulados"
                },
                {
                    data: "initialAmount",
                    title : "Inicial"
                },
                {
                    data: "amountCollected",
                    title : "Recaudado"
                },
                {
                    data: "declaredAmount",
                    title : "Declarado"
                },
                {
                    title: "Opciones",
                    data: null,
                    orderable: false,
                    render: function (data) {
                        var tpm = "";
                        tpm += `<a href="/admin/cajeros/${UserId}/historial/get-cajas/detalle/${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-centers" title="Detalle"><i class="la la-eye"></i>Detalle</a>`;
                        return tpm;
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
    cashierHistory.init();
});