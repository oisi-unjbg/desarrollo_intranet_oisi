var clinicHistoryDetails = function () {
    var datatable = null;
    var id = $("#Id").val();
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/topico/historiales-clinicos/receta/${id}`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: 'dateatention',
                title: 'Fecha de atención',
           
            },
            {
                field: 'reason',
                title: 'Razon/Motivo',
            
            },
            {
                field: 'doctor_name',
                title: 'Doctor responsable',
        
            },
            {
                field: "options",
                title: "Opciones",
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    return `<button data-id=${row.id}  class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail"<span><i class="la la-eye"> </i> </span> Ver Cita </span></span></button>`;
                }
            }
        ]
    }
    var loadDatatable = function () {

        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }

        datatable = $(".m-datatable").mDatatable(options);

        datatable.on('click', '.btn-detail', function () {
            var id = $(this).data("id");
            mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
            location.href = `/topico/historiales-clinicos/consulta/${id}`.proto().parseURL();
        });

    }
    return {
        load: function () {
            loadDatatable();
        }
    }
}();

$(function () {
    clinicHistoryDetails.load();
})