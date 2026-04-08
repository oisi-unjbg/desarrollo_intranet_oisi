
var scaleReport = function () {
    var select2 = {
        init: function () {
            this.sections.init();
        },
        sections: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/secciones-reporte/get`.proto().parseURL()
                }).done(function (result) {
                    $("#sectionId").select2({
                        minimumInputLength: 0,
                        data: result,
                        dropdownParent: $('#downloadModal')
                    });
                })
            }
        }
    };

    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/escalafonario/users/datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.userTypeId = $("#userTypeId").val();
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
                        title: "Última Descarga",
                        orderable: false,
                        data: "lastDownload"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var tpm = `<div class="table-options-section">`;
                            tpm += `<a data-id="${data.id}" class="btn btn-sm m-btn m-btn--icon btn-download" title="${_app.sharedLocalizer.general.download}"><img src="${_app.constants.imagesPath.pdf}" class="custom--document-image" /></a>`;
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
                $("#data-table").on("click", ".btn-download", function () {
                    var id = $(this).data("id");
                    modal.downloadModal.show(id);
                });

                $("#data-table").on("click", ".btn-records", function () {
                    var id = $(this).data("id");
                    modal.userRecordsModal.show(id);
                });

                $("#btnDownloadReport").on("click", function () {
                    modal.downloadModal.download();
                });
            }
        },
        init: function () {
            this.users.init();
        }
    };

    var inputs = {
        init: function() {
            $("#search").doneTyping(function() {
                datatable.users.load();
            });
        }
    };
    
    var modal = {
        downloadModal: {
            download: function () {
                $("#btnDownloadReport").addLoader();
                $.fileDownload(`/reportes/escalafonario/${$("#userId").val()}/v2/pdf`.proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        name: $("#name").val(),
                        charge: $("#charge").val(),
                        destiny: $("#destiny").val(),
                        sectionId: $("#sectionId").val(),
                    }
                })
                    .done(function () {
                        $("#btnDownloadReport").removeLoader();
                        $("#downloadModal").modal("hide");
                        datatable.users.load();
                        showToastrSuccess();
                    })
                    .fail(function (e) {
                        $("#btnDownloadReport").removeLoader();
                        var responseText = e;
                        if (responseText != "undefined") {
                            var segunda = responseText.substr(responseText.indexOf('>') + 1, responseText.length);
                            var text = segunda.substr(0, segunda.length - 6);
                            showToastrFail(text);
                        } else {
                            showToastrFail();
                        }

                    });
            },
            show: function (id) {
                this.clear();
                $("#userId").val(id);
                $("#downloadModal").modal("show");
            },
            clear: function () {
                $("#userId").val("");
                $("#name").val("");
                $("#charge").val("");
                $("#sections").val(0).trigger("change");
                $("#destiny").val("");
            }
        },
        userRecordsModal: {
            object: $("#user_records"),
            datatable: {
                object: null,
                options: {
                    ajax: {
                        url: "/reportes/escalafonario/historial/datatable".proto().parseURL(),
                        type: "GET",
                        dataType: "JSON",
                        data: function (data) {
                            delete data.columns;
                            data.userId = $("#current_userId_selected").val();
                        }
                    },
                    columns: [
                        {
                            title: "Nombre",
                            data: "name"
                        },
                        {
                            title: "Cargo",
                            data: "charge"
                        },
                        {
                            title: "Destino",
                            data: "destiny"
                        },
                        {
                            title: "Código",
                            data: "code"
                        },
                        {
                            title: "Creado Por",
                            data: "createdBy"

                        },
                        {
                            title: "Fecha Creación",
                            data: "createdAt"
                        },
                        {
                            data: null,
                            title: "Opciones",
                            orderable: false,
                            render: function (data) {
                                return `<a href="/documentos/${data.url}" target="_blank" class="btn btn-sm m-btn m-btn--icon btn-download" title="${_app.sharedLocalizer.general.download}"><img src="${_app.constants.imagesPath.pdf}" class="custom--document-image" /></a>`;
                            }
                        }
                    ]
                },
                reload: function () {
                    if (modal.userRecordsModal.datatable.object == null) {
                        modal.userRecordsModal.datatable.object = $("#report_records_datatble").DataTable(modal.userRecordsModal.datatable.options);
                    } else {
                        modal.userRecordsModal.datatable.object.ajax.reload();
                    }
                }
            },
            show: function (userId) {
                $("#current_userId_selected").val(userId);
                modal.userRecordsModal.datatable.reload();
                modal.userRecordsModal.object.modal("show");
            }
        }
    };
    var select = {
        init: function () {
            this.userType.init();
        },
        userType: {
            init: function () {
                $("#userTypeId").select2();
                this.events();
            },
            events: function () {
                $("#userTypeId").on("change", function () {
                    datatable.users.load();
                });
            }
        }
    }

    return {
        init: function () {
            select2.init();
            inputs.init();
            datatable.init();
            select.init();
        }
    };

}();

$(function () {
    scaleReport.init();
});
