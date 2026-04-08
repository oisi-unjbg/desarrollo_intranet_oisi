var StudentAssistanceReport = function () {

    var studentsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/reportes/asistencia-estudiante/get".proto().parseURL(),
            data: function (d) {
                d.preuniversitaryTermId = $("#term_filter").val();
            }
        },
        columns: [
            { title: "Nombre", data: "name" },
            { title: "Usuario", data: "userName" },
            { title: "Correo Electrónico", data: "email" },
            { title: "Teléfono", data: "phoneNumber" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<a href="/reportes/asistencia-estudiante/periodo/${$("#term_filter").val()}/alumno/${row.id}/detalle" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-bar-chart"></i><span>Ver Reporte</span></span></a> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
            }
            else {
                studentsDatatable.ajax.reload();
            }
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/select2/periodos".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").on("change", function () {
                        datatable.init();
                    }).select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $(".select2-terms").val(result.selected.id).trigger("change");
                    }
                });
            }
        }
    };

    return {
        init: function () {
            select2.init();
        }
    }
}();

$(function () {
    StudentAssistanceReport.init();
});