var initApp = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/dependencia/plantillas-documentos/get".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.search = $("#search").val();
                }
            },
            pageLength: 50,
            //order: [["3", "desc"]],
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
                        var editUrl = `/dependencia/plantillas-documentos/editar/${data.id}`.proto().parseURL();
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
                    confirmButtonText: "Si, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/dependencia/plantillas-documentos/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.reload();
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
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

