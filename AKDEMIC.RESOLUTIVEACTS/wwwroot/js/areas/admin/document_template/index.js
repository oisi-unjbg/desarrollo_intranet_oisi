var initApp = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admin/plantillas-documentos/get".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.search = $("#search").val();
                }
            },
            pageLength: 50,
            columns: [
                {
                    data: "name",
                    title: "Plantilla"
                },
                {
                    data: "date",
                    title: "F. Creación"
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    width: "120px",
                    render: function (data) {
                        var editUrl = `/admin/plantillas-documentos/editar/${data.id}`.proto().parseURL();
                        return `<a href="${editUrl}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>`
                            + ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                    }
                }
            ]
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);

            $('#data-table').on('click', '.btn-delete', function (e) {
                var id = $(this).data("id");

                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará permanentemente la plantilla",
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
                                url: "/admin/plantillas-documentos/eliminar",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    datatable.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Plantilla eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Error al eliminar la plantilla."
                                    });
                                }
                            });
                        });
                    }
                });
            });
        },
        reload: function () {
            this.object.ajax.reload();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        }

    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    };
}();

$(function () {
    initApp.init();
});

