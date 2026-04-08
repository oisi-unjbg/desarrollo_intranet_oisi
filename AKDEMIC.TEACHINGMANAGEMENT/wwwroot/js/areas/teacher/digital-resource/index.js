var index = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/teacher/recursos-digitales/get`,
                type: "GET",
                data: function (data) {
                    data.searchValue = $("#search").val();
                }
            },
            columns: [
                {
                    data: "title",
                    title: "Título"
                },
                {
                    data: "tipo",
                    title: "Tipo"
                },
                {
                    data: "createdAtFormatted",
                    title: "Fec. Subida"
                },
                {
                    data: "sorter",
                    title: "Clasificador"
                },
                {
                    data: "careers",
                    title: "Carrera"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tpm = "";
                        tpm += `<a target="_blank" href="/documentos/${row.fileUrl}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Descagar"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
                        return tpm;
                    }
                }
            ]
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    };

    return {
        init: function () {
            events.init();
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});