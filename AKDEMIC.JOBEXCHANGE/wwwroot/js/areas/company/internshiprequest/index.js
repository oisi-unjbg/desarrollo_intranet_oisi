var InitApp = function () {
    var datatable = {
        internship: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/empresa/convalidaciones-practicantes/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.careerId = $("#careers").val();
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
                        title: "Carrera",
                        data: "career"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Tipo de Convalidación",
                        data: "convalidationType"
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.internship.init();
        }
    };
    var select2 = {
        init: function () {
            this.careers.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items
                    });
                })
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.internship.reload();
                });
            }
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.internship.reload();
            });
        }
    };   
    return {
        init: function () {
            select2.init();
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})