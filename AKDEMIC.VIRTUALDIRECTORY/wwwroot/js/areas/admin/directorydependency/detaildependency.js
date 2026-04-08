var PeopleInChargeTable = function(){
    var dependencyId = $("#Id").val();
    var datatable;
    var options = {
        ajax: {
            url: `/admin/directorio-area/${dependencyId}/trabajadores/get`.proto().parseURL(),
            type: "GET",
            data: {

            }
        },
        columns: [
            {
                data: "name",
                title: "Nombre",
            },
            {
                data: "email",
                title: "Correo",
            },
            {
                data: "phoneNumber",
                title: "Teléfono",
            },
            {
                data: "annex",
                title: "Anexo",
            },
            {
                data: "charge",
                title: "Cargo",
            }
        ]
    };   

    return {
        init: function () {
            datatable = $("#ajax_data").DataTable(options);
        }
    };
}();

$(document).ready(function () {
    PeopleInChargeTable.init();
});