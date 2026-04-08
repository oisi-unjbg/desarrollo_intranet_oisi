var index = function () {


    var report = {
        init: function () {
            this.excel.init();
        },
        excel: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#btnExcel").on("click", function () {
                    report.excel.download();
                })
            },
            download: function () {
                $("#btnExcel").addLoader();
                $.fileDownload(`/doctor/inasistencias-citas/reporte-excel`.proto().parseURL(), {
                    httpMethod: "GET",
                })
                    .done(function () {
                        $("#btnExcel").removeLoader();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    })
                    .fail(function (e) {
                        $("#btnExcel").removeLoader();
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            },
        },
    };

    var datatable = {
        absences: {
            object: null,
            options: {
                ajax: {
                    url: `/doctor/inasistencias-citas/get`,
                    type : "GET"
                },
                columns: [
                    {
                        data: 'startTime',
                        title : "Inicio"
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
    }

    var select = {
        medical_appointments: {
            load: function () {
                $.ajax({
                    url: "/get-citas-medicas?attended=false",
                    type : "GET"
                })
                    .done(function (e) {
                        $("[name='Id']").select2({
                            data: e,
                            placeholder: 'Seleccionar cita médica',
                            dropdownParent: modal.send.object
                        })

                        $("[name='Id']").val(null).trigger("change");
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.medical_appointments.init();
        }
    }

    var modal = {
        send: {
            object: $("#modal_justification"),
            form: {
                object: $("#form_justification").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.send.object.find(":input").attr("disabled", true);
                        $.ajax({
                            url: "/doctor/inasistencias-citas/enviar-justificacion",
                            type: "post",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                datatable.absences.reload();
                                modal.send.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Solicitud creada satisfactoriamente.",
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
                            .always(function () {
                                modal.send.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            events: {
                onModalHidden: function () {
                    modal.send.object.on('hidden.bs.modal', function (e) {
                        modal.send.form.object.resetForm();
                        modal.send.object.find("[name='Id']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onModalHidden();
                }
            },
            init: function () {
                modal.send.events.init();
            }
        },
        init: function () {
            modal.send.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            modal.init();
            report.init();
        }
    }
}();

$(() => {
    index.init();
});