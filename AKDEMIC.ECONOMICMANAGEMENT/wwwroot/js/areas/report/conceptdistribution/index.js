var InitApp = function () {
    var datatable = {
        conceptdistribution: {
            object: null,
            options: {
                ajax: {
                    url: `/reportes/distribucion-concepto/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = "";
                    }
                },
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "N° de Divisiones",
                        data: "divisions"
                    },
                    {
                        title: "Cant. Pagos",
                        orderable: false,
                        data: "payments"
                    },

                    {
                        title: "Ingresos",
                        orderable: false,
                        data: "total",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += "<button ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-excel' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='flaticon-file'></i><span>Excel</span></span></button> ";
                            return template;
                        }
                    }
                ]  
            },
            init: function () {
                datatable.conceptdistribution.object = $("#data-table").DataTable(datatable.conceptdistribution.options);
                datatable.conceptdistribution.events();
            },
            reload: function () {
                datatable.conceptdistribution.object.ajax.reload();
            },
            events: function () {
                $("#data-table").on('click', '.btn-excel', function () {
                    var id = $(this).data("id");
                    var element = $(this);
                    file.download(id, element);
                });
            }
        },
        init: function () {
            this.conceptdistribution.init();
        }
    };
    var file = {
        download: function (id, element) {
            element.addLoader();
            $.fileDownload(`/reportes/distribucion-concepto/${id}/reporte-excel`.proto().parseURL(),
            {
                httpMethod: 'GET',
                data: {
                },
                successCallback: function () {
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }
            }).done(function () {
                element.removeLoader();
            }).fail(function () {
                toastr.error("Sucedió un error al descargar el archivo", _app.constants.toastr.title.error);
            }).always(function () {
                element.removeLoader();
            });
        }
    }
    return {
        init: function () {
            datatable.init();
        }
    };
}();

$(function () {
    InitApp.init();
});