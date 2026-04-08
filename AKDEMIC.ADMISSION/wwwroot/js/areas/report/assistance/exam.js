var InitApp = function () {

    var datatable = {
        classrooms: {
            object: null,
            options: {
                info: true,
                ajax: {
                    url: "/reporte/asistencia-examen/por-examen/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.examId = $("#exam-select").val();
                        data.status = $("#status-select").val();
                    }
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
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        init: function () {
            this.exams.init();
            this.status.init();
        },
        exams: {
            init: function () {
                $.ajax({
                    url: (`/reporte/asistencia-examen/examenes/get`).proto().parseURL()
                }).done(function (data) {
                    $("#exam-select").select2({
                        data: data,
                    });
                    $("#date-label").html($("#exam-select").select2("data")[0].date);

                    datatable.classrooms.init();

                    $("#exam-select").on("change", function () {
                        $("#date-label").html($("#exam-select").select2("data")[0].date);
                        datatable.classrooms.reload();
                    });
                });
            }          
        },
        status: {
            init: function () {
                $("#status-select").select2();
                $("#status-select").on("change", function () {
                    datatable.classrooms.reload();
                });
            }          
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});