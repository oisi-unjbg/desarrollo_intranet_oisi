var workercertificate = function () {

    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/certificado-trabajo/users/datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var tpm = `<div class="table-options-section">`;
                            tpm += `<button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-records" title="Reportes Generados"><i class="la la-eye"></i></button>`;
                            tpm += `</div>`;
                            return tpm;
                        }
                    }
                ]
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on("click", ".btn-records", function () {
                    var id = $(this).data("id");
                    modal.userRecordsModal.show(id);
                });
            }
        },
        init: function () {
            this.users.init();
        }
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.load();
            });
        }
    };

    var modal = {
        downloadModal: {
            download: function (id) {
                $("#btnDownloadReport").addLoader();
                $.fileDownload(`/reportes/certificado-trabajo/${id}/pdf`.proto().parseURL(), {
                    httpMethod: "GET",
                })
                    .done(function () {
                        $("#btnDownloadReport").removeLoader();
                        $("#downloadModal").modal("hide");
                        datatable.users.load();
                        showToastrSuccess();
                    })
                    .fail(function (e) {
                        $("#btnDownloadReport").removeLoader();
                        showToastrFail(e.responseText);
                    });
            },
            show: function (id) {
                this.clear();
                $("#userId").val(id);
                $("#downloadModal").modal("show");
            },
            clear: function () {
                $("#userId").val("");
                $("#charge").val("");
                $("#are").val("");
            }
        },
        userRecordsModal: {
            object: $("#user_records"),
            datatable: {
                object: null,
                options: {
                    ajax: {
                        url: "/reportes/certificado-trabajo/registros/datatable".proto().parseURL(),
                        type: "GET",
                        dataType: "JSON",
                        data: function (data) {
                            delete data.columns;
                            data.userId = $("#current_userId_selected").val();
                        }
                    },
                    columns: [
                        {
                            title: "Cargo",
                            data: "laborPosition"
                        },
                        {
                            title: "Área",
                            data: "dependency"
                        },
                        {
                            title: "Fecha Inicio",
                            data: "startDate"
                        },
                        {
                            title: "Fecha Fin",
                            data: "endDate"
                        },
                        {
                            data: null,
                            title: "Opciones",
                            orderable: false,
                            render: function (data) {
                                var tpm = `<div class="table-options-section">`;
                                tpm += `<a data-id="${data.id}" class="btn btn-sm m-btn m-btn--icon btn-download" title="${_app.sharedLocalizer.general.download}"><img src="${_app.constants.imagesPath.pdf}" class="custom--document-image" /></a>`;
                                tpm += `</div>`;
                                return tpm;
                            }
                        }
                    ]
                },
                reload: function () {
                    if (modal.userRecordsModal.datatable.object == null) {
                        modal.userRecordsModal.datatable.object = $("#report_records_datatble").DataTable(modal.userRecordsModal.datatable.options);
                        modal.userRecordsModal.datatable.events();
                    } else {
                        modal.userRecordsModal.datatable.object.ajax.reload();
                    }
                },
                events: function () {
                    $("#report_records_datatble").on("click", ".btn-download", function () {
                        var id = $(this).data("id");
                        modal.downloadModal.download(id);
                    });
                }
            },
            show: function (userId) {
                $("#current_userId_selected").val(userId);
                modal.userRecordsModal.datatable.reload();
                modal.userRecordsModal.object.modal("show");
            }
        }
    }


    return {
        init: function () {
            inputs.init();
            datatable.init();
        }
    }
}();

$(() => {
    workercertificate.init();
})