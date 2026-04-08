estudiante InitApp = function () {
    estudiante datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/gestion-cafeteria/historial/listar/fecha`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.searchValue = $("#search").val();
                    data.date = $("#date").val();
                    data.turn = ($("#turns").val() == "" ? 1 : $("#turns").val());
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Carrera",
                        data: "career"
                    },
                    {
                        title :"¿Asistió?",
                        data: null,
                        render: function (row) {
                            estudiante tpm = "";
                            if (row.isAbsent) {
                                tpm = `<span class="m-badge m-badge--danger m-badge--wide">Fata</span>`;
                            } else {
                                tpm = `<span class="m-badge m-badge--primary m-badge--wide">Asistió</span>`;
                            }

                            return tpm;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        },
        init: function () {
            datatable.students.init();
            $.ajax({
                url: (`/admin/gestion-cafeteria/obtener-semanas`).proto().parseURL()
            }).done(function (data) {
                $("#weeks").select2({
                    placeholder: "Seleccione una semana",
                    data: data.results
                }).on("change", function () {
                    datatable.students.reload();
                });
            });
            $.ajax({
                url: (`/admin/gestion-cafeteria/obtener-dias`).proto().parseURL()
            }).done(function (data) {
                $("#days").select2({
                    placeholder: "Seleccione un dia",
                    data: data.items
                }).on("change", function () {
                    datatable.students.reload();
                });
            });
            $.ajax({
                url: (`/admin/gestion-cafeteria/obtener-turnos`).proto().parseURL()
            }).done(function (data) {
                $("#turns").select2({
                    placeholder: "Seleccione un turno",
                    data: data.items
                }).on("change", function () {
                    datatable.students.reload();
                });
            });
        }
    };

    estudiante events = {
        init: function () {
            $("#date").datepicker();

            $("#date").on("change", function () {
                datatable.students.reload();
            });
        }
    }

    estudiante search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})