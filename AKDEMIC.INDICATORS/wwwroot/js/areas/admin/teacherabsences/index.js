var InitApp = function () {
    var datatable = {
        teacherClasses: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/docentes-inasistencias/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.termId = $("#terms").val();
                        data.academicDepartmentId = $("#academicDepartments").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Departamento Académico",
                        data: "academicDepartment",
                        orderable : false
                    },
                    {
                        title: "Usuario",
                        data: "userName",
                        orderable: false
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName",
                        orderable: false
                    },
                    {
                        title: "Periodo",
                        data: "term",
                        orderable: false
                    },
                    {
                        title: "Curso",
                        data: "course",
                        orderable: false
                    },
                    {
                        title: "Sección",
                        data: "section",
                        orderable: false
                    },
                    {
                        title: "Programadas",
                        data: "scheduled",
                        orderable: false
                    },
                    {
                        title: "Dictadas",
                        data: "dictated",
                        orderable: false
                    },

                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.teacherClasses.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.teacherClasses.reload();
            });
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.academicDepartments.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos-academicos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });
                });
            },
            events: function(){
                $("#terms").on("change", function () {
                    datatable.teacherClasses.reload();
                });
            },
        },
        academicDepartments: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/departamentos-academicos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#academicDepartments").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#academicDepartments").on('change', function () {
                    datatable.teacherClasses.reload();
                })
            }
        },
    };

    return {
        init: function () {
            datatable.init();
            select2.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})