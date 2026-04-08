var studentId = $("#student_id").val();
var CourseEnrolledTable = function () {
    var courseDatatable;

    var options = {
        ajax: {
            url: `/admin/matricula/alumno/${studentId}/cursos-matriculados`.proto().parseURL(),
            type: "GET",
            dataSrc: ""
        },
        serverSide: false,
        paging: false,
        columns: [
            {
                data: "year",
                title: "Ciclo",
                width: 50
            },
            {
                data: "code",
                title: "Código",
                width: 70
            },
            {
                data: "course",
                title: "Curso"
            },
            {
                data: "section",
                title: "Sección",
                width: 70
            },
            {
                data: "vacancies",
                title: "Vacantes",
                width: 70
            },
            {
                data: "credits",
                title: "Créditos",
                width: 70
            }
        ],
        footerCallback: function (row, data, start, end, display) {
            var api = this.api();

            // Remove the formatting to get integer data for summation
            var intVal = function (i) {
                return typeof i === 'string' ?
                    i.replace(/[\$,]/g, '') * 1 :
                    typeof i === 'number' ?
                        i : 0;
            };

            // Total over all pages
            total = api
                .column(5)
                .data()
                .reduce(function (a, b) {
                    return intVal(a) + intVal(b);
                }, 0);

            // Update footer
            $(api.column(5).footer()).html(total);
        },
        dom: 'Brtip',
        buttons: [
            {
                extend: "excel",
                footer: true,
                title: "Listado de Aulas"
            },
            {
                extend: "pdf",
                title: "Listado de Aulas",
                exportOptions: {
                    columns: [0, 1, 2, 3, 4]
                }
            }
        ]
    };

    var tableInitializer = function () {
        courseDatatable = $("#courses_enrolled_table").DataTable(options);
    };

    return {
        init: function () {
            tableInitializer();
        },
        reloadTable: function () {
            courseDatatable.reload();
        },
        totalRows: function () {
            //if (courseDatatable.getTotalRows() === 0) return 0;
            //return courseDatatable.getTotalRows();
        }
    };
}();

$(function () {
    CourseEnrolledTable.init();
});