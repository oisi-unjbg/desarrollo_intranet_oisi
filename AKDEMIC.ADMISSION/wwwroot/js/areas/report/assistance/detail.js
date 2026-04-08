var InitApp = function () {
    var classroomId = $("#classromId").val();

    var datatable = {
        postulants: {
            object: null,
            options: {
                info: true,
                ajax: {
                    url: `/reporte/asistencia-examen/por-aula/${classroomId}/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        data: "document",
                        title: "Documento"
                    },
                    {
                        data: "name",
                        title: "Nombre completo"
                    },
                    {
                        data: "status",
                        title: "Estado"
                    }
                    
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        }
    };

    return {
        init: function () {
            datatable.postulants.init();
        }
    };
}();

$(function () {
    InitApp.init();
});