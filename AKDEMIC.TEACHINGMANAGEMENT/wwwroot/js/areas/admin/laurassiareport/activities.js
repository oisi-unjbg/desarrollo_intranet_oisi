var activities = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reportes/aulavirtual/get-actividades",
                    type: "GET",
                    data: function (data) {
                        data.course = $("#course").val();
                        data.teacher = $("#teacher").val();
                        data.careerId = $("#career_select").val();
                        data.activity = $("#activity_select").val();
                        data.academicDepartment = $("#academicDepartment_select").val();
                    }
                },
                ordering: false,
                columns: [
                    {
                        data: "deparment",
                        title : "Escuela"
                    },
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Grupo"
                    },
                    {
                        data: "teacher",
                        title: "Profesor"
                    },
                    {
                        data: "activity",
                        title: "Actividad"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "dateBegin",
                        title : "Fecha de inicio"
                    }

                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Descargar",
                        action: function (e, dt, node, config) {
                            var careerId = $("#career_select").val();
                            var teacher = $("#teacher").val();
                            var course = $("#course").val();
                            var activity = $("#activity_select").val();
                            var academicDepartment = $("#academicDepartment_select").val();

                            window.location = `/admin/reportes/aulavirtual/get-actividades/descarga?careerId=${careerId}&teacher=${teacher}&course=${course}&activity=${activity}&academicDepartment=${academicDepartment}`;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#activities_data").DataTable(this.options);
            }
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
        activities: {
            load: function () {
                $("#activity_select").select2();

                $("#activity_select").on("change", function () {
                    datatable.report.reload();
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
            this.activities.init();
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
    activities.init();
});