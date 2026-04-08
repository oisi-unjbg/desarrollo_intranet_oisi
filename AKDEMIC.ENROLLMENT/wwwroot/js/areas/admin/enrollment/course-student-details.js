var studentId = $("#studentId").val();
var CourseEnrolledTable = function () {
    var courseDatatable;

    var options = {
        ajax: {
            url: `/admin/matricula/alumno/${studentId}/cursos-matriculados`.proto().parseURL(),
            type: "GET",
            data: function (data) {
                data.termId = $("#termId").val();
            },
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
        createdRow: function (row, data, dataIndex) {
            if (data.isElective) {
                $(row).addClass('m--font-info');
            }
        },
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
        }
    };

    var tableInitializer = function () {
        courseDatatable = $("#courses_enrolled_table").DataTable(options);
    };

    return {
        init: function () {
            tableInitializer();
        },
        reloadTable: function (callback = null) {
            courseDatatable.ajax.reload(callback);
        },
        totalRows: function () {
            return courseDatatable.data().count();
        },
        table: function () {
            return courseDatatable;
        }
    };
}();



$(function () {
    CourseEnrolledTable.init();
});