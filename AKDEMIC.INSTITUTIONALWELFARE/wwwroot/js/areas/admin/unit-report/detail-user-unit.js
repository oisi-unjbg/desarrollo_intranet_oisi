var Appointment = function () {

    var datatable = null;

    var id = $("#Id").val();
    var specialty = $("#SpecialtyName").val();

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/admin/reporte-unidades/${id}/detalle/get`.proto().parseURL(),
                }
            }
        },
        columns: [
            {
                field: 'code',
                title: 'Código',
                width: 70
            },
            {
                field: 'name',
                title: 'Nombre',
                width: 150
            },
            {
                field: 'email',
                title: 'Correo Electrónico',
                width: 150
            },

            {
                field: 'date',
                title: 'Fecha',
                width: 150
            },

            {
                field: "options",
                title: "Opciones",
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail"`;
                    tmp += `<span><i class="la la-eye"> </i> </span> Ficha </span></span></button> `;
                    return tmp;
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

            if (specialty == "Psicología") {
                location.href = `/doctor/historial-de-citas/ficha/${id}?toAdmin=true`.proto().parseURL();
            }
            else if (specialty == "Nutrición") {

                location.href = `/nutricion/historial-de-citas/ficha/${id}?toAdmin=true`.proto().parseURL();
            }
            else if (specialty == "Tópico") {
                location.href = `/topico/historial-de-citas/consulta/${id}?toAdmin=true`.proto().parseURL();
            }
            else {
                toastr.error("No esa Unidad.", _app.constants.toastr.title.error);
                if (e != null) $("#alert-text").html("No esa Unidad.");
                else $("#alert-text").html(_app.constants.toastr.message.error.task);
                $("#m-form_alert").removeClass("m--hide").show();
            }

        });


    }

    return {
        init: function () {
            loadDatatable();
        }
    }
}();

$(function () {
    Appointment.init();
});