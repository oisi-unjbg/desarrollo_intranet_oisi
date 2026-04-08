var InitApp = function () {
    var datatable = {
        competitions: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/concursos/seleccion/lista`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.year = $("#years").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "TIPO",
                        data: "type"
                    },
                    {
                        title: "CONVOCATORIA",
                        data: "announcement",
                        orderable: false
                    },
                    {
                        title: "TÍTULO",
                        data: "title",
                        orderable: false
                    },
                    {
                        title: "ESTADO",
                        data: "state",
                        orderable: false
                    },
                    {
                        title: "BASES 1/",
                        data: null,
                        render: function (data) {
                            var template = "";
                            data.base1.forEach(function (element) {
                                var fileType = element.fileExtension.split('.').join("");
                                var elementId = element.id;
                                template += `<a href="/concursos/seleccion/descargar/${elementId}">`;
                                template += `   <img src="/images/demo/${fileType}.svg" class="custom--document-image">`;
                                template += `</a>`;
                            });
                            return template;
                        }
                    },
                    {
                        title: "ETAPA 2/",
                        data: null,
                        render: function (data) {
                            var template = "";
                            data.act2.forEach(function (element) {
                                var fileType = element.fileExtension.split('.').join("");
                                var elementId = element.id;
                                template += `<a href="/concursos/seleccion/descargar/${elementId}">`;
                                template += `   <img src="/images/demo/${fileType}.svg" class="custom--document-image">`;
                                template += `</a>`;
                            });
                            return template;
                        }
                    },
                    {
                        title: "ETAPA 3/",
                        data: null,
                        render: function (data) {
                            var template = "";
                            data.act3.forEach(function (element) {
                                var fileType = element.fileExtension.split('.').join("");
                                var elementId = element.id;
                                template += `<a href="/concursos/seleccion/descargar/${elementId}">`;
                                template += `   <img src="/images/demo/${fileType}.svg" class="custom--document-image">`;
                                template += `</a>`;
                            });
                            return template;
                        }
                    },
                    {
                        title: "ETAPA 4/",
                        data: null,
                        render: function (data) {
                            var template = "";
                            data.act4.forEach(function (element) {
                                var fileType = element.fileExtension.split('.').join("");
                                var elementId = element.id;
                                template += `<a href="/concursos/seleccion/descargar/${elementId}">`;
                                template += `   <img src="/images/demo/${fileType}.svg" class="custom--document-image">`;
                                template += `</a>`;
                            });
                            return template;
                        }
                    },
                    {
                        title: "ETAPA 5/",
                        data: null,
                        render: function (data) {
                            var template = "";
                            data.act5.forEach(function (element) {
                                var fileType = element.fileExtension.split('.').join("");
                                var elementId = element.id;
                                template += `<a href="/concursos/seleccion/descargar/${elementId}">`;
                                template += `   <img src="/images/demo/${fileType}.svg" class="custom--document-image">`;
                                template += `</a>`;
                            });
                            return template;
                        }
                    },
                    {
                        title: "ENLACE",
                        data: null,
                        render: function (data) {
                            var tpm = "-";
                            if (data.externalLink != null && data.externalLink != "") {
                                tpm = `<a href="${data.externalLink}" target="_blank" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Abrir</span></span></a>`;
                            }
                            return tpm;
                        }
                    }
                ],
                drawCallback: function () {
                    var api = this.api();
                    var rows = api.rows({ page: 'current' }).nodes();
                    var last = null;
                    api.column(0, { page: 'current' }).data().each(function (group, i) {
                        if (last !== group) {
                            $(rows).eq(i).before(
                                '<tr class="group"><td colspan="9" style="text-align: left"><b>' + group + ' </b></td></tr>'
                            );
                            last = group;
                        }

                    });
                },
                columnDefs: [
                        {
                            "targets": [0],
                            "visible": false,
                            "searchable": false
                        }
                ]
            },
            init: function () {
                datatable.competitions.object = $("#data-table").DataTable(datatable.competitions.options);
            },
            reload: function () {
                datatable.competitions.object.ajax.reload();
            }
        },
        init: function () {
            datatable.competitions.init();
        }
    };
    var select2 = {
        init: function () {
            this.years.init();
        },
        years: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/temporal-convocatoria-year/get`.proto().parseURL()
                }).done(function (result) {
                    $("#years").select2({
                        data: result.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#years").on('change', function () {
                    datatable.competitions.reload();
                });
            }
        }

    };
    return {
        init: function () {
            datatable.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
