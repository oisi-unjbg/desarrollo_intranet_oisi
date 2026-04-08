var InitApp = function () {
    var datatable = {
        teachers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/docentes/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.academicDepartmentId = $("#academicDepartments").val();
                        data.conditionId = $("#conditions").val();
                        data.dedicationId = $("#dedication").val();
                        data.categoryId = $("#categories").val();
                        data.capPositionId = $("#capPositions").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Fecha de Nacimiento",
                        data: "birthDateString"
                    },
                    {
                        title: "Departamento Académico",
                        data: "academicDepartment"
                    },
                    {
                        title: "Cargo CAP",
                        data: "capPosition"
                    },
                    {
                        title: "Condición Laboral",
                        data: "condition"
                    },
                    {
                        title: "Dedicación",
                        data: "dedication"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        exportOptions: {
                            columns: ':visible'
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5]
                        }
                    },
                ]
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.teachers.init();
        }
    };
    var select2 = {
        init: function () {
            this.conditions.init();
            this.academicDepartments.init();
            this.dedication.init();
            this.categories.init();
            this.capPositions.init();
        },
        capPositions: {
            init: function () {
                $("#capPositions").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/cargos-cap/get`.proto().parseURL()
                }).then(function (data) {
                    $("#capPositions").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#capPositions").on("change", function () {
                    datatable.teachers.load();
                });
            }
        },
        categories: {
            init: function () {
                $("#categories").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/categorias-laborales/get`.proto().parseURL()
                }).then(function (data) {
                    $("#categories").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#categories").on("change", function () {
                    datatable.teachers.load();
                });
            }
        },
        dedication: {
            init: function () {
                $("#dedication").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/dedicacion/get`.proto().parseURL()
                }).then(function (data) {
                    $("#dedication").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#dedication").on("change", function () {
                    datatable.teachers.load();
                });
            }
        },
        conditions: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/condicion-laboral/get".proto().parseURL()
                }).done(function (result) {
                    $("#conditions").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#conditions").on('change', function () {
                    datatable.teachers.load();
                });
            }
        },
        academicDepartments: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/departamento-academico/get".proto().parseURL()
                }).done(function (result) {
                    $("#academicDepartments").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#academicDepartments").on('change', function () {
                    datatable.teachers.load();
                });
            }
        }
    }

    return {
        init: function () {
            datatable.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
})