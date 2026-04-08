var InitApp = function () {
    var datatable = {
        tutoringSession: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/tutorado/tutorias-finalizadas/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.termId = $("#terms").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Periodo Académico",
                        data: "termName"
                    },
                    {
                        title: "Session",
                        data: "session"
                    },
                    {
                        title: "Sede",
                        data: "sede"
                    },
                    {
                        title: "Pabellón",
                        data: "pabellon"
                    },
                    {
                        title: "Aula",
                        data: null,
                        render: function (data, type, row) {
                            return `${row.aula} (${row.typeAula})`
                        }
                    },
                    {
                        title: "Tutor",
                        data: "tutor"
                    },
                    {
                        title: "Estado",
                        data: "status"
                    }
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
            this.tutoringSession.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.tutoringSession.reload();
            });
        }
    };
    var select2 = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/api/periodos/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#terms").on("change", function () {
                    datatable.tutoringSession.reload();
                });
            }
        },
    };

    return {
        init: function () {
            search.init();
            select2.init();
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
});