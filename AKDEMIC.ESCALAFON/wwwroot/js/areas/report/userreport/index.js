var InitApp = function () {
    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/usuarios/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.userId = $("#users").val();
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
                        title: "Tipo",
                        data: "scaleResolutionType"
                    },
                    {
                        title: "Fecha de Inicio",
                        data: "beginDate"
                    },
                    {
                        title: "Fecha de Fin",
                        data: "endDate"
                    },
                    {
                        title: "Cargo",
                        data: "laborPosition"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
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
            this.users.init();
        }
    };
    var select2 = {
        init: function () {
            this.users.init();
        },
        users: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/usuarios-no-estudiantes/select2/get".proto().parseURL()
                }).done(function (data) {
                    $("#users").select2({
                        data: data.results
                    });
                });
            },
            events: function () {
                $("#users").on('change', function () {
                    datatable.users.load();
                });
            }
        }
    };   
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