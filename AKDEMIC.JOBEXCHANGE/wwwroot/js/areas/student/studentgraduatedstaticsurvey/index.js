var InitApp = function () {
    var datatable = {
        studentGraduatedSurvey: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/estudiante/encuesta-laboral-egresados/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#termId").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Periodo Académico",
                        data: "termName"
                    },
                    {
                        title: "Tiene experiencia",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.hasWorkingExperience) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">SI</span>`
                            } else {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">NO</span>`
                            }
                            return template;
                        }
                    },
                    {
                        title: "Trabajo actual",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.currentWork) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">SI</span>`
                            } else {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">NO</span>`
                            }
                            return template;
                        }
                    },
                    {
                        title: "Certificado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Certificado
                            template += `<button type="button" `;
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-certificate' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-file'></i><span>Certificado</span></span></button> ";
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
                $("#data-table").on('click', '.btn-certificate', function () {
                    var btn = $(this);
                    var id = btn.data("id");
                    pdfCertificate.download(id, btn);
                });
            }
        },
        init: function () {
            this.studentGraduatedSurvey.init();
        }
    };

    var pdfCertificate = {
        download: function (id, btn) {
            btn.addLoader();
            $.fileDownload(`/encuesta-laboral-egresados/${id}/imprimir-pdf`.proto().parseURL(), {
                httpMethod: "GET",
            }).done(function () {
                btn.removeLoader();
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            }).fail(function (e) {
                btn.removeLoader();
                var responseText = e;
                if (responseText != "undefined") {
                    toastr.error(responseText, _app.constants.toastr.title.error);
                } else {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                }
            });
        }

    };

    var select = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/periodos/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#termId").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#termId").on("change", function () {
                    datatable.studentGraduatedSurvey.reload();
                });
            }
        }
    };
    return {
        init: function () {
            datatable.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})