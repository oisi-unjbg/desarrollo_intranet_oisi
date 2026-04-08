var InitApp = function () {

    var datatable = {
        assistance: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/admin/reporte-docentes/detalle/${$("#SectionId").val()}/asistencia/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                columns: [
                    {
                        data: "student",
                        title: "Alumno"
                    },
                    {
                        data: "absences",
                        title: "Faltas"
                    },
                    {
                        data: "assisted",
                        title: "Asistidas"
                    },
                    {
                        data: "dictated",
                        title: "Dictadas"
                    }
                ]
            },
            init: function () {
                this.object = $("#assistance-table").DataTable(this.options);
            }
        },
        grade: {
            object: null,
            options: {
                serverSide: false
            },
            init: function () {
                this.object = $("#grade-table").DataTable(this.options);
            }
        },
        init: function () {
            this.assistance.init();
            this.grade.init();
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    };
}();

$(function () {
    InitApp.init();
});