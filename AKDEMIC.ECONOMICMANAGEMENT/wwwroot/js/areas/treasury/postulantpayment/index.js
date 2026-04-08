var postulantPayment = function () {
    var datatable = null;

    var loadDatatable = function () {

        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }
        //options.data.source.read.url = `/pago-postulante/get`.proto().parseURL();
        datatable = $(".m-datatable").mDatatable(options);
        datatable.on('click', '.btn-pay', function () {
            var id = $(this).data("id");
            _app.modules.form.post("/pago-postulante/recibo/generar".proto().parseURL(), { id: id });
        });

    }
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/pago-postulante/get`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: 'dni',
                title: 'DNI',
                width: 90
            },
            {
                field: 'fullname',
                title: 'Nombres Completos',
                width: 180
            },
            {
                field: 'registerdate',
                title: 'Fecha de registro',
                width: 150
            },
            {
                field: 'postulantto',
                title: 'Carrera a postular',
                width: 180
            },
            {
                field: 'modality',
                title: 'Modalidad de postulante',
                textAlign: "center",
                width: 180
            },
            {
                field: 'status',
                title: 'Estado',
                width: 100,
                template: function (row) {
                    if (row.wasPaid) {
                        return `<span class="m-badge m-badge--primary m-badge--wide">Cancelado</span>`;
                    } else {
                        return `<span class="m-badge m-badge--secondary m-badge--wide">Pendiente</span>`;
                    }
                }
            },
            {
                field: 'Pagar',
                title: 'Pagar',
                textAlign: 'center',
                width: 110,
                template: function (row) {
                    if (row.wasPaid) {
                        return "---";
                    } else {
                        return `<button type="button" data-id="${row.id}" class="m-btn btn btn-sm btn-primary btn-pay"><i class="la la-dollar"></i> Pagar</button>`;
                    }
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
    postulantPayment.load();
})