var TeacherTable = function () {
    var datatable;

    var buildPdfUrl = function () {
        var condition = $("#conditions_filter").val();
        var dedication = $("#dedications_filter").val();
        var career = $("#career_filter").val();
        var category = $("#category_filter").val();
        var url = `/admin/docentes/get/pdf?condicion=${condition}&dedicacion=${dedication}&careerId=${career}&category=${category}`;
        return url;
    }
    var buildExcelUrl = function () {
        var condition = $("#conditions_filter").val();
        var dedication = $("#dedications_filter").val();
        var career = $("#career_filter").val();
        var category = $("#category_filter").val();
        var url = `/admin/docentes/get/excel?condicion=${condition}&dedicacion=${dedication}&careerId=${career}&category=${category}`;
        return url;
    }
    var options = {
        ajax: {
            url: `/admin/docentes/get-coordinator`.proto().parseURL(),
            type: "GET",
            data: function (data) {
                delete data.columns;

                data.condition = $("#conditions_filter").val();
                data.dedication = $("#dedications_filter").val();
                data.career = $("#career_filter").val();
                data.category = $("#category_filter").val();
                data.search = $("#search").val();
            }
        },
        columns: [
            {
                data: 'career',
                title: 'Escuela Profesional',
                width: 200
            },
            {
                data: 'fullname',
                title: 'Nombre Completo',
                width: 200
            },
            {
                data: 'userName',
                title: 'Usuario',
                width: 70
            },
            {
                data: 'email',
                title: 'Correo electrónico',
                width: 200
            },
            {
                data: 'phoneNumber',
                title: 'Teléfono',
                width: 80
            },
            {
                data: 'condition',
                title: 'Condición',
                width: 120
            },
            {
                data: 'category',
                title: 'Categoría',
                width: 70
            },
            {
                data: 'dedication',
                title: 'Dedicación',
                width: 120
            },
            {
                data: 'options',
                title: 'Opciones',
                width: 200,
                orderable: false,
                render: function (row) {
                    return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title="Detalle"><span><i class="la la-eye"></i><span>Detalle</span></span></button>';
                    //<button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>'
                }
            }
        ]
    };

    var events = {
        reloadTable: function () {
            datatable.ajax.reload();
        },
        init: function () {
            $("body").on('click', '.btn-edit', function () {
                var aux = $(this);
                var id = aux.data('id');
                location.href = '/admin/docentes/editar/' + id;
            });

            $("body").on('click', '.btn-delete', function () {
                var id = $(this).data('id');
                swal({
                    title: '¿Está seguro?',
                    text: "El docente será eliminado",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, eliminarlo',
                    confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/admin/docentes/eliminar/post",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'El docente ha sido eliminado con éxito',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: 'error',
                                        title: 'Error',
                                        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                        confirmButtonText: 'Entendido',
                                        text: 'Al parecer el docente tiene información relacionada'
                                    });
                                }
                            });
                        })
                    }
                });
            });

            $("#dedications_filter").select2();

            $("#dedications_filter").change(function () {
                events.reloadTable();
            });

            $("#conditions_filter").select2();

            $("#conditions_filter").change(function () {
                events.reloadTable();
            });

            $("#category_filter").select2();

            $("#category_filter").change(function () {
                events.reloadTable();
            });

            $.ajax({
                url: "/carreras/coordinador/get".proto().parseURL()
            }).done(function (result) {
                $("#career_filter").append(new Option("Todos", 0, false, false)).trigger("change");
                $("#career_filter").select2({
                    data: result.items,
                    //minimumResultsForSearch: -1
                }).on("change",
                    function () {
                        events.reloadTable();
                    });
            });
        }
    }

    return {
        init: function () {
            datatable = $("#tbl-data").DataTable(options);
            events.init();
            $("#exportAsPdf").on("click", function () {
                window.open(buildPdfUrl(), "_blank");
            });
            $("#exportAsExcel").on("click", function () {
                window.open(buildExcelUrl(), "_blank");
            });
            $("#search").doneTyping(function () {
                events.reloadTable();
            });
        }
    }
}();

$(function () {
    TeacherTable.init();
});