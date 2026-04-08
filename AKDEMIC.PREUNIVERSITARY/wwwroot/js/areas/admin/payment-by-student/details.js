var PreuniversitaryStudentPaymentDetail = function () {
    var id = $("#Id").val();
    var postulantStudentPaymentDetailDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: `/admin/pagos-por-estudiante/postulantes-pagos/detalle/${id}`.proto().parseURL()
        },
        columns: [
            { title: "Concepto de pago", data: "paymenConcept", orderable: false },
            { title: "Monto", data: "price", orderable: false },
            { title: "Fecha de emisión", data: "issueDate", orderable: false },           
            { title: "Fecha de pago", data: "paymentDate", orderable: false }
           
        ]
    };

    var datatable = {
        init: function () {
            if (postulantStudentPaymentDetailDatatable === null) {
                postulantStudentPaymentDetailDatatable = $(".payment-students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                postulantStudentPaymentDetailDatatable.ajax.reload();
            }
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    };
}();

$(function () {
    PreuniversitaryStudentPaymentDetail.init();
});