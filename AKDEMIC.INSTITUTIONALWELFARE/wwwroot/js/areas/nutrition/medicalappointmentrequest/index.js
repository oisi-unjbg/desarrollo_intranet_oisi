var InitApp = function () {
    var datatable = {
        medicalAppointmentRequest: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/nutricion/solicitud-citas-medicas/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.state = $("#state").val();
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "userUserName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "userFullName"
                    },
                    {
                        title: "Fecha Inicio",
                        data: "startTimeMedicalCare"
                    },
                    {
                        title: "Fecha Fin",
                        data: "endTimeMedicalCare"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.state == 0) {
                                template += `<span class="m-badge m-badge--info m-badge--wide">${data.stateText}</span>`
                            } else if (data.state == 1) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">${data.stateText}</span>`
                            } else if (data.state == 2) {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">${data.stateText}</span>`
                            }
                            return template;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.state == 0) {
                                //Accept
                                template += `<button type="button" `;
                                template += "class='btn btn-success btn-accept ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-check'></i></button>";

                                //Reject
                                template += `<button type="button" `;
                                template += "class='btn btn-danger btn-reject ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-close'></i></button>";
                            }

                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-accept', function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La solicitud de cita médica será aceptada.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, aceptarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: ("/nutricion/solicitud-citas-medicas/acepta-solicitud-cita").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La solicitud de cita médica ha sido aceptada con exito",
                                            confirmButtonText: "Excelente"
                                        }).then(datatable.medicalAppointmentRequest.reload());
                                    },
                                    error: function (errormessage) {
                                        var errorText = "Sucedio un error al aceptar la cita médica"
                                        if (errormessage != null && errormessage != undefined) {
                                            errorText = errormessage.responseText;
                                        }
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: errorText
                                        });
                                    }
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                });
                $("#data-table").on('click', '.btn-reject', function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La solicitud de cita médica será rechazada.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, rechazarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: ("/nutricion/solicitud-citas-medicas/rechaza-solicitud-cita").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La solicitud de cita médica ha sido rechazada con exito",
                                            confirmButtonText: "Excelente"
                                        }).then(datatable.medicalAppointmentRequest.reload());
                                    },
                                    error: function (errormessage) {
                                        var errorText = "Sucedio un error al aceptar la cita médica"
                                        if (errormessage != null && errormessage != undefined) {
                                            errorText = errormessage.responseText;
                                        }
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: errorText
                                        });
                                    }
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                });
            }
        },
        init: function () {
            this.medicalAppointmentRequest.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.medicalAppointmentRequest.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.state.init();
        },
        state: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#state").select2();
            },
            events: function () {
                $("#state").on("change", function () {
                    datatable.medicalAppointmentRequest.reload();
                });
            }
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})