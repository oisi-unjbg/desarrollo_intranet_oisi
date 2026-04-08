var InitApp = function () {
    var datatable = {
        postulants: {
            object: null,
            options: {
                bInfo: true,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/reporte/ingresantes/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Documento",
                        data: "document",
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Escuela profesional",
                        data: "career"
                    },
                    {
                        title: "Correo",
                        data: "email",
                        width: "50px"
                    },
                    {
                        title: "Teléfono",
                        data: "phone"
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/ingresantes/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        search: $("#search").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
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