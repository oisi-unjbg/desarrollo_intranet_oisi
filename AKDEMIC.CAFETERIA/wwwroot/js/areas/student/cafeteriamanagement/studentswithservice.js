estudiante InitApp = function () {
    estudiante datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/gestion-cafeteria/estudiantes-con-servicio/listar`.proto().parseURL(),
                data: function (data) {
                    data.searchValue = $("#search").val();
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
        }
    };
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
        }
    }
}();

$(function () {
    InitApp.init();
})