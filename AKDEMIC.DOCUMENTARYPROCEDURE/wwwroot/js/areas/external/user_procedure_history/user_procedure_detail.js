var index = function () {

    var UserProcedureId = $("#Id").val();

    var datatable = {
        user_files: {
            object: null,
            options: {
                ajax: {
                    url: `/externo/historial-tramites/${UserProcedureId}/detalle-solicitud/archivos-adjuntos`,
                    type : "GET"
                },
                columns: [
                    {
                        data: "filename",
                        title :"Nombre"
                    },
                    {
                        data: null,
                        title: "Archivos",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a target="_blank" href="/pdf/${row.path}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            init: function () {
                datatable.user_files.object = $("#table_user_files").DataTable(datatable.user_files.options);
            }
        },
        init: function () {
            datatable.user_files.init();
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});