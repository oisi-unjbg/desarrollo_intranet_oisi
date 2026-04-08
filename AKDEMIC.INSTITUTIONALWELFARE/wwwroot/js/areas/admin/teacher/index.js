var TeachersTable = function () {
    var datatable;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/docentes/get".proto().parseURL(),
            data: function (d) {
                d.search = $("#search").val();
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
            { title: "Nombre y Apellidos", data: "fullName" },
            { title: "DNI", data: "dni" },
            { title: "Usuario", data: "userName" },
            { title: "Teléfono", data: "phoneNumber" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    return `<button data-id="${
                        row.id
                    }" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></button> <button data-id="${
                        row.id
                    }" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>`;
                }
            }
        ]
    };

    var events = {
        init: function () {

            datatable.on('click', '.btn-edit', function () {
                var aux = $(this);
                var id = aux.data('id');
                location.href = '/admin/docentes/editar/' + id;
            });

            datatable.on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El usuario será eliminado",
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
                                url: "/admin/docentes/eliminar/post".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El usuario ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Al parecer el usuario tiene información relacionada"
                                    });
                                }
                            });
                        })
                    }
                });
            });
        }
    }

    return {
        init: function () {
            datatable = $(".teachers-datatable").DataTable(options);
            events.init();
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
        }
    }
}();

$(function () {
    TeachersTable.init();
});