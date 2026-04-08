var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/reserva-matricula/solicitudes/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        width: "150px"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "startDate",
                        title: "Inicio Reserva"
                    },
                    {
                        data: "endDate",
                        title: "Fin Reserva"
                    }
                ]
            }),
            init: function () {
                this.object = $("#students_table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    return {
        init: function () {
            datatable.students.init();
        }
    };
}();

$(function () {
    InitApp.init();
});