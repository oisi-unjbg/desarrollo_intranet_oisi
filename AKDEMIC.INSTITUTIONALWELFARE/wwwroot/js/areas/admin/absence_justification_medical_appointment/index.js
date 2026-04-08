var index = function () {

    var datatable = {
        absences: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/justificacion-inasistencia/get`,
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: null,
                        title: "Psicólogo",
                        render: function (row) {
                            var template = `${row.doctorUserName} - ${row.doctorFullName}`;
                            return template;
                        }
                    },
                    {
                        data: 'startTime',
                        title: "Inicio"
                    },
                    {
                        data: 'endTime',
                        title: "Fin"
                    },
                    {
                        data: null,
                        title: "Estudiante",
                        render: function (row) {
                            const template = `${row.studentUsername} - ${row.studentFullName}`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Estado",
                        render: function (row) {
                            var template = ``;
                            if (row.status === null) {
                                template = '<span class="m-badge m-badge--info m-badge--wide">Sin Justificar</span>';
                            }
                            else if (row.status === 1) {
                                template = '<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>';
                            }
                            else if (row.status === 2) {
                                template = '<span class="m-badge m-badge--primary  m-badge--wide">Justificado</span>';
                            }
                            else if (row.status === 3) {
                                template = '<span class="m-badge m-badge--danger m-badge--wide">Denegado</span>';
                            }

                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var template = '-';

                            if (row.status === 1) {
                                template = `<button type='button' data-id='${row.id}' class="btn btn-primary btn-sm m-btn m-btn m-btn--icon btn-accept">
															<span>
																<i class="la la-check"></i>
																<span>Aprobar</span>
															</span>
														</button> `;

                                template += `<button type='button' data-id='${row.id}' class="btn btn-danger btn-sm m-btn m-btn m-btn--icon btn-deny">
															<span>
																<i class="la la-close"></i>
																<span>Denegar</span>
															</span>
														</button> `;
                            }

                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.absences.object.ajax.reload();
            },
            init: function () {
                datatable.absences.object = $("#datatable").DataTable(datatable.absences.options);
            }
        },
        init: function () {
            datatable.absences.init();
        }
    };
    
    var events = {
        onAccept: function () {
            datatable.absences.object.on("click", ".btn-accept", function () {
                var id = $(this).data("id");

                swal({
                    title: "¿Está seguro?",
                    text: "La solicitud será aprobada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/justificacion-inasistencia/justificacion-aceptar?id=${id}`,
                                type: "POST"
                            })
                                .done(function (e) {
                                    datatable.absences.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Solicitud aceptada satisfactoriamente.",
                                        confirmButtonText: "Aceptar",
                                        allowOutsideClick: false
                                    })
                                })
                                .fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                })
                        });
                    }
                });
            })
        },
        onDeny: function () {
            datatable.absences.object.on("click", ".btn-deny", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La solicitud será denegada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/justificacion-inasistencia/justificacion-denegar?id=${id}`,
                                type: "POST"
                            })
                                .done(function (e) {
                                    datatable.absences.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Solicitud denegada satisfactoriamente.",
                                        confirmButtonText: "Aceptar",
                                        allowOutsideClick: false
                                    })
                                })
                                .fail(function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Aceptar",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                })
                        });
                    }
                });
            })
        },
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.absences.object.ajax.reload();
            })
        },
        init: function () {
            this.onSearch();
            this.onAccept();
            this.onDeny();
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
    index.init();
});