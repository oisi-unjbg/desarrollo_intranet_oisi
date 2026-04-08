var InitApp = function () {
    var datatable = {
        postulants: {
            object: null,
            options: {
                bInfo: true,
                //columnDefs: [
                //    { "orderable": false, "targets": [] }
                //],
                ajax: {
                    url: "/reporte/postulantes-inscritos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.search = $("#search").val();
                    }
                },
                //order: [[3, "asc"]],
                columns: [
                    {
                        title: "Documento",
                        data: "document",
                    },
                    {
                        title: "Código Inscripción",
                        data: "code",
                    },
                    {
                        title: "Código Web",
                        data: "webCode",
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
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Escuela profesional",
                        data: "career"
                    },
                    {
                        title: "¿Es Ingresante?",
                        data: "isPaid"
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/postulantes-inscritos/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        search: $("#search").val()
                                    }
                                }
                            )
                                .done(function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                    {
                        text: 'PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reporte/postulantes-inscritos/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        search: $("#search").val()
                                    }
                                }
                            )
                                .done(function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos-preuniversitarios/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }

                    datatable.postulants.init();

                    $("#term_select").on("change", function (e) {
                        datatable.postulants.reload();
                    });
                });
            }
        },
        init: function () {
            select.term.init();
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            });
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});