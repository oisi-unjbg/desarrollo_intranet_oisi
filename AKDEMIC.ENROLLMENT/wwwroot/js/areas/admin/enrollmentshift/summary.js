var InitApp = function () {

    var datatable = {
        init: function () {
            datatable.careers.init();
        },
        careers: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: `/admin/turno-matricula/get/${$("#EnrollmentShiftId").val()}`.proto().parseURL()
                        }
                    }
                },
                sortable: false,
                pagination: false,
                columns: [
                    {
                        field: "faculty",
                        title: "Facultad"
                    },
                    {
                        field: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        field: "students",
                        title: "Estudiantes",
                        textAlign: "center",
                        width: 100
                    },
                    {
                        field: "startDatetime",
                        title: "Inicio de matrícula",
                        template: function (row) {
                            return row.startDatetime != null ? row.startDatetime : "---";
                        }
                    },
                    {
                        field: "endDatetime",
                        title: "Fin de matrícula",
                        template: function (row) {
                            return row.endDatetime != null ? row.endDatetime : "---";
                        }
                    },
                    {
                        field: "option",
                        title: " ",
                        width: 100,
                        template: function (row) {
                            if (row.startDatetime == null) return "---";

                            return `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon detail"><span><i class="la la-plus"></i><span> Estudiante </span></span></button>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.careers.object = $(".m-datatable").mDatatable(datatable.careers.options);

                $(".m-datatable")
                    .on("click", ".detail", function () {
                        var id = $(this).data("id");
                        datatable.students.load(id);
                    });
            }
        },
        students: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: null
                        }
                    }
                },
                //sortable: false,
                //pagination: false,
                columns: [                  
                    {
                        field: "code",
                        title: "Código"
                    },
                    {
                        field: "name",
                        title: "Nombre completo"
                    },
                      {
                          field: "academicyear",
                          title: "Ciclo",
                        width: 100,
                    },
                    {
                        field: "merit",
                        title: "Orden Mérito",
                        width: 100,
                        template: function (row) {
                            return row.merit != -1 ? row.startDatetime : "---";
                        }
                    },
                    {
                        field: "turn",
                        title: "Turno",
                        //width: 100,
                        template: function (row) {
                            return row.turn != null ? row.turn : "---";
                        }
                    }
                ]
            },
            load: function (id) {

                if (datatable.students.object !== undefined && datatable.students.object != null) datatable.students.object.destroy();

                datatable.students.options.data.source.read.url =
                    `/admin/turno-matricula/estudiantes/get/${id}`.proto().parseURL();

                datatable.students.object = $("#studentsTable").mDatatable(datatable.students.options);

                $("#studentsModal").modal("show");
            }
        }

    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});
