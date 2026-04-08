var PreuniversitaryGradeReport = function () {

    var gradeReportDatatable = null;

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                gradeReportDatatable.ajax.reload();
            });
        }
    };

    var events = function () {
        gradeReportDatatable.on('click', '.btn-detail', function (e) {
            e.preventDefault();
            var id = $(this).data("id");
            window.location.href = `/admin/reporte-de-notas/detalle/${id}`.proto().parseURL();
        });
    }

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
            { title: "Nombre", data: "name", orderable: false },
            { title: "Apellido Paterno", data: "paternalName", orderable: false },
            { title: "Apellido Materno", data: "maternalName", orderable: false },
            { title: "DNI", data: "dni", orderable: false },    
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function (termId) {
            options.ajax.url = `/admin/reporte-de-notas/postulantes/${termId}`.proto().parseURL();
            if (gradeReportDatatable === null) {
                gradeReportDatatable = $(".grade-report-datatable").DataTable(options);
            }
            else {
                gradeReportDatatable.destroy();
                $(".grade-report-datatable").empty();
                gradeReportDatatable = $(".grade-report-datatable").DataTable(options);
            }
            events();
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
    PreuniversitaryGradeReport.init();
});