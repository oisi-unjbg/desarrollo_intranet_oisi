var InitApp = function () {
    var datatable = {
        inscriptions: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/eventos/mis-participaciones/get-datatable".proto().parseURL(),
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
                        title: "Evento",
                        data: "eventName"
                    },
                    {
                        title: "Organizador",
                        data: "organizer"
                    },
                    {
                        title: "Lugar",
                        data: "place"
                    },
                    {
                        title: "Fecha de Evento",
                        data: "eventDate"
                    },
                    {
                        title: "Asistió",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (!data.absent) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">SI</span>`
                            } else {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">NO</span>`
                            }
                            return template;
                        }
                    },
                    {
                        title: "Evento Certificado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (data.hasCertification) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">SI</span>`
                            } else {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">NO</span>`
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
                            //Edit
                            if (!data.absent && data.hasCertification) {
                                template += `<button type="button" `;
                                template += "class='btn btn-info ";
                                template += "m-btn btn-sm m-btn--icon btn-certification' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Certificado</span></span></button> ";
                            }

                            //Delete
                            //template += `<button type="button" `;
                            //template += "class='btn btn-danger btn-delete ";
                            //template += "m-btn btn-sm  m-btn--icon-only' ";
                            //template += " data-id='" + data.id + "'>";
                            //template += "<i class='la la-trash'></i></button>";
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
                $("#data-table").on('click', '.btn-certification', function () {
                    var btn = $(this);
                    var id = $(this).data("id");
                    certificate.download(btn, id);
                });
            }
        },
        init: function () {
            this.inscriptions.init();
        }
    };
    var certificate = {
        download: function (btn, id) {
            btn.addLoader();
            $.fileDownload(`/eventos/mis-participaciones/${id}/certificado`.proto().parseURL(), {
                httpMethod: "GET",
            }).done(function () {
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                btn.removeLoader();
            }).fail(function (e) {
                btn.removeLoader();
                var responseText = e;
                if (responseText != "undefined") {
                    var segunda = responseText.substr(responseText.indexOf('>') + 1, responseText.length);
                    var text = segunda.substr(0, segunda.length - 6);
                    toastr.error(text, _app.constants.toastr.title.error);
                } else {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }
            });
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.inscriptions.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})