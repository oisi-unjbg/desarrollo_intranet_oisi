var documents = function () {
    var datatable;

    var options = {
        search: {
            input: $("#search")
        },
        data: {
            type: 'remote',
            source: {
                read: {
                    method: 'GET',
                    url: `/coordinador-academico/documentos-digitales/get`.proto().parseURL(),
                },
            }
        },
        columns: [
            {
                field: 'title',
                title: 'Título',
            },
            {
                field: 'type',
                title: 'Tipo',
            },
            {
                field: 'classD',
                title: 'Clase',
            },
            {
                field: 'careerName',
                title: 'Carrera',
            },
            {
                field: 'options',
                title: 'Opciones',
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var tmp = `<a href='/documentos/${row.fileUrl}' target='_blank' class="btn btn-primary btn-sm m-btn m-btn--icon" title="Descargar"><span><i class="la la-download"></i><span>Descargar</span></span></a>`;
                    return tmp;
                }
            }
        ]
    };



    var events = {

        careers: {
            init: function () {
                $.ajax({
                    url: "/facultades-escuela/carreras/v2/get".proto().parseURL()
                }).done(function (data) {
                    $(".carrerid-select2").select2({
                        data: data.items
                    });
                });
            }
        },
        init: function () {

        }
    };

    return {
        init: function () {
            datatable = $(".m-datatable").mDatatable(options);
            events.init();
        }
    }
}();

$(function () {
    documents.init();
});