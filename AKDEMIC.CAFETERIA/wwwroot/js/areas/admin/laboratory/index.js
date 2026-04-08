var RequestsTable = function () {
    var datatable;

    var formRequestValidation = $("#request-form").validate();

    var options = {
        search: {
            input: $('#search')
        },
        data: {
            type: 'remote',
            source: {
                read: {
                    method: 'GET',
                    url: (('/admin/laboratory/get/')).proto().parseURL(),
                },
            },
            pageSize: 10,
            saveState: {
                cookie: true,
                webstorage: true
            }
        },
        columns: [
            {
                field: 'teacher',
                title: 'Docente',
                width: 200
            },
            {
                field: 'section',
                title: 'Sección',
                width: 190
            },
            {
                field: 'date',
                title: 'Fecha',
                width: 120
            },
            {
                field: 'dateRequest',
                title: 'Fecha a reservar',
                width: 120
            },
            {
                field: 'string_state',
                title: 'Estado',
                width: 120,
                template: function (row) {
                    if (row.state === 0) {
                        return '<span style="width: 100px;"><span class="m-badge m-badge--brand m-badge--wide">' + row.string_state + '</span></span>'
                    }
                    else if (row.state === 1) {
                        return '<span style="width: 100px;"><span class="m-badge  m-badge--success m-badge--wide">' + row.string_state + '</span></span>'
                    }
                    else if (row.state === 2) {
                        return '<span style="width: 100px;"><span class="m-badge  m-badge--danger m-badge--wide">' + row.string_state + '</span></span>'
                    }
                }
            },
            {
                field: 'options',
                title: 'Opciones',
                width: 350,
                sortable: false,
                filterable: false,
                template: function (row) {
                    if (row.answered) {
                        return '<button data-id="' + row.id + '" class="btn btn-success btn-sm m-btn m-btn--icon btn-accept" title="Aceptar"><span><i class="la la-check"></i><span>Aceptar</span></span></button> <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-denied" title="Denegar"><span><i class="la la-remove"></i><span>Denegar</span></span></button> <button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><span><i class="la la-eye"></i><span>Detalle</span></span></button>'
                    }
                    else if (row.denied) {
                        return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detail"><span><i class="la la-eye"></i><span>Detalle</span></span></button>'
                    }
                    else {
                        return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-assistance" title="Asistencia"><span><i class="la la-list-alt"></i><span>Asistencia</span></span></button> <button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detail"><span><i class="la la-eye"></i><span>Detalle</span></span></button> <button data-id="' + row.id + '" class="btn btn-success btn-sm m-btn m-btn--icon btn-format" title="Formato"><span><i class="la la-check"></i><span>Formato ATS</span></span></button>'
                    }
                }
            }
        ]
    };

    var events = {
        init: function () {

            datatable.on('click', '.btn-format', function () {
                var aux = $(this);
                var id = aux.data('id');
                window.open(`/admin/format/ats/${id}`.proto().parseURL(), "_blank");
            });

            datatable.on("click",
                ".btn-accept",
                function () {
                    var id = $(this).data("id");
                    modal.accept(id);
                });

            datatable.on("click",
                ".btn-denied",
                function () {
                    var id = $(this).data("id");
                    modal.denied(id);
                });

            datatable.on("click",
                ".btn-detail",
                function () {
                    var id = $(this).data("id");
                    modal.show(id);
                });
            datatable.on("click",
               ".btn-assistance",
               function () {
                   var id = $(this).data("id");
                   window.location.href = `${location.href}/${id}/assistance`
               });
        }
    };

    var modal = {
        show: function (id) {
            $("#request_modal").modal("toggle");

            $("#request_modal").one("shown.bs.modal",
                function (e) {

                    mApp.block("#request_modal .modal-content", { type: "loader", message: "Cargando..." });
                    $.ajax({
                        url: (`/admin/laboratory/get/${id}`).proto().parseURL()
                    }).done(function (result) {

                        var formElements = $("#request-form").get(0).elements;
                        formElements["RequestId"].value = id;

                        if (result.answered != null) {
                            console.log(result)
                            formElements["Teacher"].value = result.teacher;
                            formElements["Section"].value = result.section;
                            formElements["Date"].value = result.dateRequest;
                        }

                        mApp.unblock("#request_modal .modal-content");
                    });
                });
            $("#request_modal").one("hidden.bs.modal",
                function (e) {
                    modal.reset();
                });
        },
        accept: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La solicitud será aprobada, puede agregar un comentario",
                input: 'text',
                type: 'success',
                showCancelButton: true,
                confirmButtonText: "Si, aceptar",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: (text) => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: `${location.pathname}/request/${id}/accept`
                                .proto().parseURL(),
                            type: "POST",
                            data: {
                                text: text
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La solicitud ha sido aceptada correctamente.",
                                    confirmButtonText: "Excelente"
                                });
                                datatable.reload();
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: errormessage.responseText
                                });
                            }
                        });
                    });
                }
            });
        },
        denied: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La solicitud será rechazada, puede agregar un comentario.",
                input: 'text',
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Si, rechazar",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: (text) => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: `${location.pathname}/request/${id}/denied`
                                .proto().parseURL(),
                            type: "POST",
                            data: {
                                text: text
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La evaluación ha sido rechazada.",
                                    confirmButtonText: "Excelente"
                                });
                                datatable.reload();
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: errormessage.responseText
                                });
                            }
                        });
                    });
                }
            });
        },
        reset: function () {
            $("#request_form_msg").addClass("m--hide").hide();
            formRequestValidation.resetForm();
        },
        begin: function () {
            $("#request_modal input").attr("disabled", true);
            $("#request_modal select").attr("disabled", true);
            $("#btnSave").addLoader();
        },
        complete: function () {
            //$("#request_modal input").attr("disabled", false);
            //$("#request_modal select").attr("disabled", false);
            $("#btnSave").removeLoader();
        },
        success: function (e) {
            $('#request_modal').modal("toggle");
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            datatable.reload();
        },
        failure: function (e) {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            if (e.responseText != null) $("#request_form_msg_txt").html(e.responseText);
            else $("#request_form_msg_txt").html(_app.constants.ajax.message.error);
            $("#request_form_msg").removeClass("m--hide").show();
        }
    };

    return {
        init: function () {
            datatable = $(".m-datatable").mDatatable(options);
            events.init();
        },
        Request: {
            begin: function () {
                modal.begin();
            },
            complete: function () {
                modal.complete();
            },
            success: function (e) {
                modal.success(e);
            },
            failure: function (e) {
                modal.failure(e);
            }
        }
    };
}();

$(function () {
    RequestsTable.init();
});