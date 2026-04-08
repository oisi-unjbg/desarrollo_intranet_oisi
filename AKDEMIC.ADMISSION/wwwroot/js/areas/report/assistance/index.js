var InitApp = function () {

    var datatable = {
        classrooms: {
            object: null,
            options: {
                info: true,
                ajax: {
                    url: "/reporte/asistencia-examen/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.examId = $("#exam-select").val();
                    }
                },
                columns: [
                    {
                        data: "building",
                        title: "Pabellón"
                    },
                    {
                        data: "classroom",
                        title: "Aula"
                    },
                    {
                        data: "attended",
                        title: "Asistieron"
                    },
                    {
                        data: "notAttended",
                        title: "Faltas"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var url = `/reporte/asistencia-examen/por-aula/${data.id}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon" ><span><i class="fa fa-list" title="Detalle"></i><span>Detalle</span></span></a> `;
                        }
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
        }
    };

    return {
        init: function () {
            select.init();
            //datatable.classrooms.init();
        }
    };
}();

$(function () {
    InitApp.init();
});