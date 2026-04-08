var PreuniversitaryTeacher = function () {

    var teachersDatatable = null;
    var createForm = null;
    var editForm = null;

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                teachersDatatable.ajax.reload();
            });
        }
    };
    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/docentes/obtener-docentes".proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { title: "Apellido Paterno", data: "paternalSurname" },
            { title: "Apellido Materno", data: "maternalSurname" },
            { title: "Nombres", data: "name" },
            { title: "Usuario", data: "userName" },
            { title: "Correo electrónico", data: "email" },
            { title: "Teléfono", data: "phoneNumber" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (teachersDatatable === null) {
                teachersDatatable = $(".teachers-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                teachersDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            teachersDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });

            teachersDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El docente será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/docentes/delete`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    teachersDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El docente ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar al docente"
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };

    var form = {        
        edit: {
            load: function (id) {
                window.location.href = `/admin/docentes/editar/${id}`.proto().parseURL();
            }            
        }
    };   

    return {
        init: function () {
            inputs.init();            
            datatable.init();
        }
    };
}();

$(function () {
    PreuniversitaryTeacher.init();
});