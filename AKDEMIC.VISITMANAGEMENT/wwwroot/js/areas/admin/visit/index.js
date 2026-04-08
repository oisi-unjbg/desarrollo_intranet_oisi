var index = function () {
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: "/admin/visitas/get".proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
                data.dependencyId = $("#dependency").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: "visitFormattedDateTime",
                    title : "Fecha/Hora de Visita"
                },
                {
                    data: "visitorInformation.type",
                    title: "Tipo",
                    render: function (type) {
                        if (type === 0) {
                            return "Personal";
                        } else {
                            return "Empresa";
                        }
                    }
                },
                {
                    data: "dependency.name",
                    title : "Dependencia"
                },
                {
                    data: "userToVisit.fullName",
                    title : "Usuario a Visitar"
                },
                {
                    title: "Opciones",
                    data: null,
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button data-id='" + row.id + "' title='Detalles' class='btn btn-primary btn-sm m-btn--icon btn-detail'><i class='la la-eye'></i></button>";
                        tmp += "<button data-id='" + row.id + "' title='Eliminar' class='ml-1 btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        events: {
            onDetail: function () {
                $("#visit-datatable").on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/visitas/detalles?id=${id}`;
                });
            },
            onDelete: function () {
                $("#visit-datatable").on("click", '.btn-delete', function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará el registro seleccionado.",
                        text: "¿Seguro que desea eliminarlo?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    type: "GET",
                                    url: `/admin/visitas/eliminar?id=${id}`.proto().parseURL()
                                })
                                    .done(function (data) {
                                        datatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Registro eliminado satisfactoriamente.",
                                            confirmButtonText: "Aceptar"
                                        });
                                    })
                                    .fail(function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    });
                            });
                        }
                    });
                });
            },
            init: function () {
                this.onDetail();
                this.onDelete();
            }
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.options.order = [["0", "desc"]];
            datatable.object = $("#visit-datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        },
        onDownloadReport: function () {
            $("#download_report").click(function () {
                var $btn = $(this);
                $btn.addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                $.fileDownload(`/admin/visitas/get-reporte-pdf`.proto().parseURL())
                    .always(function () {
                        $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    }).done(function () {
                        toastr.success("Reporte descargado satisfactoriamente", "Éxito");
                    }).fail(function (e) {
                        toastr.error("Ocurrió un error al tratar de descargar el reporte", "Error!");
                    });
                return false;
            });
        },
        init: function () {
            this.onSearch();
            this.onDownloadReport();
        }
    };

    var select2 = {
        dependency: {
            object: $("#dependency"),
            load: function () {
                $.ajax({
                    url: "/get/dependencias",
                    type: "GET"
                })
                    .done(function (e) {
                        select2.dependency.object.select2({
                            placeholder: "Seleccionar Dependencia",
                            data: e
                        });
                    });
            },
            events: {
                onChange: function () {
                    select2.dependency.object.on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            select2.dependency.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
            select2.init();
        }
    };
}();

$(function () {
    index.init();
});