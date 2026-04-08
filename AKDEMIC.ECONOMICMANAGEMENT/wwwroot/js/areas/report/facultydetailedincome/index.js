var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                scrollX: true,
                serverSide: true,
                filter: false,
                responsive: false,
                ajax: {
                    url: "/reportes/ingresos-facultad/detallado/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.type = $("#type-select").val();
                        data.facultyId = $("#faculty-select").val();
                        data.search = $("#search").val();
                    },
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Serie",
                        data: "series"
                    },
                    {
                        title: "Recibo",
                        data: "number"
                    },
                    {
                        title: "Fecha pago",
                        data: "date"
                    },
                    {
                        title: "Total",
                        data: "total",
                        width: 80,
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Clasificador",
                        data: "classifier"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Nombres",
                        data: "fullName"
                    },
                    {
                        title: "Código",
                        data: "facultyCode"
                    },
                    {
                        title: "Facultad",
                        data: "facultyName"
                    },
                    {
                        title: "Cajero",
                        data: "cashier"
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reportes/ingresos-facultad/detallado/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        startDate: $("#startDate").val(),
                                        endDate: $("#endDate").val(),
                                        type: $("#type-select").val(),
                                        facultyId: $("#faculty-select").val()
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
                if (this.object == null) {
                    this.init();
                } else 
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        init: function () {
            this.type.init();
            this.faculty.init();
        },
        type: {
            init: function () {
                $("#type-select").select2({
                    minimumResultsForSearch: 10
                });

                $("#type-select").on("change", function (e) {
                    datatable.payments.reload();
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty-select").select2({
                        data: data.items,
                        placeholder: "Seleccione una Escuela Profesional"
                    });
                });
            }
        },
    };

    var event = {
        init: function () {
            $("#search").on("click", function () {
                datatable.payments.reload();
            });
        }
    };

    return {
        init: function () {
            //datatable.payments.init();
            select.init();
            event.init();
        }
    };
}();

$(function () {
    InitApp.init();
});