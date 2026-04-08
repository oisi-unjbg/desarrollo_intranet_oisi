var initApp = function () {

    var deleteConfirmation = function (id) {
        swal({
            title: "¿Está seguro?",
            text: "El periodo académico será eliminado permanentemente",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Si, eliminarlo",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    url: "/admin/periodos/eliminar",
                    type: "POST",
                    data: {
                        id: id
                    },
                    success: function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                    },
                    error: function () {
                        toastr.error("El periodo tiene información relacionada", _app.constants.toastr.title.error);
                    }
                });
            }
        });
    };

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admin/periodos/get".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.search = $("#search").val();
                }
            },
            order: [["2", "desc"]],
            columns: [
                {
                    data: "name",
                    title: "Periodo Académico"
                },
                {
                    data: "state",
                    title: "Estado",
                    width: "150px",
                    className: "text-center",
                    render: function (data) {
                        var status = {
                            "Activo": { "title": "Activo", "class": " m-badge--success" },
                            "Finalizado": { "title": "Finalizado", "class": " m-badge--danger" },
                            "Inactivo": { "title": "Inactivo", "class": " m-badge--metal" }
                        };
                        return '<span class="m-badge ' + status[data].class + ' m-badge--wide">' + status[data].title + "</span>";
                    }
                },
                {
                    data: "startDate",
                    title: "Inicio Periodo"
                },
                {
                    data: "endDate",
                    title: "Fin Periodo"
                },
                {
                    data: "classStartDate",
                    title: "Inicio Clases"
                },
                {
                    data: "classEndDate",
                    title: "Fin Clases"
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    width: "120px",
                    render: function (data) {
                        var editUrl = `/admin/periodos/editar/${data.id}`.proto().parseURL();
                        var detailUrl = `/admin/periodos/detalle/${data.id}`.proto().parseURL();

                        if (data.state === "Inactivo") {
                            return `<a href="${editUrl}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>` +
                                ' <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="' + data.id + '"><i class="la la-trash"></i></button>';

                        }

                        if (data.state === "Activo") {
                            return `<a href="${editUrl}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>`;
                        }

                        return `<a href="${detailUrl}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-calendar"></i><span> Detalle </span></span></a>`;
                    }
                }
            ]
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);

            $('#data-table').on('click', '.btn-delete', function (e) {
                var id = $(this).data("id");
                deleteConfirmation(id);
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

