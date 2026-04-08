var InitApp = function () {

    var datatable = {
        formats: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/formatos-batch/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Formato batch",
                        data: "description"
                    },
                    {
                        title: "Estado",
                        data: "isActive",
                        //width: "100px",
                        render: function (data) {
                            if (data) return `<span class="m-badge m-badge--success m-badge--wide"> Activo </span>`;
                            else return `<span class="m-badge m-badge--danger m-badge--wide"> Inactivo </span>`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "200px",
                        orderable: false,
                        render: function (data) {
                            var editUrl = `/admin/formatos-batch/editar/${data.id}`;
                            var html = `<a href="${editUrl}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>`;

                            if (!data.isActive) html += ` <button type="button" data-id="${data.id}" class="btn btn-success btn-sm m-btn m-btn--icon btn-activate" title="Activar formato"><i class="la la-edit"></i> Activar</button>`;

                            html += ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;

                            return html;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-activate', function (e) {
                    var id = $(this).data("id");

                    $.ajax({
                        url: "/admin/formatos-batch/activar",
                        type: "POST",
                        data: {
                            id: id
                        },
                        success: function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.formats.reload();
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.success.task, _app.constants.toastr.title.error);
                        }
                    });
                });

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");

                    swal({
                        title: "¿Está seguro?",
                        text: "El formato de carga será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/admin/formatos-batch/eliminar",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    datatable.formats.reload();
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.success.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.formats.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.formats.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});