var index = function () {

    var datatable = {
        history: {
            object: null,
            options: {
                ajax: {
                    url: `/externo/historial-tramites/get`,
                    type: "GET",
                },
                columns: [
                    {
                        data: "createdFormattedDate",
                        title: "Fec. Solicitud",
                        orderable: false
                    },
                    {
                        data: "procedure.name",
                        title: "Nombre del Trámite",
                        orderable: false
                    },
                    {
                        data: "statusString",
                        title: "Estado",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/externo/historial-tramites/${row.id}/detalle-solicitud" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.history.object.ajax.reload();
            },
            init: function () {
                datatable.history.object = $("#data-table").DataTable(datatable.history.options);
            }
        },
        init: function () {
            datatable.history.init();
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});