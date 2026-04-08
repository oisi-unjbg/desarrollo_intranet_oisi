var index = function () {

    var Id = $("#Id").val();
    var CurrentPostulantId = null;

    var datatable = {
        postulant: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/convocatorias/${Id}/gestion-postulantes/datatable/get`,
                    type: "GET",
                    data: function (data) {
                        data.facultyId = $("#select_faculty").val();
                        data.careerId = $("#select_career").val();
                        data.postulationDate = $("#postulation_date").val();
                        data.search = $("#search").val();
                        data.status = $("#select_status").val();
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title: "Usuario"
                    },
                    {
                        data: "fullName",
                        title: "Nombre Completo"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "createdAt",
                        title: "Fec. Postulación"
                    },
                    {
                        data: null,
                        title: "Estado",
                        render: function (row) {
                            var tpm = "";
                            switch (row.status) {
                                case 1:
                                    tpm = `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                                    break;
                                case 2:
                                    tpm = `<span class="m-badge m-badge--primary m-badge--wide">Admitido</span>`;
                                    break;
                                case 3:
                                    tpm = `<span class="m-badge m-badge--danger m-badge--wide">Rechazado</span>`;
                                    break;
                                default:
                                    break;
                            }

                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-object="${row.proto().encode()}" class="btn btn-view btn-primary btn-sm m-btn m-btn--icon" title="Detalles"><span><i class="la la-eye"></i><span>Detalles</span></span></button> `;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.postulant.object.ajax.reload();
            },
            events: {
                onView: function () {
                    $("#datatable").on("click", ".btn-view", function () {
                        var data = $(this).data("object");
                        data = data.proto().decode();
                        CurrentPostulantId = data.id;
                        datatable.requirements.relaod();
                        $("#modal_postulant").modal("show");
                        $("#modal_postulant").find("[name='Id']").val(data.id);
                        $("#modal_postulant").find("[name='Convocation']").val(data.name);
                        $("#modal_postulant").find("[name='Student']").val(`${data.userName} - ${data.fullName}`);
                        $("#modal_postulant").find("[name='Faculty']").val(data.faculty);
                        $("#modal_postulant").find("[name='Career']").val(data.career);
                        $("#modal_postulant").find("[name='PostulationDate']").val(data.createdAt);
                        $("#modal_postulant").find("[name='Status']").val(data.statusStr);

                        if (data.status == 0) {
                            $("#modal_postulant").find(".modal-footer").removeClass("d-none");
                        } else {
                            $("#modal_postulant").find(".modal-footer").addClass("d-none");
                        }
                    })
                },
                init: function () {
                    this.onView();
                }
            },
            init: function () {
                datatable.postulant.object = $("#datatable").DataTable(datatable.postulant.options);
                datatable.postulant.events.init();
            }
        },
        requirements: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/convocatorias/datatable/requerimientos-postulante/get`,
                    type: "GET",
                    data: function (row) {
                        row.postulantId = CurrentPostulantId
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Cod."
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = `<a href="/archivos/${row.fileUrl}" target='_blank' class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            relaod: function () {
                datatable.requirements.object.ajax.reload();
            },
            init: function () {
                datatable.requirements.object = $("#datatable_requirement_postulants").DataTable(datatable.requirements.options);
            }
        },
        init: function () {
            datatable.postulant.init();
            datatable.requirements.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.object.ajax.reload();
            })
        },
        onAccept: function () {
            $("#modal_postulant").on("click", ".btn-accept", function () {
                var id = $("#modal_postulant").find("[name='Id']").val();

                swal({
                    title: '¿Está seguro?',
                    text: "El postulante será admitido",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí',
                    confirmButtonClass: 'btn btn-primary m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/admin/convocatorias/cambiar-estado-postulante",
                                data: {
                                    postulantId: id,
                                    accepted: true
                                },
                                type: "POST",
                                success: function (result) {
                                    datatable.postulant.reload();
                                    $("#modal_postulant").modal("hide");
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'El postulante ha sido admitido con éxito',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (errormessage) {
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
        onDeny: function () {
            $("#modal_postulant").on("click", ".btn-deny", function () {
                var id = $("#modal_postulant").find("[name='Id']").val();

                swal({
                    title: '¿Está seguro?',
                    text: "El postulante será rechazado",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí',
                    confirmButtonClass: 'btn btn-primary m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/admin/convocatorias/cambiar-estado-postulante",
                                data: {
                                    postulantId: id,
                                    accepted: false
                                },
                                type: "POST",
                                success: function (result) {
                                    datatable.postulant.reload();
                                    $("#modal_postulant").modal("hide");
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'El postulante ha sido rechazado con éxito',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (errormessage) {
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
            this.onSearch();
            this.onAccept();
            this.onDeny();
        }
    }

    var select = {
        career: {
            load: function (facultyId) {

                $("#select_career").empty();

                if (facultyId == "" || facultyId == null) {
                    $("#select_career").select2({
                        disabled: true
                    }).trigger("change");
                } else {
                    $.ajax({
                        url: `/facultades/${facultyId}/carreras/v2/get`
                    })
                        .done(function (e) {
                            $("#select_career").select2({
                                disabled: false,
                                data: e.items
                            }).trigger("change");
                        })
                }


            },
            init: function () {
                $("#select_career").select2({
                    disabled: true
                })

                $("#select_career").on("change", function () {
                    datatable.postulant.reload();
                })
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: `/facultades/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        e.items.unshift({ id: '', text: "Seleccionar facultad..." });

                        $("#select_faculty").select2({
                            data: e.items,
                            placeholder: "Seleccionar facultad",
                            allowClear: true
                        }).on("change", function () {
                            select.career.load($(this).val());
                        });
                    })
            }
        },
        status: {
            init: function () {
                $("#select_status").select2();
                $("#select_status").on("change", function () {
                    datatable.postulant.reload();
                })
            }
        },
        init: function () {
            this.faculty.init();
            this.career.init();
            this.status.init();
        }
    }

    var datepicker = {
        init: function () {
            $(".datepicker-input").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: "dd/mm/yyyy"
            });

            $("#postulation_date").on("change", function () {
                datatable.postulant.reload();
            })
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            select.init();
            datepicker.init();
        }
    }
}();

$(() => {
    index.init();
});