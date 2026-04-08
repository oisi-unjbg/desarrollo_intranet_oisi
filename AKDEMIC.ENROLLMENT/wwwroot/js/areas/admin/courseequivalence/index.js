var InitApp = function () {

    var datatable = {
        career: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/equivalencia/carreras/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "name",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "curriculum",
                        title: "Malla",
                        width: "150px"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var url = `/admin/equivalencia/cursos/${data.id}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon edit"><span><i class="la la-edit"></i><span> Cursos </span></span></a>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.career.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.career.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});