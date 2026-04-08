var dependency = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search").doneTyping(function () {
                        private.datatable.objects["dependency-datatable-get"].draw();
                    });

                    private.datatable.objects["dependency-datatable-get"] = $("#dependency-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search").val();
                                data["userId"] = $("#dependency-header-form .user-select2").val();
                            },
                            url: "/admin/dependencias/datatable/get".proto().parseURL(),
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre de la Dependencia"
                            },
                            {
                                data: "acronym",
                                name: "acronym",
                                title: "Acrónimo"
                            },
                            {
                                orderable: false,
                                render: function (data, type, row, meta) {
                                    var render = `
                                        <button class ="btn btn-primary btn-sm m-btn m-btn--icon btn-users" data-id="${row.id}"><span><i class ="la la-user"></i><span> Usuarios </span></span></button>
                                    `;

                                    return render;
                                },
                                title: "Opciones"
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        swal: {
            objects: {}
        },
        
    };

    var events = {
        init: function () {
            private.datatable.objects["dependency-datatable-get"].on("click",
                ".btn-users",
                function () {
                    var id = $(this).data("id");
                    window.location.href = `${location.pathname}/users/${id}`;
                });
        }
    };

    return {
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            events.init();
        },

    };
}());

$(function () {
    dependency.init();
});
