var InitApp = function () {
    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/capacitaciones/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.userType = $("#userType").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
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
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Institución",
                        data: "institution"
                    },
                    {
                        title: "Fec. Inicio",
                        data: "startDate"
                    },
                    {
                        title: "Fec. Fin",
                        data: "endDate"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Total Horas",
                        data: "totalHours"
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
            this.users.init();
        }
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.reload();
            });
        }
    };


    var select2 = {
        init: function () {
            this.user_type.init();
        },
        user_type: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/tipos-de-usuario/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#userType").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#userType").on("change", function () {
                    datatable.users.reload();
                });
            }
        }
    };
    return {
        init: function () {
            inputs.init();
            select2.init();
            datatable.init();
        }
    };
}();


$(function () {
    InitApp.init();
});
