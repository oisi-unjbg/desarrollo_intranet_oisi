var index = function () {

    var datatable = {
        files: {
            object: null,
            options: {
                ajax: {
                    url: `/postulante/archivos/get-datatable`,
                    data: function (data) {
                        data.search = $("#search").val();
                    },
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a target="_blank" href="/imagenes/${row.path}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a> `;
                            return tpm;
                        }
                    }
                ]
            },
            init: function () {
                $("#search").doneTyping(function () {
                    datatable.files.object.ajax.reload();
                })

                datatable.files.object = $("#files-datatable").DataTable(datatable.files.options);
            }
        },
        init: function () {
            datatable.files.init();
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