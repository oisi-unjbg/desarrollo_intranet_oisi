var PreuniversitaryPostulantPayments = function () {

    var postulantPaymentsDatatable = null;

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                postulantPaymentsDatatable.ajax.reload();
            });
        }
    };
    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "",
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { title: "Nombre", data: "fullName", orderable: false },
            { title: "DNI", data: "dni", orderable: false },
            { title: "Carrera", data: "career", orderable: false },
            {
                title: "Estado de pago",
                data: "isPaid",
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.isPaid) {
                        tmp += `<span class="m-badge  m-badge--success m-badge--wide">Pagado</span>`;
                    } else {
                        tmp += `<span class="m-badge  m-badge--danger m-badge--wide">Sin Pagar</span>`;
                    }
                    return tmp;
                }
            }                       
        ]
    };

    var datatable = {
        init: function (termId) {
            options.ajax.url = `/admin/reporte-deudas-pagos/postulantes-pagos/${termId}`.proto().parseURL();
            if (postulantPaymentsDatatable === null) {                           
                postulantPaymentsDatatable = $(".postulants-payments-datatable").DataTable(options);            
            }
            else {
                postulantPaymentsDatatable.destroy();
                $(".postulants-payments-datatable").empty();
                postulantPaymentsDatatable = $(".postulants-payments-datatable").DataTable(options);            
            }
        }      
    };    
    var select = {
        terms: {
            init: function () {
                $.ajax({
                    url: "/select2/periodos".proto().parseURL()
                }).done(function (result) {
                    $("#term_filter").on('change', function () {
                        var id = $(this).val();
                        datatable.init(id);
                    });
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $("#term_filter").val(result.selected.id).trigger("change");
                    } else {
                        $("#term_filter").trigger('change');
                    }
                    
                });
                
            }
        }
    };

    return {
        init: function () {         
            select.terms.init();
            inputs.init();

        }
    };
}();

$(function () {
    PreuniversitaryPostulantPayments.init();
});