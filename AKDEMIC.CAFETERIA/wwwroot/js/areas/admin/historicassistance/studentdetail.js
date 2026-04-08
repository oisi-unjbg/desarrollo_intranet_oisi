var InitApp = function () {
    var studentId = $("#StudentId").val();

    var datatable = {
        students: {
            object: null,
            options: {
                bPaginate: true,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: `/admin/asistencia-historico/estudiantes/listar/detalle/datatable/${studentId}`.proto().parseURL(),
                    method: 'GET',
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.date = $("#datesearch").val();
                    },

                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "userFullName"
                    },
                    {
                        title: "Carrera",
                        data: "careerName"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "¿Asistió?",
                        data: null,
                        render: function (data) {
                            var template = "";
                            //Edit
                            if (data.assisted == true) {
                                template = `<span class="m-badge m-badge--success m-badge--wide">Si</span>`;
                            }
                            else if (data.assisted == false) {
                                template = `<span class="m-badge m-badge--danger m-badge--wide">No</span>`;
                            }

                            return template;
                        }

                    },
                ]
            },
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            },

        },
        init: function () {
            datatable.students.init();
        }
    };

    var datepicker = function () {

        $("#datesearch").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        });

        $("#datesearch")
            .on("change", function (e) {
                datatable.students.reload();
            });
    }

    var search = {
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
            datepicker();
        }
    }
}();

$(function () {
    InitApp.init();
})