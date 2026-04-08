var index = function () {

    var datatable = {
        object: null,
        options: {
            serverSide: false,
            ajax: {
                url: `/reportes/pagos-postulantes/get`.proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.applicationTermId = $("#applicationterm-select").val();
                    data.careerId = $("#career-select").val();
                    data.admissionTypeId = $("#type-select").val();
                }
            },
            columns: [
                {
                    title: "Documento",
                    data: "document"
                },
                {
                    title: "Nombre Completo",
                    data: "name"
                },
                {
                    title: "Escuela Profesional",
                    data: "career"
                },
                {
                    title: "Tipo de Admisión",
                    data: "admissionType",
                },
                {
                    title: "Concepto",
                    data: "description"
                },
                {
                    title: "Total",
                    data: "total",
                    className: "text-right",
                    render: function (data) {
                        return "S/. " + data.toFixed(2);
                    }
                },
                {
                    title: "Fecha",
                    className: "text-right",
                    data: "date"
                },
                {
                    title: "Recibo",
                    data: "invoice"
                }
            ],
            dom: 'Bfrtip',
            buttons: [
                {
                    text: 'Excel',
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(`/reportes/pagos-postulantes/reporte-excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    applicationTermId: $("#applicationterm-select").val(),
                                    careerId: $("#career-select").val(),
                                    admissionTypeId: $("#type-select").val(),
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
        reload: function () {
            if (datatable.object == null) {
                datatable.init();
            }
            else
                datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
        }
    };

    var events = {
        init: function () {
            $("#btn-show").on("click", function () {
                datatable.reload();
            });
        }
    };

    var select = {
        applicationTerm: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get".proto().parseURL()
                }).done(function (data) {
                    $("#applicationterm-select").select2({
                        data: data.items,
                        placeholder: "Selecciona un Proceso"
                    });

                    $("#applicationterm-select").on("change", function (e) {
                        var term = $("#applicationterm-select").val();
                        select.admissionType.load(term);
                    });

                    $("#applicationterm-select").trigger("change");

                });
            }
        },
        career: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career-select").select2({
                        data: data.items,
                        placeholder: "Seleccione una Escuela Profesional"
                    });
                });
            }
        },
        admissionType: {
            init: function () {
                $("#type-select").select2({
                    placeholder: "Seleccione una Modalidad"
                });
            },
            load: function (applicationTermId) {
                $.ajax({
                    url: `/periodo-admision/${applicationTermId}/modalidades/get`.proto().parseURL()
                }).done(function (data) {
                    $("#type-select").empty();

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                    $("#type-select").select2({
                        data: data.items,
                        placeholder: "Seleccione una Modalidad"
                    });
                });
            },
        },
        init: function () {
            select.career.init();
            select.admissionType.init();
            select.applicationTerm.init();
        }
    };

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(function () {
    index.init();
});