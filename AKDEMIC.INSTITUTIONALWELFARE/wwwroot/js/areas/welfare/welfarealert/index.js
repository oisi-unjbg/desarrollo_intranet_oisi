var InitApp = function () {
    var datatable = {
        welfareAlert: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/welfare/alertas-institucionales/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.status = $("#status").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Fecha de Registro",
                        data: "registerDate"
                    },
                    {
                        title: "Asunto",
                        data: "subject"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.status == 0) {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">${data.statusText}</span>`
                            } else if (data.status == 1) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">${data.statusText}</span>`
                            }

                            return template;
                        }
                    },
                    {
                        title: "Comentario",
                        data: "commentary"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Resolver
                            if (data.status == 0) {
                                template += `<button type="button" `;
                                template += "class='btn btn-success btn-solve ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-check'></i></button>";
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
                $("#data-table").on('click', '.btn-solve', function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La alerta se marcará como resuelta. Escriba un comentario si desea.",
                        input: 'text',
                        inputAttributes: {
                            autocapitalize: 'off'
                        },
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, resolverla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: (comentaryData) => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: (`/welfare/alertas-institucionales/${id}/resolver-alerta`).proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        commentary: comentaryData
                                    },
                                    success: function (result) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "La alerta se ha resuelto con éxito",
                                            confirmButtonText: "Excelente"
                                        }).then(datatable.welfareAlert.reload());
                                    },
                                    error: function (errormessage) {
                                        let errorText = "Sucedio un error";
                                        if (errormessage.responseText != undefined) {
                                            errorText = errormessage.responseText
                                        }
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: errorText
                                        }).then(datatable.welfareAlert.reload());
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
            this.welfareAlert.init();
        }
    };


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.welfareAlert.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.status.init();
        },
        status: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#status").select2();
            },
            events: function () {
                $("#status").on("change", function () {
                    datatable.welfareAlert.reload();
                });
            }
        },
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