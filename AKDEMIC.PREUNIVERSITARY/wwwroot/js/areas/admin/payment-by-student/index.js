var PreuniversitaryPostulantPaymentsByStudent = function () {

    var postulantPaymentsDatatableByStudent = null;

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                postulantPaymentsDatatableByStudent.ajax.reload();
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
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-edit"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
            
        ]
    };

    var datatable = {
        init: function (termId) {
            options.ajax.url = `/admin/pagos-por-estudiante/postulantes-periodo/${termId}`.proto().parseURL();
            if (postulantPaymentsDatatableByStudent === null) {
                postulantPaymentsDatatableByStudent = $(".postulants-datatable").DataTable(options);
                events();
            }
            else {
                postulantPaymentsDatatableByStudent.destroy();
                $(".postulants-datatable").empty();
                postulantPaymentsDatatableByStudent = $(".postulants-datatable").DataTable(options);
                events();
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

    var events = function () {
        postulantPaymentsDatatableByStudent.on("click", ".btn-detail", function () {
            let id = $(this).data("id");
            window.location.href = `/admin/pagos-por-estudiante/detalle/${id}`;
        });

    };

    return {
        init: function () {
            select.terms.init();
            inputs.init();

        }
    };
}();

$(function () {
    PreuniversitaryPostulantPaymentsByStudent.init();
});