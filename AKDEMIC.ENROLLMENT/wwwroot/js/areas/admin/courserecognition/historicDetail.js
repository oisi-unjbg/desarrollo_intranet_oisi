var InitApp = function () {
    var datatable = {
        courses: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                //pageLength: 50,
                paging: false,
                ajax: {
                    url: `/admin/convalidaciones/detalle/${$("#Id").val()}/get`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    //{
                    //    title: "Ciclo",
                    //    data: "year"
                    //},
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    //{
                    //    title: "Tipo",
                    //    data: null,
                    //    render: function (data) {
                    //        if (data.isElective === true) {
                    //            return '<label>Elec.</label>';
                    //        }
                    //        return '<label>Oblig.</label>';
                    //    }
                    //},
                    {
                        title: "Cred.",
                        data: "credits"
                    },
                    {
                        title: "Nota",
                        data: "grade"
                    }
                ]
            },
            init: function () {
                datatable.courses.object = $("#course_table").DataTable(datatable.courses.options);
            }
        }
    };

    return {
        init: function () {
            datatable.courses.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
