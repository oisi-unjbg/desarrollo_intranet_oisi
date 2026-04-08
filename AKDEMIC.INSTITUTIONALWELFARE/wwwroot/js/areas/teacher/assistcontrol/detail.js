var reportAssistControlDetails = function () {
    var datatable = null;
    var sid = $("#IdSection").val();
    var loadDatatable = function () {

        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }

        datatable = $(".m-datatable-students").mDatatable(options);
      
    }
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/profesor/reporte_asistencia/alumnos/get/${sid}`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: 'fullname',
                title: 'Nombres Completos',
                width: 150
            },
            {
                field: 'absences',
                title: 'Faltas',
                width: 150
            },
            {
                field: 'assisted',
                title: 'Asistencias',
                width: 150
            },
            {
                field: 'maxAbsences',
                title: 'Max.Faltas',
                width: 150
            },
            {
                field: 'dictated',
                title: 'Clases Dictadas',
                width: 70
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
    reportAssistControlDetails.load();
})