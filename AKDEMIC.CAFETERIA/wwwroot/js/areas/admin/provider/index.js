var ProvidersTable = function () {
    var datatable;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/proveedores/get".proto().parseURL(),
            data: function (d) {
                d.search = $("#search").val();
            }
        },
        columns: [
            { title: "Código del proveedor", data: "code" },
            { title: "Nombres completos", data: "fullName" },
            { title: "Correo electrónico", data: "email" },
            { title: "Tipo de documento", data: "documentType" },
            { title: "N° de documento", data: "documentNumber" },
            { title: "Escuela profesional", data: "career" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><i class="la la-edit"></i></button> 
                            <button data-id="${row.id}" class="btn btn-secondary btn-sm m-btn m-btn--icon btn-supplies" title="Insumos"><i class="la la-tasks"></i></button> 
                            <button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>`;
                }
            }
        ]
    };

    var events = {
        init: function () {

            datatable.on('click', '.btn-edit', function () {
                var aux = $(this);
                var id = aux.data('id');
                location.href = '/admin/proveedores/editar/' + id;
            });
            datatable.on('click', '.btn-supplies', function () {
                var aux = $(this);
                var id = aux.data('id');
                location.href = '/admin/proveedores/insumos/' + id;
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
                                url: "/admin/proveedores/eliminar/post".proto().parseURL(),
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
            datatable = $(".providers-datatable").DataTable(options);
            events.init();
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
        }
    }
}();

$(function () {
    ProvidersTable.init();
});