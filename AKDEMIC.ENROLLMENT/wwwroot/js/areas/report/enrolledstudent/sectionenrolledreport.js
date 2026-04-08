var InitApp = function () {
    var sectionId = $("#sectionId").val();
    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/matricula-alumnos/seccion/${sectionId}/matriculados/datatable`.proto().parseURL(),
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
                        title: "Nº",
                        data: null,
                        orderable: false,
                        render: function (a,b,c,d) {
                            
                            return d.row + 1;
                        }
                    },
                    {
                        title: "Codigo",
                        data: "username",
                        orderable: false,
                    },
                    {
                        title: "Estudiante",
                        data: "fullname",
                        orderable: false,
                    },
                    {
                        title: "Modalidad",
                        data: "modality",
                        orderable: false,
                    },
                    {
                        title: "Cant. Intentos",
                        data: "try",
                        orderable: false,
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reporte/matricula-alumnos/seccion/${sectionId}/matriculados/excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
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
                        text: 'CSV',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reporte/matricula-alumnos/seccion/${sectionId}/matriculados/csv`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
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

                            $.fileDownload(`/reporte/matricula-alumnos/seccion/${sectionId}/matriculados/pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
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
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        }
    };
    return {
        init: function () {
            search.init();
            datatable.init();
        }
    };
}();

$(function () {
    InitApp.init();
});



