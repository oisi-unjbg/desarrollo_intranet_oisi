var activitiesconsolidated = function () {
    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reportes/aulavirtual/get-consolidado-actividades",
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.careerId = $("#career_select").val();
                        data.teacher = $("#teacher").val();
                        data.course = $("#course").val();
                        data.academicDepartment = $("#academicDepartment_select").val();

                        for (var i = 0; i < data.columns.length; i++) {
                            delete data.columns[i].search;
                            delete data.columns[i].orderable;
                            delete data.columns[i].searchable;
                        }
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "deparment",
                        title: "Escuela",
                        orderable: false
                    },
                    {
                        data: "courseCode",
                        title: "Código",
                        orderable: false
                    },
                    {
                        data: "courseName",
                        title: "Curso",
                        orderable: false
                    },
                    {
                        data: "cycle",
                        title: "Ciclo",
                        orderable: false
                    },
                    {
                        data: "section",
                        title: "Grupo",
                        orderable: false
                    },
                    {
                        data: "teacher",
                        title: "Profesor",
                        orderable: false
                    },
                    {
                        data: "forums",
                        title: "Foros",
                        orderable: false
                    },
                    {
                        data: "exams",
                        title: "Exámenes",
                        orderable: false
                    },
                    {
                        data: "units",
                        title: "Unidades",
                        orderable: false
                    },
                    {
                        data: "homeworks",
                        title: "Tareas",
                        orderable: false
                    },
                    {
                        data: "readings",
                        title: "Lecturas",
                        orderable: false
                    },
                    {
                        data: "classes",
                        title: "Conferencias",
                        orderable: false
                    },
                    {
                        data: null,
                        orderable: false,
                        title: "Detalle",
                        render: function (data) {
                            return `<a href="/admin/reportes/aulavirtual/detalle-actividades/${data.id}" target="_blank" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only"><i class="la la-bars"></i></a>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    //{
                    //    extend: 'excel',
                    //    title: 'Reporte consolidado de actividades',
                    //    messageTop: "\n"
                    //},
                    //{
                    //    extend: 'pdf',
                    //    title: 'Reporte consolidado de actividades',
                    //    messageTop: "\n",
                    //    orientation: 'landscape'
                    //},
                    {
                        text: "Descargar",
                        action: function (e, dt, node, config) {
                            var careerId = $("#career_select").val();
                            var teacher = $("#teacher").val();
                            var course = $("#course").val();
                            var academicDepartment = $("#academicDepartment_select").val();

                            window.location = `/admin/reportes/aulavirtual/get-consolidado-actividades/descarga?careerId=${careerId}&teacher=${teacher}&course=${course}&academicDepartment=${academicDepartment}`;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#activities_consolidated_data").DataTable(this.options);
            },
        },
        init: function () {
            this.report.init();
        }
    };

    var select = {
        career: {
            load: function () {
                $.ajax({
                    url: `/admin/reportes/aulavirtual/escuelas`.proto().parseURL()
                }).then(function (data) {

                    $("#career_select").select2({
                        data: data.items,
                        allowClear: true
                    });

                    $("#career_select").on("change", function (e) {
                        datatable.report.reload();
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: `/admin/reportes/aulavirtual/departamentos-academicos`.proto().parseURL()
                }).then(function (data) {

                    $("#academicDepartment_select").select2({
                        data: data.items,
                        allowClear: true
                    });

                    $("#academicDepartment_select").on("change", function (e) {
                        datatable.report.reload();
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.career.init();
            this.academicDepartment.init();
        }
    };

    var events = {
        onSearchCourse: function () {
            $("#course").doneTyping(function () {
                datatable.report.reload();
            });
        },
        onSearchteacher: function () {
            $("#teacher").doneTyping(function () {
                datatable.report.reload();
            });
        },
        init: function () {
            this.onSearchCourse();
            this.onSearchteacher();
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    };
}();

$(() => {
    activitiesconsolidated.init();
});