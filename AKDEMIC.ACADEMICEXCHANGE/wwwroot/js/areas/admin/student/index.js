var StudentTable = function () {


    var datatable = {
        object: null,
        options: {
            responsive: true,
            processing: true,
            serverSide: true,
            ajax: {
                url: `/admin/alumnos/get`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = $("#search").val();
                    data.facultyId = $(".select2-faculties").val();
                    data.careerId = $(".select2-careers").val();
                    data.programId = $(".select2-programs").val();
                }
            },
            columns: [
                {
                    title: "Foto",
                    data: null,
                    orderable: false,
                    render: function (data, type, row) {
                        var tmp = "";
                        tmp += `<img src="${row.picture || "/images/demo/user.png"}" width="50px" />`;
                        return tmp;
                    }
                },
                { title: "Nombre y Apellidos", data: "user.fullName" },
                { title: "DNI", data: "user.dni" },
                { title: "Carrera", data: "career.name" },
                { title: "Usuario", data: "user.userName" },
                { title: "Teléfono", data: "user.phoneNumber" },
                {
                    title: "Opciones",
                    data: null,
                    orderable: false,
                    render: function (data) {
                        var url = `/admin/alumnos/editar/${data.id}`;
                        return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></a> `;
                        //+ `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>`;
                    }
                }
            ]
        },
        init: function () {
            this.object = $(".students-datatable").DataTable(this.options);

            //$(".students-datatable").on("click", ".btn-delete", function () {
            //    var id = $(this).data("id");
            //    location.href = `/admin/alumnos/editar/${id}`;
            //});

        },
        reload: function () {
            this.object.ajax.reload();
        }
    };

    var select2 = {
        init: function () {
            this.faculties.init();
            this.careers.init();
            this.programs.init();
        },
        faculties: {
            init: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-faculties").select2({
                        data: result.items
                    });

                    $(".select2-faculties").on("change", function () {
                        select2.careers.reload($(this).val());
                        datatable.reload();
                    });
                });
            }
        },
        careers: {
            init: function () {
                $(".select2-careers").select2({
                    placeholder: "Seleccione una carrera"
                });

                $(".select2-careers").on("change", function () {
                    select2.programs.reload($(this).val());
                    datatable.reload();
                });
            },
            reload: function (facultyId) {
                $(".select2-careers").prop("disabled", true);
                $(".select2-careers").empty();

                $.ajax({
                    url: `/carreras/get?fid=${facultyId}`.proto().parseURL()
                }).done(function (result) {

                    result.items.unshift({ id: "Todas", text: "Todas" });

                    $(".select2-careers").select2({
                        data: result.items,
                        placeholder: "Seleccione una carrera"
                    });

                    if (result.items.length > 1) {
                        $(".select2-careers").prop("disabled", false);
                    }

                    //$(".select2-careers").trigger("change");
                });
            }
        },
        programs: {
            init: function () {
                $(".select2-programs").select2();

                $(".select2-programs").on("change", function () {
                    datatable.reload();
                });
            },
            reload: function (careerId) {
                $(".select2-programs").prop("disabled", true);
                $(".select2-programs").empty();

                $.ajax({
                    url: `/carreras/${careerId}/programas/get`.proto().parseURL()
                }).done(function (result) {


                    result.items.unshift({ id: "Todos", text: "Todos" });

                    $(".select2-programs").select2({
                        data: result.items,
                        placeholder: "Programas"
                    });

                    if (result.items.length > 1) {
                        $(".select2-programs").prop("disabled", false);
                    }
                    //$(".select2-programs").trigger("change");
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        }
    }

    return {
        init: function () {
            select2.init();
            search.init();
            datatable.init();
        }
    };
}();

$(function () {
    StudentTable.init();
});