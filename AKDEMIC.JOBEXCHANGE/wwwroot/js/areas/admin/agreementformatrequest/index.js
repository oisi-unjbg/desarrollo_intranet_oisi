var InitApp = function () {
    var datatable = {
        agreementFormatRequest: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/solicitudes-formato-convenio/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Título",
                        data: "title"
                    },
                    {
                        title: "Fecha de Creación",
                        data: "createdAt"
                    },
                    {
                        title: "Solicitado por",
                        data: "companyName"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            if (data.state == 0) {
                                return `<span class="text-warning">${data.stateText}</span>`
                            }
                            else if (data.state == 1) {
                                return `<span class="text-danger">${data.stateText}</span>`
                            }
                            else {
                                return `<span></span>`
                            }
                        }
                    },
                    {
                        title: "Archivo",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<a `;
                            template += `href='/documentos/${data.filePath}' `;
                            template += `class='btn btn-info btn-download `;
                            template += `m-btn btn-sm  m-btn--icon-only' download>`;
                            template += `<i class='la la-download'></i></a>`;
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
                                //Aprobar
                                template += "<button ";
                                template += "class='btn btn-info ";
                                template += "m-btn btn-sm m-btn--icon btn-approve' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-check'></i></button> ";

                                //Observar
                                template += " <button ";
                                template += "class='btn btn-warning btn-observe ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-eye'></i></button>";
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
                $("#data-table").on('click', '.btn-approve', function () {
                    var id = $(this).data("id");
                    approveFormatRequest(id);
                });

                $("#data-table").on('click', '.btn-observe', function () {
                    var id = $(this).data("id");
                    modal.observe.load(id);
                });
            }
        },
        init: function () {
            this.agreementFormatRequest.init();
        }
    };

    var approveFormatRequest = function (id) {
        swal({
            title: "¿Está seguro?",
            text: "El formato de convenio será aprobado.",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Sí, aprobarlo",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar",
            showLoaderOnConfirm: true,
            preConfirm: () => {
                return new Promise((resolve) => {
                    $.ajax({
                        url: ("/admin/solicitudes-formato-convenio/aprobar-solicitud").proto().parseURL(),
                        type: "POST",
                        data: {
                            id: id
                        },
                        success: function (result) {
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "El formato de convenio ha sido aprobado con exito",
                                confirmButtonText: "Excelente"
                            }).then(datatable.agreementFormatRequest.reload());
                        },
                        error: function (errormessage) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Entendido",
                                text: "El formato de convenio no ha sido aprobado"
                            });
                        }
                    });
                });
            },
            allowOutsideClick: () => !swal.isLoading()
        });
    };

    var modal = {
        observe: {
            object: $("#observe-form").validate({
                submitHandler: function (form, e) {
                    $("#btnObserve").addLoader();
                    e.preventDefault();
                    let formData = new FormData(form);
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: formData,
                        processData: false,
                        contentType: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.agreementFormatRequest.reload();
                        modal.observe.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnObserve").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/solicitudes-formato-convenio/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#observe-form input[name=Title]").val(result.title);
                    $("#observe-form input[name=CompanyName]").val(result.companyName);
                    $("#observe-form input[name=CreatedAt]").val(result.createdAt);
                    $("#observe-form input[name=AgreementFormatId]").val(result.id);
                    $("#observe-form textarea[name=Observation]").val(result.observations);
                    modal.observe.show();
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            clear: function () {
                modal.observe.object.resetForm();
            },
            show: function () {
                $("#observeModal").modal("toggle");
            },
            events: function () {
                $("#observeModal").on("hidden.bs.modal", function () {
                    modal.observe.clear();
                });
            },
            init: function () {
                this.events();
            }
        },
        init: function () {
            this.observe.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.agreementFormatRequest.reload();
            });
        }
    };

    return {
        init: function () {
            modal.init();
            datatable.init();
            search.init();
        }
    };
}();


$(function () {
    InitApp.init();
});