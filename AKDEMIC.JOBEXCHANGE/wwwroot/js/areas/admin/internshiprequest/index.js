var InitApp = function () {
    var private = {
        objects: {}
    };

    var excelReport = {
        init: function () {
            this.events();
        },
        events: function () {
            $("#download-template").on("click", function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/admin/solicitudes-de-convalidacion/reporte-excel`.proto().parseURL(), {
                    httpMethod: 'GET',
                    successCallback: function (url) {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        $btn.removeLoader();
                    },
                    failCallback: function (responseHtml, url) {
                        toastr.error("No se pudo descargar el archivo", "Error");
                        $btn.removeLoader();
                    }
                });
            });
        }
    };

    var select = function () {
        $("#convalidationType").select2();
        $("#convalidationType").on('change', function () {
            private.objects["tbl-data"].draw();
        });
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/solicitudes-de-convalidacion/obtener-informe-de-practicas`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.convalidationType = $("#convalidationType").val();
            }
        },
        columns: [
            { data: "student", title: "Solicitante" },
            { data: "convalidationType", title: "Tipo de Convalidación" },
            { data: "career", title: "Escuela Profesional" },
            { data: "companyName", title: "Empresa" },
            { data: "startDate", title: "Fecha de inicio" },
            { data: "endDate", title: "Fecha de fin" },            
            {
                data: null,
                title: "Estado",
                render: function (data, type, row, meta) {
                    if (row.status == 0) {
                        return `<span class="m-badge  m-badge--warning m-badge--wide">Pendiente</span>`;
                    } else if (row.status == 1) {
                        return `<span class="m-badge  m-badge--primary m-badge--wide">En proceso</span>`;
                    } else if (row.status == 2) {
                        return `<span class="m-badge  m-badge--success m-badge--wide">Aprobado</span>`;
                    } else if (row.status == 3) {
                        return `<span class="m-badge  m-badge--danger m-badge--wide">Rechazado</span>`;
                    }
                }
            },
            {
                data: null,
                title: "Opciones",
                render: function (data, type, row, meta) {
                    var temp = `<button type="button" data-id="${data.id}" class="btn m-btn btn-sm btn-success m-btn--icon-only download"> <i class='la la-download'></i> </button> `;

                    if (row.status == 0) {
                        temp += `<button type="button" data-id="${data.id}" class="btn btn-sm btn-primary process"> Procesar </button> `;
                    } else if (row.status == 1) {
                        temp += `<button type="button" data-id="${data.id}" class="btn m-btn btn-sm btn-success m-btn--icon-only approve"> <i class='la la-check'></i> </button> `;
                        temp += `<button type="button" data-id="${data.id}" class="btn m-btn btn-sm btn-danger m-btn--icon-only reject"> <i class='la la-close'></i>  </button> `;
                    }

                    return temp;
                    
                }
            }
        ]
    };

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".download",
                function () {
                    var btn = $(this);
                    btn.addLoader();
                    var internshiprequestId = $(this).data("id");          
                    window.open(`/admin/solicitudes-de-convalidacion/descargar-documento/${internshiprequestId}`.proto().parseURL(), '_blank');
                    btn.removeLoader();
                });
            private.objects["tbl-data"].on("click", ".approve",
                function (e) {           
                    e.preventDefault();
                    var btn = $(this);                          
                    swal({
                        title: "¿Está seguro?",
                        text: "El informe pasará a estado de Aprobado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            btn.addLoader();
                            var studentExperienceId = btn.data("id");            
                            $.ajax({
                                url: `/admin/solicitudes-de-convalidacion/aprobar`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: studentExperienceId
                                },
                                success: function () {
                                    private.objects["tbl-data"].draw();                                    
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    btn.removeLoader();
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });

            private.objects["tbl-data"].on("click", ".reject",
                function (e) {
                    e.preventDefault();
                    var btn = $(this);
                    swal({
                        title: "¿Está seguro?",
                        text: "El informe pasará a estado de Rechazado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            btn.addLoader();
                            var studentExperienceId = btn.data("id");
                            $.ajax({
                                url: `/admin/solicitudes-de-convalidacion/rechazar`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: studentExperienceId
                                },
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    btn.removeLoader();
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });


            private.objects["tbl-data"].on("click", ".process",
                function (e) {
                    e.preventDefault();
                    var btn = $(this);
                    swal({
                        title: "¿Está seguro?",
                        text: "El informe pasará a estado de En proceso",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            btn.addLoader();
                            var studentExperienceId = btn.data("id");
                            $.ajax({
                                url: `/admin/solicitudes-de-convalidacion/procesar`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: studentExperienceId
                                },
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    btn.removeLoader();
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };
    return {
        init: function () {
            inputs.init();
            dataTable.init();
            select();
            excelReport.init();

        }
    }
}();
$(function () {
    InitApp.init();
});