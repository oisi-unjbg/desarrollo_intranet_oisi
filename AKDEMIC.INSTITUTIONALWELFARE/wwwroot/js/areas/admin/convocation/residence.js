var residence = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/convocatorias/datatable/get`,
                type: "GET",
                data: function (data) {
                    data.type = 2;
                    data.search = $("#search").val();
                }
            },
            columns: [
                {
                    data: "code",
                    title: "Código"
                },
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: null,
                    title: "Fecha Postulación",
                    render: function (row) {
                        var tpm = `${row.startDate} - ${row.endDate}`;
                        return tpm;
                    }
                },
                {
                    data: null,
                    title: "Fecha Convocatoria",
                    render: function (row) {
                        var tpm = `${row.postulationStartDate} - ${row.postulationEndDate}`;
                        return tpm;
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tpm = "";
                        tpm += `<a href="/admin/convocatorias/residencia-estudiantil/editar/${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon" title="Editar"><span><i class="la la-edit"></i><span>Editar</span></span></a> `;
                        tpm += `<a href="/admin/convocatorias/residencia-estudiantil/${row.id}/gestion-postulantes" class="btn btn-primary btn-sm m-btn m-btn--icon" title="Postulantes"><span><i class="la la-eye"></i><span>Postulantes</span></span></a> `;
                        tpm += `<button data-id='${row.id}' class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                        return tpm;
                    }
                }
            ]
        },
        events: {
            onDelete: function () {
                $("#datatable").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");

                    swal({
                        title: '¿Está seguro?',
                        text: "La convocatoria será eliminada",
                        type: 'warning',
                        showCancelButton: true,
                        confirmButtonText: 'Sí',
                        confirmButtonClass: 'btn btn-primary m-btn m-btn--custom',
                        cancelButtonText: 'Cancelar',
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: "/admin/convocatorias/eliminar",
                                    data: {
                                        id: id
                                    },
                                    type: "POST",
                                    success: function (result) {
                                        datatable.object.ajax.reload();
                                        swal({
                                            type: 'success',
                                            title: 'Completado',
                                            text: 'La convocatoria ha sido eliminada con éxito',
                                            confirmButtonText: 'Excelente'
                                        });
                                    },
                                    error: function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    }
                                });
                            })
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });

                })
            },
            init: function () {
                this.onDelete();
            }
        },
        init: function () {
            datatable.object = $("#datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.object.ajax.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    residence.init();
})