var InitApp = function () {
    var datatable = {
        classroom: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/profesor/asistencia-examen/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                    data.admissionTermId = $("#select_term").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Examen",
                        data: "exam"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Aula",
                        data: "classroom"
                    },
                    {
                        title: "Sede",
                        data: "campus"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var url = `/profesor/asistencia-examen/detalle/${data.id}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon" title=""><i class="la la-calendar"></i> Asistencia</button>`;
                        }
                    }
                ]
            }),
            reload: function () {
                datatable.classroom.object.ajax.reload();
            },
            init: function () {
                datatable.classroom.object = $("#data-table").DataTable(datatable.classroom.options);
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: `/procesos-admision/get`,
                    type :"GET"
                })
                    .done(function (e) {

                        e.unshift({id : '0', text : 'Todos'});

                        $("#select_term").select2({
                            data: e,
                        });

                        $("#select_term").on("change", function () {
                            datatable.classroom.reload();
                        })
                    })
            }
        },
        init: function () {
            select.term.init();
        }
    }

    return {
        init: function () {
            datatable.classroom.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
