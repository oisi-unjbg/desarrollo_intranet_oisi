var StudentTable = function () {
    var datatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: "/admision/traslado/estudiantes/get".proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "dni",
                title: "DNI"
            },
            {
                field: "name",
                title: "Nombre"
            },
            {
                field: "career",
                title: "Escuela Profesional"
            }, 
            {
                field: "options",
                title: "Opciones",
                template: function (row) {
                    var url = `/admin/convalidaciones/convalidar/${row.id}`.proto().parseURL();
                    return `<a href="${url}" class="btn btn-secondary btn-sm m-btn m-btn--icon">Convalidación</a> <button data-id="${row.id}" class="btn btn-sm btn-success finalize">Finalizar</button>`;
                }
            }
        ]
    }

    var events = {
        init: function () {
            $(".m-datatable").on('click', '.finalize', function () {
                var data = $(this).data('id');
             
                swal({
                    title: "¿Está seguro?",
                    text: "El estudiante pasará a ser un estudiante regular",
                    type: "success",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: ("/admision/traslado/finalizar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: data
                            },
                            success: function (result) { 
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.reload();
                            },
                            error: function (errormessage) {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            });
        }
    }

    return {
        init: function () {
            datatable = $(".m-datatable").mDatatable(options);
            events.init();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

jQuery(document).ready(function () {
    StudentTable.init(); 
});
