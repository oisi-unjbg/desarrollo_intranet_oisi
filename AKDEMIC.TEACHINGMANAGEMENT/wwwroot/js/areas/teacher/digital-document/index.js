var index = function () {

    var datatable = {
        digitalDocument: {
            object : null,
            options: {
                ajax: {
                    url: '/docente/documentos-digitales/get-datatable',
                    type: "GET"
                },
                columns: [
                    {
                        data: "title",
                        title: "Título"
                    },
                    {
                        data: "type",
                        title: "Tipo"
                    },
                    {
                        data: "classD",
                        title: "Clase"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        data: function (row) {
                            var tpm = `<a href="/imagenes/${row.fileUrl}" target="_blank" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            init: function () {
                datatable.digitalDocument.object = $("#data-table").DataTable(datatable.digitalDocument.options);
            }
        },
        init: function () {
            datatable.digitalDocument.init();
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
