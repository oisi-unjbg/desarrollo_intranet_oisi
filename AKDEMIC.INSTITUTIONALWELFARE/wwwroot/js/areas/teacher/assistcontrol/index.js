var reportAssistControl = function () {
    var datatable = null;
    var loadDatatable = function () {

        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }

        datatable = $(".m-datatable-courses").mDatatable(options);
        datatable.on('click', '.btn-detail', function () {
            var tid = $(this).data('id');            
            location.href = `/profesor/reporte_asistencia/secciones/detalles/${tid}`.proto().parseURL();
        });
        datatable.on('click', '.btn-assistance', function () {
            var tid = $(this).data('id');
            location.href = `/profesor/reporte_asistencia/asistencias/${tid}`.proto().parseURL();
        });
    }
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/profesor/reporte_asistencia/cursos`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: 'code',
                title: 'Código',
                width: 150
            },            
            {
                field: 'name',
                title: 'Nombre',
                width: 150
            },
            {
                field: 'sectioncode',
                title: 'Código de Sección',
                width: 150
            },
            {
                field: "options",
                title: "Opciones",
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var template = "";
                    template += `<button data-id="${row.idsection}" class="btn btn-secondary btn-sm m-btn m-btn--icon btn-assistance"<span><i class="la la-list"> </i> </span>Tomar Asist.</span></span></button>`;
                    template+= `<button data-id="${row.idsection}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail"<span><i class="la la-eye"> </i> </span>Ver Reporte </span></span></button>`;
                    return template;
                }
            }
            ]
       
    }

    return {
        load: function () {
           loadDatatable();
        }
    }
}();

$(function () {
    reportAssistControl.load();
})